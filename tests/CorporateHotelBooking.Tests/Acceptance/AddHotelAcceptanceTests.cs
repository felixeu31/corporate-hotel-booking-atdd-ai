using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace CorporateHotelBooking.Tests.Acceptance;

public class AddHotelAcceptanceTests(WebApplicationFactory<Program> factory) : AcceptanceTestBase(factory)
{
    [Fact]
    public void HotelManagerCreatesAHotel()
    {
        var hotelId = Guid.NewGuid();

        When.AHotelGetsCreated(hotelId, "Hotel One");

        var hotel = Then.TheHotelExists(hotelId);
        hotel.Name.Should().Be("Hotel One");
    }
}
