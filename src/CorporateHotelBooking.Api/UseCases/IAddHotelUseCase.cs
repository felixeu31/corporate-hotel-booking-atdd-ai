using CorporateHotelBooking.Api.Domain;

namespace CorporateHotelBooking.Api.UseCases;

public interface IAddHotelUseCase
{
    void Execute(HotelId hotelId, string hotelName);
}
