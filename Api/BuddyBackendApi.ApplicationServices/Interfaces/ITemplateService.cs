using BuddyBackendApi.DomainModel;

namespace BuddyBackendApi.ApplicationServices.Interfaces;

/// <summary>
/// Handles templating
/// </summary>
public interface ITemplateService
{
    /// <summary>
    /// Renders the template with the given name
    /// </summary>
    /// <param name="name">Template name</param>
    /// <param name="language">Language</param>
    /// <param name="args">Arguments to pass to the template</param>
    /// <returns>The rendered template (typically HTML)</returns>
    string RenderTemplate(string name, Language language, object? args = null);
}
