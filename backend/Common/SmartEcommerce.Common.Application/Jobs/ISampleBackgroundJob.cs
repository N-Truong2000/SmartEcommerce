namespace SmartEcommerce.Common.Application.Jobs;

public interface ISampleBackgroundJob
{
    Task ExecuteAsync(string message);
}
