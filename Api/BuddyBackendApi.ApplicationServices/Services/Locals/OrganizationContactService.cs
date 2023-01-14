using BuddyBackendApi.ApplicationServices.Interfaces;
using BuddyBackendApi.DomainServices.Repositories;

namespace BuddyBackendApi.ApplicationServices.Services.Locals;

/// <summary>
/// Contact data of the local
/// </summary>
/// <param name="FirstName"></param>
/// <param name="LastName"></param>
/// <param name="Email"></param>
/// <param name="ZipCode"></param>
/// <param name="SpokenLanguages"></param>
public record LocalContactData(
    string FirstName,
    string LastName,
    string Email,
    int ZipCode,
    string SpokenLanguages
);

/// <summary>
/// Manages contact to the organization via the contact form
/// </summary>
public class OrganizationContactService
{
    private readonly IEmailTemplateService _emailTemplateService;
    private readonly IEmailSendService _emailSendService;
    private readonly IOrganizationRepository _organizationRepository;

    public OrganizationContactService(IEmailTemplateService emailTemplateService, IEmailSendService emailSendService,
        IOrganizationRepository organizationRepository)
    {
        _emailTemplateService = emailTemplateService;
        _emailSendService = emailSendService;
        _organizationRepository = organizationRepository;
    }

    /// <summary>
    /// Contacts the organization via email and leave them the local's contact data
    /// </summary>
    /// <param name="contactData">Local's contact data</param>
    /// <param name="organizationId">Organization id of the addressed organization</param>
    /// <exception cref="OrganizationNotFoundException">Thrown if an invalid organization id is passed</exception>
    public async Task ContactOrganization(LocalContactData contactData, Guid organizationId)
    {
        var organization = await _organizationRepository.FindById(organizationId);
        if (organization == null)
            throw new OrganizationNotFoundException();

        var formattedEmail = _emailTemplateService.FormatLocalsContactOrganization(contactData, organization);
        await _emailSendService.Send(organization.Email, formattedEmail.Subject, formattedEmail.HtmlContent,
            formattedEmail.TextContent);
    }
}
