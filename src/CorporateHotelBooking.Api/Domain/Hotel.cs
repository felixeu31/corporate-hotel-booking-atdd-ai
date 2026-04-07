namespace CorporateHotelBooking.Api.Domain;

public class Hotel(Guid id, string name)
{
    public Guid Id => id;
    public string Name => name;
}
