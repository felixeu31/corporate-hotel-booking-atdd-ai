using CorporateHotelBooking.Api.Endpoints;

var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

AddHotelEndpoint.Map(app);

app.Run();

public partial class Program;
