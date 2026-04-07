using CorporateHotelBooking.Tests.Acceptance.Drivers;

namespace CorporateHotelBooking.Tests.Acceptance.DSL;

public class ThenContext(IHotelDriver hotelDriver)
{
    public HotelResponse TheHotelExists(Guid hotelId)
    {
        return hotelDriver.FindHotel(hotelId);
    }
}
