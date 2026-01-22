using System.Text;
using System.Text.Json;
using NATS.Client;

var builder = WebApplication.CreateBuilder(args);

using var nc = new ConnectionFactory().CreateConnection("nats://localhost:4222");

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy
            .AllowAnyOrigin()
            .AllowAnyMethod()
            .AllowAnyHeader();
    });
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseCors("AllowAll");

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapPost("/emit", () =>
{
  var payload = new { message = "hola realtime 🚀" };
  var json = JsonSerializer.Serialize(payload);

  nc.Publish("events.test", Encoding.UTF8.GetBytes(json));
  return Results.Ok("Message emitted");
})
.WithName("MessageEmitter")
.WithOpenApi();

app.Run();