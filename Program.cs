using DependencyInjection.Playground.Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHttpClient<INotificationService, HttpNotificationService>(httpClient =>
{
    httpClient.BaseAddress = new Uri("https://httpbin.org");
});
builder.Services.AddScoped<IOrderService, OrderService>();
// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
