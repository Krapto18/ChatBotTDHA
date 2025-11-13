using ChatBot.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
// Add HttpClient for Gemini
builder.Services.AddHttpClient<GeminiService>();
// Add CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactApp",
policy =>
{
    // Angular CLI típicamente usa http://localhost:4200 o https://localhost:4200.
    // Es buena práctica permitir ambas versiones y puertos consecutivos.
    policy.WithOrigins(
        "http://localhost:4200",
        "https://localhost:4200",
        "http://localhost:4201",
        "https://localhost:4201"
    )
    .AllowAnyHeader()
    .AllowAnyMethod();
});
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseCors("AllowReactApp");

//app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
