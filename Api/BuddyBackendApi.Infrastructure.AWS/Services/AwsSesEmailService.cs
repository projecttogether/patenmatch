using System.Text.Json;
using Amazon;
using Amazon.SimpleEmail;
using Amazon.SimpleEmail.Model;
using BuddyBackendApi.DomainModel;
using BuddyBackendApi.DomainServices.ApplicationServices;

namespace BuddyBackendApi.Infrastructure.AWS.Services;

public sealed class AwsSesEmailService : IEmailService, IDisposable
{
    private readonly EmailConfig _emailConfig;
    private readonly AwsConfig _awsConfig;

    private readonly AmazonSimpleEmailServiceClient _client;

    public AwsSesEmailService(EmailConfig emailConfig, AwsConfig awsConfig)
    {
        _emailConfig = emailConfig;
        _awsConfig = awsConfig;

        _client = new AmazonSimpleEmailServiceClient(RegionEndpoint.GetBySystemName(awsConfig.Region));
    }

    public void Dispose()
    {
        _client.Dispose();
    }

    public async Task SendMatchQueryConfirmationToUser(string confirmUrl, MatchQuery matchQuery)
    {
        var languageCode = LanguageHelpers.ToCode(matchQuery.Language);

        var sendRequest = new SendTemplatedEmailRequest()
        {
            Source = _emailConfig.FromAddress,
            Destination = new Destination()
            {
                ToAddresses = new List<string>() { matchQuery.Email },
            },
            ConfigurationSetName = "api-emails",
            Template = $"{_awsConfig.ProjectPrefix}-confirm-email-{languageCode}",
            TemplateData = JsonSerializer.Serialize(new
            {
                first_name = matchQuery.FirstName,
                last_name = matchQuery.LastName,
                confirm_url = confirmUrl,
                integration_name = matchQuery.IntegrationName,
                integration_url = matchQuery.IntegrationUrl,
            }),
        };

        await _client.SendTemplatedEmailAsync(sendRequest);
    }

    public async Task SendMatchResultToOrganization(MatchQuery matchQuery, Organization organization)
    {
        var sendRequest = new SendTemplatedEmailRequest()
        {
            Source = _emailConfig.FromAddress,
            Destination = new Destination()
            {
                ToAddresses = new List<string>() { organization.Email },
            },
            ConfigurationSetName = "api-emails",
            Template = $"{_awsConfig.ProjectPrefix}-match-result-de",
            TemplateData = JsonSerializer.Serialize(new
            {
                organization_name = organization.Name,
                first_name = matchQuery.FirstName,
                last_name = matchQuery.LastName,
                email = matchQuery.Email,
                language = LanguageHelpers.ToHumanFriendlyGerman(matchQuery.Language),
                target_group_name = TargetGroupNames.Get(matchQuery.TargetGroup, Language.German).Name,
                postal_address = matchQuery.PostalAddress,
            }),
        };

        await _client.SendTemplatedEmailAsync(sendRequest);
    }
}
