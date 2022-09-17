using System.Reflection;
using BuddyBackendApi.ApplicationServices.Interfaces;
using BuddyBackendApi.DomainModel;
using BuddyBackendApi.Infrastructure.ScribanTemplating.Utils;
using Scriban;
using Scriban.Runtime;

namespace BuddyBackendApi.Infrastructure.ScribanTemplating.Services;

public class TemplateService : ITemplateService
{
    private readonly II18NService _i18NService;

    public TemplateService(II18NService i18NService)
    {
        _i18NService = i18NService;
    }

    private string GetTemplateContent(string name)
    {
        var assemblyPath = Assembly.GetExecutingAssembly().Location;
        var fullPath = Path.Combine(Path.GetDirectoryName(assemblyPath)!, "Templates", $"{name}.html.liquid");
        return File.ReadAllText(fullPath);
    }

    public string RenderTemplate(string name, Language language, object? args)
    {
        var context = new TemplateContext { TemplateLoader = new FileSystemTemplateLoader() };
        var scriptObject = new ScriptObject();
        scriptObject.Import(args);
        scriptObject.Import("t",
            new Func<string, string>(stringId => _i18NService.Translate(stringId, language)));
        context.PushGlobal(scriptObject);

        var template = Template.Parse(GetTemplateContent(name));
        return template.Render(context);
    }
}
