using CorporateHotelBooking.Api.Domain;

namespace CorporateHotelBooking.Api.Repositories;

public class InMemoryHotelRepository : IHotelRepository
{
    private readonly Dictionary<Guid, Hotel> _hotels = new();

    public void Save(Hotel hotel) => _hotels[hotel.Id] = hotel;

    public Hotel? FindById(Guid hotelId) => _hotels.GetValueOrDefault(hotelId);
}
