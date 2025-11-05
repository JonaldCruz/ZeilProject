using ZeilCardValidatorApp.Middleware;
using ZeilCardValidatorApp.Service;
using ZeilCardValidatorApp.Service.Interface;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new()
    {
        Title = "Zeil Credit Card Validator API", 
        Version = "v1", 
        Description = "Credit Card Validation API using Luhn Algorithm"
    });
});

builder.Services.AddScoped<ICardValidationService, CardValidationService>();

var app = builder.Build();
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseMiddleware<GlobalExceptionMiddleware>();
app.UseHttpsRedirection();
app.MapControllers();
app.Run();
