using SelfMarket.Presentation;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.Services.AddPresentation();

WebApplication app = builder.Build();

app.UsePresentation();

app.Run();