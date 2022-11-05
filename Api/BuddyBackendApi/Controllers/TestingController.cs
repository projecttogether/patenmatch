using System.Text;
using System.Text.Json.Serialization;
using BuddyBackendApi.ApplicationServices.Interfaces;
using BuddyBackendApi.DomainModel;
using Microsoft.AspNetCore.Mvc;

namespace BuddyBackendApi.Controllers;

public class StubEmailSendService : IEmailSendService
{
    public class LastEmailT
    {
        [JsonPropertyName("recipient")]
        public string? Recipient { get; set; }

        [JsonPropertyName("subject")]
        public string? Subject { get; set; }

        [JsonPropertyName("html")]
        public string? HtmlContent { get; set; }

        [JsonPropertyName("text")]
        public string? TextContent { get; set; }
    }

    private LastEmailT? LastEmail { get; set; }

    public Task Send(string destinationEmail, string subject, string htmlContent, string textContent)
    {
        Console.WriteLine($"[testing] Send email with subject '{subject}' to '{destinationEmail}'");

        LastEmail = new LastEmailT()
        {
            Recipient = destinationEmail,
            Subject = subject,
            HtmlContent = htmlContent,
            TextContent = textContent,
        };
        return Task.CompletedTask;
    }

    public LastEmailT? PopEmail()
    {
        var lastEmail = LastEmail;
        LastEmail = null;
        return lastEmail;
    }
}


/// <summary>
/// Testing controller that is only available in the development environment
/// and is used by the integration tests.
/// </summary>
[ApiController]
[Route("v{version:apiVersion}/[controller]")]
[ApiVersion("1.0")]
public class TestingController : ControllerBase
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ITemplateService _templateService;

    public TestingController(IServiceProvider serviceProvider, ITemplateService templateService)
    {
        _serviceProvider = serviceProvider;
        _templateService = templateService;
    }

    [HttpGet("last-email")]
    [TypeFilter(typeof(DevEnvOnlyAttribute))]
    public IActionResult GetLastEmail()
    {
        if (_serviceProvider.GetService<IEmailSendService>() is not StubEmailSendService stubEmailService)
            return NotFound();

        return Ok(stubEmailService.PopEmail());
    }

    [HttpGet("last-email/html")]
    [TypeFilter(typeof(DevEnvOnlyAttribute))]
    public IActionResult GetLastEmailHtml()
    {
        if (_serviceProvider.GetService<IEmailSendService>() is not StubEmailSendService stubEmailService)
            return NotFound();

        return Content(stubEmailService.PopEmail()?.HtmlContent ?? string.Empty, "text/html");
    }

    [HttpGet("last-email/text")]
    [TypeFilter(typeof(DevEnvOnlyAttribute))]
    public IActionResult GetLastEmailText()
    {
        if (_serviceProvider.GetService<IEmailSendService>() is not StubEmailSendService stubEmailService)
            return NotFound();

        return Ok(stubEmailService.PopEmail()?.TextContent);
    }

    /// <summary>
    /// Endpoint for development to test template rendering (only opened manually)
    /// </summary>
    /// <param name="templateName"></param>
    /// <param name="languageCode"></param>
    /// <returns></returns>
    [HttpGet("template")]
    [TypeFilter(typeof(StagingEnvOnlyAttribute))]
    public IActionResult RenderTemplate([FromQuery(Name = "template_name")] string templateName,
        [FromQuery(Name = "language")] string? languageCode = "en")
    {
        var language = LanguageHelpers.ParseFromCode(languageCode);
        var renderMode = templateName.Contains(".html") ? RenderMode.Html : RenderMode.Text;
        var renderedContent = _templateService.RenderTemplate(templateName, language, renderMode);
        return Content(renderedContent, renderMode == RenderMode.Html ? "text/html" : "text/plain", Encoding.UTF8);
    }
}
