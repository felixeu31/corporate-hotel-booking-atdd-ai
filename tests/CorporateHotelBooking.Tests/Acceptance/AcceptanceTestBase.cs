using CorporateHotelBooking.Tests.Acceptance.Drivers;
using CorporateHotelBooking.Tests.Acceptance.DSL;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace CorporateHotelBooking.Tests.Acceptance;

public abstract class AcceptanceTestBase : IClassFixture<WebApplicationFactory<Program>>
{
    protected WhenContext When { get; }
    protected ThenContext Then { get; }

    protected AcceptanceTestBase(WebApplicationFactory<Program> factory)
    {
        var client = factory.CreateClient();
        var hotelDriver = new HttpHotelDriver(client);
        When = new WhenContext(hotelDriver);
        Then = new ThenContext(hotelDriver);
    }
}
