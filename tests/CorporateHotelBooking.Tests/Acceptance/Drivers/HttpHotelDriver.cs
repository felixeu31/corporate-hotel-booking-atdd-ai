using System.Net.Http.Json;

namespace CorporateHotelBooking.Tests.Acceptance.Drivers;

public class HttpHotelDriver(HttpClient client) : IHotelDriver
{
    public void AddHotel(Guid hotelId, string hotelName)
    {
        var response = client.PostAsJsonAsync("/hotels", new { hotelId, hotelName }).Result;
        response.EnsureSuccessStatusCode();
    }

    public HotelResponse FindHotel(Guid hotelId)
    {
        var response = client.GetAsync($"/hotels/{hotelId}").Result;
        response.EnsureSuccessStatusCode();
        return response.Content.ReadFromJsonAsync<HotelResponse>().Result!;
    }
}
