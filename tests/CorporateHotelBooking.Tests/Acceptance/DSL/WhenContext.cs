using CorporateHotelBooking.Tests.Acceptance.Drivers;

namespace CorporateHotelBooking.Tests.Acceptance.DSL;

public class WhenContext(IHotelDriver hotelDriver)
{
    public void AHotelGetsCreated(Guid hotelId, string hotelName)
    {
        hotelDriver.AddHotel(hotelId, hotelName);
    }
}
