using CorporateHotelBooking.Api.UseCases;
using CorporateHotelBooking.Tests.Repositories;
using FluentAssertions;
using Xunit;

namespace CorporateHotelBooking.Tests.UseCases;

public class AddHotelUseCaseTests
{
    [Fact]
    public void AddsHotelToRepository()
    {
        var hotelRepository = new InMemoryHotelRepository();
        var useCase = new AddHotelUseCase(hotelRepository);
        var hotelId = Guid.NewGuid();

        useCase.Execute(hotelId, "Hotel One");

        var hotel = hotelRepository.FindById(hotelId);
        hotel.Should().NotBeNull();
        hotel!.Name.Should().Be("Hotel One");
    }
}
