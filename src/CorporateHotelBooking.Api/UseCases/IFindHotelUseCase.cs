using CorporateHotelBooking.Api.Domain;

namespace CorporateHotelBooking.Api.UseCases;

public interface IFindHotelUseCase
{
    Hotel? Execute(Guid hotelId);
}
