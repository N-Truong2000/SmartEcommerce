namespace SmartEcommerce.Application.Abstractions.Jobs;

public interface ISampleBackgroundJob
{
    Task ExecuteAsync(string message);
}
