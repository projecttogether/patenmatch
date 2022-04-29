using BuddyBackendApi.DomainModel.Score;
using BuddyBackendApi.DomainServices.Repositories;
using BuddyBackendApi.DomainServices.Services;
using BuddyBackendApi.InfrastructureMongoDB;
using BuddyBackendApi.InfrastructureMongoDB.Repositories;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

// Setup score evaluator
var scoreEvaluator = new OverallScoreEvaluator();
scoreEvaluator.AddEvaluator(new CapacityScoreEvaluator(100), 1.0);
scoreEvaluator.AddEvaluator(new LocationScoreEvaluator(100), 10.0);
builder.Services.AddSingleton(scoreEvaluator);

// Add services to the container.
builder.Services.AddSingleton(builder.Configuration.GetSection("MongoDB").Get<MongoConfig>());
builder.Services.AddScoped<MongoContext>();
builder.Services.AddScoped<IOrganizationRepository, OrganizationRepositoryMongoDb>();
builder.Services.AddScoped<MatchService>();

builder.Services.AddControllers();
builder.Services.AddRouting(options => options.LowercaseUrls = true);
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddApiVersioning(options =>
{
    options.DefaultApiVersion = new ApiVersion(1, 0);
});
builder.Services.AddCors(options =>
{
    options.AddPolicy("CorsApi", builder =>
        builder.WithOrigins("http://localhost:4200")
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

//app.UseHttpsRedirection();

app.UseAuthorization();

app.UseCors("CorsApi");

app.MapControllers();

app.Run();
