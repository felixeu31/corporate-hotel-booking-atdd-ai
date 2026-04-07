namespace CorporateHotelBooking.Tests.Acceptance.Drivers;

public interface IHotelDriver
{
    void AddHotel(Guid hotelId, string hotelName);
    HotelResponse FindHotel(Guid hotelId);
}

public record HotelResponse(Guid HotelId, string Name);
