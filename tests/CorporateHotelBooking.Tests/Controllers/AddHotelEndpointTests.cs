using CorporateHotelBooking.Api.Endpoints;
using CorporateHotelBooking.Api.UseCases;
using FluentAssertions;
using Microsoft.AspNetCore.Http.HttpResults;
using NSubstitute;
using Xunit;

namespace CorporateHotelBooking.Tests.Controllers;

public class AddHotelEndpointTests
{
    [Fact]
    public void ReturnsCreatedWhenHotelIsAdded()
    {
        var useCase = Substitute.For<IAddHotelUseCase>();
        var hotelId = Guid.NewGuid();

        var result = AddHotelEndpoint.Handle(hotelId, "Hotel One", useCase);

        result.Should().BeOfType<Created>();
        useCase.Received().Execute(hotelId, "Hotel One");
    }
}
