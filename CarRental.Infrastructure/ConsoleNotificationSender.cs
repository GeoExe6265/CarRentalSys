using CarRental.Application;

namespace CarRental.Infrastructure;

public sealed class ConsoleNotificationSender : INotificationSender
{
    public void Send(string message)
    {
        Console.WriteLine($"Уведомление: {message}");
    }
}