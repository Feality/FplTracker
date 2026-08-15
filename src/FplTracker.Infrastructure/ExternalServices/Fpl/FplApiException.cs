namespace FplTracker.Infrastructure.ExternalServices.Fpl;

public class FplApiException : Exception
{
    public FplApiException(string message) : base(message)
    {
    }

    public FplApiException(string message, Exception innerException) : base(message, innerException)
    {
    }
}
