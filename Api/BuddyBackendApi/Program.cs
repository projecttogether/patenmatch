using BuddyBackendApi;
using BuddyBackendApi.ApplicationServices.Interfaces;
using BuddyBackendApi.ApplicationServices.Services;
using BuddyBackendApi.Controllers;
using BuddyBackendApi.DomainServices.Services;
using BuddyBackendApi.DomainServices.Services.ScoreEvaluators;
using BuddyBackendApi.Infrastructure.AWS;
using BuddyBackendApi.Infrastructure.AWS.Services;
using BuddyBackendApi.Infrastructure.GeoPlzDB.Services;
using BuddyBackendApi.Infrastructure.I18n.Services;
using BuddyBackendApi.Infrastructure.LiquidTemplating.Services;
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

// Add infrastructure
var databaseType = builder.Configuration.GetValue<string>("DatabaseType");
switch (databaseType)
{
    case "Postgres":
        builder.Services.AddPostgresInfra(builder.Configuration.GetSection("Postgres").GetValue<string>("ConnectionString"));
        break;
    default:
        throw new ArgumentException("Unknown database type");
}
builder.Services.AddSingleton<IGeoResolveService, PlzGeoResolveService>();
builder.Services.AddScoped<IUrlGenerator, UrlGenerator>();
builder.Services.AddScoped<II18NService, I18NService>();
builder.Services.AddScoped<ITemplateService, TemplateService>();
builder.Services.AddScoped<IEmailTemplateService, EmailTemplateService>();
if (builder.Environment.IsProduction() || builder.Environment.IsStaging())
    builder.Services.AddScoped<IEmailSendService, AwsSesEmailSendService>();
else
    builder.Services.AddSingleton<IEmailSendService, StubEmailSendService>(); // Singleton, because it has state for testing purposes

// Add application services
builder.Services.AddScoped<MatchService>();
builder.Services.AddScoped<MatchStatService>();
builder.Services.AddScoped<OrganizationService>();
builder.Services.AddScoped<NotContactedService>();
builder.Services.AddScoped<TokenService>();

builder.Services.AddScoped<MatchProcessService>();
builder.Services.AddScoped<QaProcessService>();

// Add domain services
// Setup score evaluator
var scoreEvaluator = new ScoreEvaluatorService();
scoreEvaluator.AddEvaluator(new CapacityScoreEvaluator(), 2);
scoreEvaluator.AddEvaluator(new LocationScoreEvaluator(40), 3.5);
scoreEvaluator.AddEvaluator(new RandomScoreEvaluator(), 5.5); // this is also dependent on the capacity, so this needs to be higher than the capacity
builder.Services.AddSingleton(scoreEvaluator);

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
    options.AddPolicy("CorsApi", policyBuilder =>
        policyBuilder.AllowAnyOrigin()
        .AllowAnyHeader()
        .AllowAnyMethod());
});
builder.Services.AddHealthChecks();

var app = builder.Build();

// For the non-development environment, we might need to load a couple of certificates
if (!app.Environment.IsDevelopment())
    AwsCerts.LoadCerts();

// Do migrations if necessary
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
