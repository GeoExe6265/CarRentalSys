const carStatuses = [
    { label: "Доступен", tone: "positive" },
    { label: "На обслуживании", tone: "warning" },
    { label: "Недоступен" }
];

const rentalStatuses = [
    { label: "Создана", tone: "info" },
    { label: "Активна", tone: "positive" },
    { label: "Завершена" },
    { label: "Отменена" }
];

const rentalActions = {
    0: ["start", "cancel"],
    1: ["complete", "cancel"]
};

const actionLabels = {
    start: "Начать аренду",
    complete: "Завершить аренду",
    cancel: "Отменить аренду"
};

const carList = document.getElementById("car-list");
const catalogueMessage = document.getElementById("catalogue-message");
const bookingForm = document.getElementById("booking-form");
const bookingFields = document.getElementById("booking-fields");
const selectedCarLabel = document.getElementById("selected-car");
const clientInput = document.getElementById("client");
const startInput = document.getElementById("start");
const endInput = document.getElementById("end");
const estimatedPrice = document.getElementById("estimated-price");
const bookingMessage = document.getElementById("booking-message");
const rentalList = document.getElementById("rental-list");
const rentalFeedback = document.getElementById("rental-feedback");
const rentalListMessage = document.getElementById("rental-list-message");

const priceFormat = new Intl.NumberFormat("ru-RU", { maximumFractionDigits: 2 });
const dateFormat = new Intl.DateTimeFormat("ru-RU", {
    dateStyle: "medium",
    timeStyle: "short",
    timeZone: "UTC"
});
const millisecondsPerDay = 24 * 60 * 60 * 1000;

let cars = [];
let selectedCar = null;
let bookingPending = false;
let rentalActionPending = false;
let rentalLoadVersion = 0;

function element(tagName, className, text) {
    const node = document.createElement(tagName);
    if (className) node.className = className;
    if (text !== undefined) node.textContent = text;
    return node;
}

function showMessage(target, text = "", kind = "") {
    target.textContent = text;
    target.dataset.kind = kind;
}

function apiErrorMessage(status, message) {
    if (typeof message === "string" && /[а-яё]/iu.test(message)) return message;
    if (message?.includes("already has a booking")) {
        return "Автомобиль уже забронирован на выбранное время. Выберите другие даты.";
    }
    if (message?.includes("cannot be rented")) return "Этот автомобиль сейчас недоступен для аренды.";
    if (status === 400) return "Проверьте данные бронирования.";
    if (status === 404) return "Запрошенная запись не найдена.";
    if (status === 409) return "Операция недоступна в текущем состоянии.";
    return "Сервер не смог выполнить запрос. Попробуйте позже.";
}

async function requestJson(path, options) {
    let response;
    try {
        response = await fetch(path, options);
    } catch {
        throw new Error("Не удалось связаться с сервером. Проверьте подключение и попробуйте снова.");
    }

    if (!response.ok) {
        const body = await response.json().catch(() => null);
        const message = typeof body?.error === "string" ? body.error : undefined;
        const error = new Error(apiErrorMessage(response.status, message));
        error.status = response.status;
        throw error;
    }

    return response.json();
}

function carName(car) {
    return `${car.brand} ${car.model}`;
}

function statusBadge(status) {
    const label = status?.label ?? "Неизвестный статус";
    const badge = element("span", "badge", label);
    if (status?.tone) badge.classList.add(`badge-${status.tone}`);
    return badge;
}

async function loadCars() {
    try {
        cars = await requestJson("/cars");
        renderCars();
    } catch (error) {
        carList.replaceChildren();
        showMessage(catalogueMessage, `Не удалось загрузить автомобили. ${error.message}`, "error");
    } finally {
        carList.setAttribute("aria-busy", "false");
    }
}

function renderCars() {
    if (!cars.length) {
        carList.replaceChildren(element("p", "empty-state", "В каталоге пока нет автомобилей"));
        return;
    }

    carList.replaceChildren(...cars.map(car => {
        const card = element("article", "car-card");
        const isSelected = selectedCar?.id === car.id;
        const rate = element("p", "car-rate", priceFormat.format(car.pricePerDay));
        rate.append(element("span", "rate-label", " / сутки"));

        const button = element("button", "button", isSelected ? "Выбрано" : "Забронировать");
        button.type = "button";
        button.disabled = car.status !== 0 || bookingPending;
        button.setAttribute("aria-label", `${button.textContent} — ${carName(car)}`);
        button.addEventListener("click", () => selectCar(car));
        card.classList.toggle("is-selected", isSelected);
        card.append(statusBadge(carStatuses[car.status]), element("h3", "", carName(car)),
            element("p", "car-year", `${car.year} г.`), rate, button);
        return card;
    }));
}

function selectCar(car) {
    if (bookingPending || car.status !== 0) return;
    selectedCar = car;
    selectedCarLabel.textContent = carName(car);
    renderCars();
    updatePricePreview();
    showMessage(bookingMessage);
    clientInput.focus();
}

function rentalDuration() {
    if (!startInput.value || !endInput.value) return NaN;

    // Treat the inputs as calendar times, matching the offset-free dates sent to the API.
    return Date.parse(`${endInput.value}Z`) - Date.parse(`${startInput.value}Z`);
}

