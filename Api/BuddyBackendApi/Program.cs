using BuddyBackendApi.DomainModel.Score;
using BuddyBackendApi.DomainServices.Repositories;
using BuddyBackendApi.DomainServices.Services;
using BuddyBackendApi.Infrastructure.AWS;
using BuddyBackendApi.Infrastructure.AWS.Repositories;
using BuddyBackendApi.Infrastructure.AWS.Services;
using BuddyBackendApi.Infrastructure.GCloudDatastore;
using BuddyBackendApi.Infrastructure.GCloudDatastore.Repositories;
using BuddyBackendApi.Infrastructure.GeoPlzDB.Services;
using BuddyBackendApi.Infrastructure.MongoDB;
using BuddyBackendApi.Infrastructure.MongoDB.Repositories;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

// Setup score evaluator
var scoreEvaluator = new OverallScoreEvaluator();
scoreEvaluator.AddEvaluator(new CapacityScoreEvaluator(), 1.0);
scoreEvaluator.AddEvaluator(new LocationScoreEvaluator(100), 10.0);
builder.Services.AddSingleton(scoreEvaluator);

builder.Services.AddSingleton(builder.Configuration.GetSection("Email").Get<EmailConfig>());

// Add services to the container.
var databaseType = builder.Configuration.GetValue<string>("DatabaseType");
switch (databaseType)
{
    case "MongoDB":
        builder.Services.AddSingleton(builder.Configuration.GetSection("MongoDB").Get<MongoConfig>());
        builder.Services.AddScoped<MongoContext>();
        builder.Services.AddScoped<IOrganizationRepository, OrganizationRepositoryMongoDb>();
        builder.Services.AddScoped<IEmailService, StubEmailService>();
        break;
    case "Firestore":
        builder.Services.AddSingleton(builder.Configuration.GetSection("Firestore").Get<DatastoreConfig>());
        builder.Services.AddScoped<DatastoreContext>();
        builder.Services.AddScoped<IOrganizationRepository, OrganizationRepositoryGCloudDatastore>();
        builder.Services.AddScoped<IEmailService, StubEmailService>();
        break;
    case "AWS":
        var awsConfig = builder.Configuration.GetSection("AWS").Get<AwsConfig>();
        var context = new DynamoDbContext(awsConfig);
        await context.InitTables();
        builder.Services.AddSingleton(context);
        builder.Services.AddSingleton(awsConfig);
        builder.Services.AddScoped<IOrganizationRepository, AwsDynamoDbOrganizationRepository>();
        builder.Services.AddScoped<IEmailService, AwsSesEmailService>();
        break;
    default:
        throw new ArgumentException("Unknown database type");
}

builder.Services.AddScoped<MatchService>();
builder.Services.AddSingleton<IGeoResolveService, PlzGeoResolveService>();
builder.Services.AddSingleton(builder.Configuration.GetSection("Jwt").Get<JwtOptions>());
builder.Services.AddScoped<MatchQueryTokenService>();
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
