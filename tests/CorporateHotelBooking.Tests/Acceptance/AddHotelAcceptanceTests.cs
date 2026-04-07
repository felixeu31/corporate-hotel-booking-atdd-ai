using FluentAssertions;
using Xunit;

namespace CorporateHotelBooking.Tests.Acceptance;

public class AddHotelAcceptanceTests
{
    [Fact]
    public void HotelManagerCreatesAHotel()
    {
        var hotelId = Guid.NewGuid();

        Given.AHotelExists(hotelId, "Hotel One");

        var hotel = Then.TheHotelExists(hotelId);
        hotel.Name.Should().Be("Hotel One");
    }
}