function updatePricePreview() {
    const duration = rentalDuration();
    estimatedPrice.value = selectedCar && duration > 0
        ? priceFormat.format(selectedCar.pricePerDay * Math.ceil(duration / millisecondsPerDay))
        : "—";
}

function validateBooking() {
    if (!selectedCar) {
        carList.querySelector("button:not(:disabled)")?.focus();
        return "Выберите доступный автомобиль в каталоге.";
    }
    if (!clientInput.value.trim()) {
        clientInput.focus();
        return "Введите имя или идентификатор клиента.";
    }
    if (!startInput.value || !endInput.value) {
        (startInput.value ? endInput : startInput).focus();
        return "Укажите дату и время начала и конца аренды.";
    }
    if (!(rentalDuration() > 0)) {
        endInput.focus();
        return "Конец аренды должен быть позже начала.";
    }
    return "";
}

async function submitBooking(event) {
    event.preventDefault();
    if (bookingPending) return;

    const validationMessage = validateBooking();
    if (validationMessage) {
        showMessage(bookingMessage, validationMessage, "error");
        return;
    }

    const request = {
        carId: selectedCar.id,
        userId: clientInput.value.trim(),
        start: startInput.value,
        end: endInput.value
    };
    bookingPending = true;
    bookingFields.disabled = true;
    renderCars();
    showMessage(bookingMessage);

    try {
        const rental = await requestJson("/rentals", {
            method: "POST",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify(request)
        });
        bookingForm.reset();
        selectedCar = null;
        selectedCarLabel.textContent = "Выберите автомобиль в каталоге";
        updatePricePreview();
        showMessage(bookingMessage,
            `Аренда №${rental.id} создана. Итоговая стоимость — ${priceFormat.format(rental.totalPrice)}.`,
            "success");
        await loadRentals();
    } catch (error) {
        showMessage(bookingMessage, error.message, "error");
    } finally {
        bookingPending = false;
        bookingFields.disabled = false;
        renderCars();
    }
}

async function loadRentals() {
    const loadVersion = ++rentalLoadVersion;
    rentalList.setAttribute("aria-busy", "true");
    showMessage(rentalListMessage);

    try {
        const rentals = await requestJson("/rentals");
        if (loadVersion === rentalLoadVersion) renderRentals(rentals);
    } catch (error) {
        if (loadVersion === rentalLoadVersion) {
            rentalList.replaceChildren();
            showMessage(rentalListMessage, `Не удалось загрузить аренды. ${error.message}`, "error");
        }
    } finally {
        if (loadVersion === rentalLoadVersion) rentalList.setAttribute("aria-busy", "false");
    }
}

function displayDate(date) {
    return dateFormat.format(new Date(`${date.slice(0, 19)}Z`));
}

function renderRentals(rentals) {
    if (!rentals.length) {
        rentalList.replaceChildren(element("p", "empty-state", "Пока нет аренд"));
        return;
    }
    rentalList.replaceChildren(...rentals.map(renderRental));
}

function renderRental(rental) {
    const card = element("article", "rental-card");
    const car = cars.find(car => car.id === rental.carId);
    const header = element("div", "rental-header");
    header.append(element("span", "rental-id", `№${rental.id}`),
        element("h3", "", car ? carName(car) : `Автомобиль №${rental.carId}`),
        statusBadge(rentalStatuses[rental.status]));

    const details = element("dl", "rental-details");
    const fields = [
        ["Клиент", rental.userId],
        ["Начало аренды", displayDate(rental.period.start)],
        ["Конец аренды", displayDate(rental.period.end)],
        ["Итоговая стоимость", priceFormat.format(rental.totalPrice)]
    ];
    for (const [label, value] of fields) {
        const field = element("div");
        field.append(element("dt", "", label), element("dd", "", value));
        details.append(field);
    }

    card.append(header, details);
    const actions = rentalActions[rental.status];
    if (actions) {
        const actionRow = element("div", "rental-actions");
        for (const action of actions) {
            const button = element("button", "button", actionLabels[action]);
            button.type = "button";
            button.disabled = rentalActionPending;
            button.setAttribute("aria-label", `${actionLabels[action]} №${rental.id}`);
            button.addEventListener("click", () => changeRentalStatus(rental.id, action));
            actionRow.append(button);
        }
        card.append(actionRow);
    }
    return card;
}

async function changeRentalStatus(rentalId, action) {
    if (rentalActionPending) return;
    rentalActionPending = true;
    rentalList.querySelectorAll("button").forEach(button => { button.disabled = true; });
    showMessage(rentalFeedback);

    try {
        const rental = await requestJson(`/rentals/${rentalId}/${action}`, { method: "POST" });
        const status = rentalStatuses[rental.status].label.toLowerCase();
        showMessage(rentalFeedback, `Аренда №${rental.id}: ${status}.`, "success");
        await loadRentals();
    } catch (error) {
        showMessage(rentalFeedback, error.message, "error");
        if (error.status === 404 || error.status === 409) await loadRentals();
    } finally {
        rentalActionPending = false;
        rentalList.querySelectorAll("button").forEach(button => { button.disabled = false; });
    }
}

startInput.addEventListener("input", updatePricePreview);
endInput.addEventListener("input", updatePricePreview);
bookingForm.addEventListener("submit", submitBooking);

loadCars().then(loadRentals);
