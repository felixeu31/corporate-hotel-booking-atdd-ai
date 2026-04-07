using CorporateHotelBooking.Api.Domain;
using CorporateHotelBooking.Api.Repositories;

namespace CorporateHotelBooking.Api.UseCases;

public class AddHotelUseCase(IHotelRepository hotelRepository) : IAddHotelUseCase
{
    public void Execute(HotelId hotelId, string hotelName)
    {
        hotelRepository.Save(new Hotel(hotelId, hotelName));
    }
}
