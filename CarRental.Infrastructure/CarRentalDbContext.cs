using CarRental.Domain;
using Microsoft.EntityFrameworkCore;

namespace CarRental.Infrastructure;

public sealed class CarRentalDbContext(DbContextOptions<CarRentalDbContext> options) : DbContext(options)
{
    public DbSet<Car> Cars => Set<Car>();
    public DbSet<Rental> Rentals => Set<Rental>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasSequence<int>("rental_ids");

        var cars = modelBuilder.Entity<Car>();
        cars.Property(car => car.Id).ValueGeneratedNever();
        cars.Property(car => car.PricePerDay).HasColumnType("numeric");

        var availableCar = new Car(1, "Toyota", "Camry", 2022, 50m);
        var maintenanceCar = new Car(2, "Honda", "Civic", 2021, 45m);
        maintenanceCar.SendToMaintenance();
        cars.HasData(availableCar, maintenanceCar);

        var rentals = modelBuilder.Entity<Rental>();
        rentals.Property(rental => rental.Id).ValueGeneratedNever();
        rentals.Property(rental => rental.TotalPrice).HasColumnType("numeric");
        rentals.Property(rental => rental.CreatedAt).HasColumnType("timestamp with time zone");
        rentals.Property(rental => rental.Status).IsConcurrencyToken();
        rentals.HasOne<Car>().WithMany().HasForeignKey(rental => rental.CarId).OnDelete(DeleteBehavior.Restrict);

        rentals.OwnsOne(rental => rental.Period, period =>
        {
            period.Property(value => value.Start)
                .HasColumnName("Start")
                .HasColumnType("timestamp without time zone")
                .HasConversion(date => DateTime.SpecifyKind(date, DateTimeKind.Unspecified), date => date);

            period.Property(value => value.End)
                .HasColumnName("End")
                .HasColumnType("timestamp without time zone")
                .HasConversion(date => DateTime.SpecifyKind(date, DateTimeKind.Unspecified), date => date);
        });
        rentals.Navigation(rental => rental.Period).IsRequired();
    }
}
