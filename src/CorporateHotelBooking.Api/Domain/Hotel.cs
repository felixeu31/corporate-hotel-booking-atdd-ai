namespace CorporateHotelBooking.Api.Domain;

public class Hotel(HotelId id, string name)
{
    public HotelId Id => id;
    public string Name => name;
}
