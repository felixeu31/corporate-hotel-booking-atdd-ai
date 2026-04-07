using CorporateHotelBooking.Api.Domain;
using CorporateHotelBooking.Api.Repositories;

namespace CorporateHotelBooking.Api.UseCases;

public class FindHotelUseCase(IHotelRepository hotelRepository) : IFindHotelUseCase
{
    public Hotel? Execute(HotelId hotelId)
    {
        return hotelRepository.FindById(hotelId);
    }
}
