using System.Net;
using System.Net.Http.Json;
using CorporateHotelBooking.Api.Domain;
using CorporateHotelBooking.Api.UseCases;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using Xunit;

namespace CorporateHotelBooking.Tests.Controllers;

public class AddHotelEndpointTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly IAddHotelUseCase _useCase = Substitute.For<IAddHotelUseCase>();
    private readonly HttpClient _client;

    public AddHotelEndpointTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.WithWebHostBuilder(builder =>
            builder.ConfigureServices(services =>
                services.AddSingleton(_useCase)))
            .CreateClient();
    }

    [Fact]
    public async Task ReturnsCreatedWhenHotelIsAdded()
    {
        var hotelId = Guid.NewGuid();

        var response = await _client.PostAsJsonAsync("/hotels", new { hotelId, hotelName = "Hotel One" });

        response.StatusCode.Should().Be(HttpStatusCode.Created);
        _useCase.Received().Execute(new HotelId(hotelId), "Hotel One");
    }
}
