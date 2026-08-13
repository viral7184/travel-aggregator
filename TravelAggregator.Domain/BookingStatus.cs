namespace TravelAggregator.Domain;

public enum BookingStatus
{
    Pending,
    Confirmed,
    Cancelled
}

public static class BookingStatusExtensions
{
    public static string Describe(this BookingStatus status) => status switch
    {
        BookingStatus.Confirmed => "Booking confirmed",
        BookingStatus.Pending => "Awaiting supplier confirmation",
        BookingStatus.Cancelled => "Booking cancelled",
        _ => "Unknown status"
    };  
}