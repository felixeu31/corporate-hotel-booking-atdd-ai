using CorporateHotelBooking.Api.Endpoints;
using CorporateHotelBooking.Api.Repositories;
using CorporateHotelBooking.Api.UseCases;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<IHotelRepository, InMemoryHotelRepository>();
builder.Services.AddSingleton<IAddHotelUseCase, AddHotelUseCase>();
builder.Services.AddSingleton<IFindHotelUseCase, FindHotelUseCase>();

var app = builder.Build();

AddHotelEndpoint.Map(app);
FindHotelEndpoint.Map(app);

app.Run();

public partial class Program;
