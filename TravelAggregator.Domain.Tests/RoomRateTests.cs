using TravelAggregator.Domain;
using Xunit;

namespace TravelAggregator.Domain.Tests;

public class RoomRateTests
{
    [Fact]
    public void RoomRate_StoresValuesCorrectly()
    {
        var rate = new RoomRate("Deluxe", 150.00m, "USD");

        Assert.Equal("Deluxe", rate.RoomType);
        Assert.Equal(150.00m, rate.Price);
        Assert.Equal("USD", rate.Currency);
    }
}