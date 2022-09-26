using System.Dynamic;
using System.Reflection;
using System.Text.Encodings.Web;
using BuddyBackendApi.ApplicationServices.Interfaces;
using BuddyBackendApi.DomainModel;
using Fluid;
using Fluid.Values;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.Extensions.FileProviders;

namespace BuddyBackendApi.Infrastructure.LiquidTemplating.Services;

public class TemplateService : ITemplateService
{
    private readonly II18NService _i18NService;
    private readonly FluidParser _parser = new FluidParser();

    public TemplateService(II18NService i18NService)
    {
        _i18NService = i18NService;
    }

    private static string GetTemplateRoot()
    {
        var assemblyPath = Assembly.GetExecutingAssembly().Location;
        return Path.Combine(Path.GetDirectoryName(assemblyPath)!, "Templates");
    }

    private static string GetTemplateContent(string name)
    {
        var fullPath = Path.Combine(GetTemplateRoot(), name);
        return File.ReadAllText(fullPath);
    }

    public string RenderTemplate(string templateName, Language language, RenderMode mode, object? args)
    {
        // Interpret null args as empty object
        args ??= new { };

        var source = GetTemplateContent(templateName);
        var template = _parser.Parse(source);

        var options = new TemplateOptions();
        options.FileProvider = new PhysicalFileProvider(GetTemplateRoot());

        options.Filters.AddFilter("t", (stringId, arguments, templateContext) =>
        {
            var translated = _i18NService.Translate(stringId.ToStringValue(), language);

            if (arguments.Count > 0)
            {
                foreach (var (name, value) in arguments.Names.Zip(arguments.Values))
                {
                    if (value.Type == FluidValues.String)
                        translated = translated.Replace("{{" + name + "}}", value.ToStringValue());
                }
            }

            return new StringValue(translated);
        });

        var model = (IDictionary<string, object>) new ExpandoObject();
        foreach (var prop in args.GetType().GetProperties())
            model.Add(prop.Name, prop.GetValue(args)!);

        model.Add("rtl", LanguageHelpers.IsRtl(language));

        var context = new TemplateContext(model, options);
        return template.Render(context, mode == RenderMode.Html ? HtmlEncoder.Default : NullHtmlEncoder.Default);
    }
}
