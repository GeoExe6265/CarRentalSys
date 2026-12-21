namespace CarRental.Application;

public interface INotificationSender
{
    void Send(string message);
}