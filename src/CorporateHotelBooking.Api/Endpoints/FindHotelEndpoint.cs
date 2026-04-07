using CorporateHotelBooking.Api.Domain;
using CorporateHotelBooking.Api.UseCases;

namespace CorporateHotelBooking.Api.Endpoints;

public static class FindHotelEndpoint
{
    public record Response(Guid HotelId, string Name);

    public static void Map(IEndpointRouteBuilder app)
    {
        app.MapGet("/hotels/{hotelId:guid}", (Guid hotelId, IFindHotelUseCase useCase) =>
        {
            var hotel = useCase.Execute(new HotelId(hotelId));
            if (hotel is null) return Results.NotFound();
            return Results.Ok(new Response(hotel.Id.Value, hotel.Name));
        });
    }
}
