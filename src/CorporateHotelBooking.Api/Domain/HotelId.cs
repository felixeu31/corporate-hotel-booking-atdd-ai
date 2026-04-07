namespace CorporateHotelBooking.Api.Domain;

public record HotelId(Guid Value)
{
    public static HotelId New() => new(Guid.NewGuid());
    public override string ToString() => Value.ToString();
}
