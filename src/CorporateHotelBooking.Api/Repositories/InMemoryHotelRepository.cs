using CorporateHotelBooking.Api.Domain;

namespace CorporateHotelBooking.Api.Repositories;

public class InMemoryHotelRepository : IHotelRepository
{
    private readonly Dictionary<HotelId, Hotel> _hotels = new();

    public void Save(Hotel hotel) => _hotels[hotel.Id] = hotel;

    public Hotel? FindById(HotelId hotelId) => _hotels.GetValueOrDefault(hotelId);
}
