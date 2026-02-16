using Application.Abstractions;
using Application.UseCases;
using Infrastructure.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddScoped<ICardDetailsProvider, CardDetailsProvider>();
builder.Services.AddScoped<GetAllowedActionsHandler>();

builder.Services.AddEndpointsApiExplorer();

var app = builder.Build();


app.UseHttpsRedirection();

app.MapControllers();

app.Run();