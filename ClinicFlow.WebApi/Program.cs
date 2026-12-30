using MechanicShop.Api.Infrastructure;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddControllers();


var app = builder.Build();

app.UseMiddleware<RequestLogContextMiddleware>();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
