using System.Text;
using BuddyBackendApi.ApplicationServices.Interfaces;
using BuddyBackendApi.DomainModel;
using BuddyBackendApi.Infrastructure.AWSStubs.Services;
using Microsoft.AspNetCore.Mvc;

namespace BuddyBackendApi.Controllers;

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

    [HttpGet("last-emails")]
    [TypeFilter(typeof(DevEnvOnlyAttribute))]
    public IActionResult GetLastEmails()
    {
        if (_serviceProvider.GetService<IEmailSendService>() is not StubEmailSendService stubEmailService)
            return NotFound();

        return Ok(stubEmailService.PopEmails());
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
