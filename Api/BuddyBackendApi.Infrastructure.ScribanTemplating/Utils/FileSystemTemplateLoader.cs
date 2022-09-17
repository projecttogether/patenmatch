using System.Reflection;
using Scriban;
using Scriban.Parsing;
using Scriban.Runtime;

namespace BuddyBackendApi.Infrastructure.ScribanTemplating.Utils;

/// <summary>
/// Loads a template from the filesystem
/// </summary>
public class FileSystemTemplateLoader : ITemplateLoader
{
    public string GetPath(TemplateContext context, SourceSpan callerSpan, string templateName)
    {
        var assemblyPath = Assembly.GetExecutingAssembly().Location;
        return Path.Combine(Path.GetDirectoryName(assemblyPath)!, "Templates", templateName);
    }

    public string Load(TemplateContext context, SourceSpan callerSpan, string templatePath)
    {
        return File.ReadAllText(templatePath);
    }

    public ValueTask<string> LoadAsync(TemplateContext context, SourceSpan callerSpan, string templatePath)
    {
        throw new NotImplementedException();
    }
}
