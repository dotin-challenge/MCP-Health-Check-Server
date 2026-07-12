
using McpServer.Api.Sessions;
using McpServer.Api.Tools;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddSwaggerGen();



builder.Services.AddSingleton<SessionStore>();

builder.Services.AddHttpClient<CheckApiStatusTool>(c =>
{
	c.Timeout = TimeSpan.FromMilliseconds(3000);
});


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


public partial class Program { }