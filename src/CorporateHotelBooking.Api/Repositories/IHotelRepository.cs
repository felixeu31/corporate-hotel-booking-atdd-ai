using CorporateHotelBooking.Api.Domain;

namespace CorporateHotelBooking.Api.Repositories;

public interface IHotelRepository
{
    void Save(Hotel hotel);
    Hotel? FindById(HotelId hotelId);
}
