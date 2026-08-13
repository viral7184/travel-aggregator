using TravelAggregator.Domain;
using Xunit;

namespace TravelAggregator.Domain.Tests;

public class BookingStatusTests
{
    [Fact]
    public void Describe_ReturnsCorrectMessage_ForConfirmed()
    {
        var result = BookingStatus.Confirmed.Describe();
        Assert.Equal("Booking confirmed", result);
    }
}