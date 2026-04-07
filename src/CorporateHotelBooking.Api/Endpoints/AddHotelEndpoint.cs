using CorporateHotelBooking.Api.UseCases;

namespace CorporateHotelBooking.Api.Endpoints;

public static class AddHotelEndpoint
{
    public record Request(Guid HotelId, string HotelName);

    public static void Map(IEndpointRouteBuilder app)
    {
        app.MapPost("/hotels", (Request request, IAddHotelUseCase useCase) =>
        {
            useCase.Execute(request.HotelId, request.HotelName);
            return TypedResults.Created();
        });
    }
}
