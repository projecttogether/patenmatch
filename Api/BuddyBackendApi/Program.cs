using BuddyBackendApi;
using BuddyBackendApi.DomainModel.Score;
using BuddyBackendApi.DomainServices.ApplicationServices;
using BuddyBackendApi.DomainServices.Repositories;
using BuddyBackendApi.DomainServices.Services;
using BuddyBackendApi.Infrastructure.AWS;
using BuddyBackendApi.Infrastructure.AWS.Repositories;
using BuddyBackendApi.Infrastructure.AWS.Services;
using BuddyBackendApi.Infrastructure.GeoPlzDB.Services;
using BuddyBackendApi.Infrastructure.MongoDB;
using BuddyBackendApi.Infrastructure.MongoDB.Repositories;
using BuddyBackendApi.Infrastructure.PostgresEFCore;
using BuddyBackendApi.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add configuration singletons
builder.Services.AddSingleton(builder.Configuration.GetSection("Api").Get<ApiConfig>());
builder.Services.AddSingleton(builder.Configuration.GetSection("Email").Get<EmailConfig>());
builder.Services.AddSingleton(builder.Configuration.GetSection("Jwt").Get<JwtOptions>());
var awsConfig = builder.Configuration.GetSection("AWS").Get<AwsConfig>();
builder.Services.AddSingleton(awsConfig);

// Setup score evaluator
var scoreEvaluator = new OverallScoreEvaluator();
scoreEvaluator.AddEvaluator(new CapacityScoreEvaluator(), 6.5);
scoreEvaluator.AddEvaluator(new LocationScoreEvaluator(40), 3.5);
builder.Services.AddSingleton(scoreEvaluator);

// Add repositories
var databaseType = builder.Configuration.GetValue<string>("DatabaseType");
switch (databaseType)
{
    case "MongoDB":
        builder.Services.AddSingleton(builder.Configuration.GetSection("MongoDB").Get<MongoConfig>());
        builder.Services.AddSingleton<MongoContext>();
        builder.Services.AddScoped<IOrganizationRepository, MongoDbOrganizationRepository>();
        builder.Services.AddScoped<IMatchStatRepository, MongoDbMatchStatRepository>();
        builder.Services.AddScoped<IEmailService, StubEmailService>();
        break;
    case "AWS":
        var context = new DynamoDbContext(awsConfig);
        await context.InitTables();
        builder.Services.AddSingleton(context);
        builder.Services.AddScoped<IOrganizationRepository, AwsDynamoDbOrganizationRepository>();
        builder.Services.AddScoped<IMatchStatRepository, AwsDynamoDbMatchStatRepository>();
        break;
    case "Postgres":
        builder.Services.AddPostgresInfra(builder.Configuration.GetSection("Postgres").GetValue<string>("ConnectionString"));
        break;
    default:
        throw new ArgumentException("Unknown database type");
}

// Add application services
builder.Services.AddSingleton<IGeoResolveService, PlzGeoResolveService>();
builder.Services.AddScoped<IUrlGenerator, UrlGenerator>();
if (builder.Environment.IsProduction())
    builder.Services.AddScoped<IEmailService, AwsSesEmailService>();
else
    builder.Services.AddSingleton<IEmailService, StubEmailService>(); // Singleton, because it has state for testing purposes

// Add domain services
builder.Services.AddScoped<MatchService>();
builder.Services.AddScoped<MatchQueryTokenService>();
builder.Services.AddScoped<MatchStatService>();
builder.Services.AddScoped<MatchProcessService>();
builder.Services.AddScoped<OrganizationService>();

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
        builder.AllowAnyOrigin()
        .AllowAnyHeader()
        .AllowAnyMethod());
});
builder.Services.AddHealthChecks();

var app = builder.Build();

// Do migrations if necessary
AwsCerts.LoadCerts();
if (databaseType == "Postgres")
{
    using var scope = app.Services.CreateScope();
    scope.ServiceProvider.GetRequiredService<EfContext>().Database.Migrate();
}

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
app.MapHealthChecks("/healthz");

app.Run();
