using CorporateHotelBooking.Api.UseCases;

namespace CorporateHotelBooking.Api.Endpoints;

public static class AddHotelEndpoint
{
    public record Request(Guid HotelId, string HotelName);

    public static IResult Handle(Guid hotelId, string hotelName, IAddHotelUseCase useCase)
    {
        useCase.Execute(hotelId, hotelName);
        return TypedResults.Created();
    }

    public static void Map(IEndpointRouteBuilder app)
    {
        app.MapPost("/hotels", (Request request, IAddHotelUseCase useCase) =>
            Handle(request.HotelId, request.HotelName, useCase));
    }
}
