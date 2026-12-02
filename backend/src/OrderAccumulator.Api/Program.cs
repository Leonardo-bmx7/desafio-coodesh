using System.Text.Json;
using OrderAccumulator.Application;
using OrderAccumulator.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        // "exposicao_atual", "msg_erro" no enunciado — snake_case pra toda a API, não só pra esse response.
        options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower;
    });
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

const string FrontDevCorsPolicy = "FrontDev";
builder.Services.AddCors(options =>
{
    options.AddPolicy(FrontDevCorsPolicy, policy =>
        policy.WithOrigins("http://localhost:5173", "http://localhost:5174")
            .AllowAnyHeader()
            .AllowAnyMethod());
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors(FrontDevCorsPolicy);

app.UseAuthorization();

app.MapControllers();

app.Run();
