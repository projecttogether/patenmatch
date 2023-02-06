using BuddyBackendApi.ApplicationServices.Interfaces;
using BuddyBackendApi.DomainModel;
using BuddyBackendApi.DomainModel.Locals;
using BuddyBackendApi.DomainServices.Repositories;
using BuddyBackendApi.DomainServices.Repositories.Locals;

namespace BuddyBackendApi.ApplicationServices.Services.Locals;

/// <summary>
/// Contact data of the local
/// </summary>
/// <param name="FirstName"></param>
/// <param name="LastName"></param>
/// <param name="Email"></param>
/// <param name="ZipCode"></param>
/// <param name="SpokenLanguages"></param>
/// <param name="TargetGroups"></param>
public record LocalContactData(
    string FirstName,
    string LastName,
    string Email,
    int ZipCode,
    string SpokenLanguages,
    Language PageLanguage,
    IEnumerable<TargetGroup> TargetGroups
);

public class InvalidCaptchaException : Exception
{
}

/// <summary>
/// Manages contact to the organization via the contact form
/// </summary>
public class OrganizationContactService
{
    private readonly IEmailTemplateService _emailTemplateService;
    private readonly IEmailSendService _emailSendService;
    private readonly IGeoResolveService _geoResolveService;
    private readonly ICaptchaVerifyService _captchaVerifyService;

    private readonly IOrganizationRepository _organizationRepository;
    private readonly IContactOrganizationStatRepository _contactOrganizationStatRepository;

    public OrganizationContactService(IEmailTemplateService emailTemplateService, IEmailSendService emailSendService,
        IGeoResolveService geoResolveService, ICaptchaVerifyService captchaVerifyService,
        IOrganizationRepository organizationRepository, IContactOrganizationStatRepository contactOrganizationStatRepository)
    {
        _emailTemplateService = emailTemplateService;
        _emailSendService = emailSendService;
        _geoResolveService = geoResolveService;
        _captchaVerifyService = captchaVerifyService;

        _organizationRepository = organizationRepository;
        _contactOrganizationStatRepository = contactOrganizationStatRepository;
    }

    /// <summary>
    /// Contacts the organization via email and leave them the local's contact data
    /// </summary>
    /// <param name="contactData">Local's contact data</param>
    /// <param name="organizationId">Organization id of the addressed organization</param>
    /// <param name="captchaToken">Captcha token response</param>
    /// <exception cref="OrganizationNotFoundException">Thrown if an invalid organization id is passed</exception>
    /// <exception cref="InvalidPostalAddressException">If the passed address was invalid in some way</exception>
    /// <exception cref="InvalidCaptchaException">Captcha answer was incorrect</exception>
    public async Task ContactOrganization(LocalContactData contactData, Guid organizationId, string captchaToken)
    {
        var organization = await _organizationRepository.FindById(organizationId);
        if (organization == null)
            throw new OrganizationNotFoundException();

        // Verify captcha
        if (!await _captchaVerifyService.Verify(captchaToken))
            throw new InvalidCaptchaException();

        // Resolve the address here to fail early if an invalid zip code was passed
        var location = await _geoResolveService.ResolveAddress(contactData.ZipCode.ToString());

        // Send email to organization
        var formattedEmailToOrg = _emailTemplateService.FormatLocalsContactOrganization(contactData, organization);
        await _emailSendService.Send(organization.Email, formattedEmailToOrg.Subject, formattedEmailToOrg.HtmlContent,
            formattedEmailToOrg.TextContent);

        // Send confirmation email to user
        var formattedConfirmEmailToUser =
            _emailTemplateService.FormatLocalsConfirmToUser(contactData, organization.Name);
        await _emailSendService.Send(contactData.Email, formattedConfirmEmailToUser.Subject,
            formattedConfirmEmailToUser.HtmlContent, formattedConfirmEmailToUser.TextContent);

        // Store statistic
        await _contactOrganizationStatRepository.Create(new ContactOrganizationStat(organization.Id, location,
            contactData.TargetGroups));
    }
}
