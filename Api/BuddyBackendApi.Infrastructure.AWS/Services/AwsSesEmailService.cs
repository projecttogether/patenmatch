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

    private readonly AmazonSimpleEmailServiceClient _client;

    public AwsSesEmailService(EmailConfig emailConfig, AwsConfig awsConfig)
    {
        _emailConfig = emailConfig;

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
            Template = $"confirm-email-{languageCode}",
            TemplateData = JsonSerializer.Serialize(new
            {
                first_name = matchQuery.FirstName,
                last_name = matchQuery.LastName,
                confirm_url = confirmUrl,
            }),
        };

        await _client.SendTemplatedEmailAsync(sendRequest);
    }

    public async Task SendMatchResultToOrganization(MatchQuery matchQuery, Organization organization)
    {
        await SendEmail(matchQuery.Email, "Match from buddyapp",
            $"You've got a match: {JsonSerializer.Serialize(matchQuery)}");
    }

    private async Task SendEmail(string to, string subject, string body)
    {
        var sendRequest = new SendEmailRequest()
        {
            Source = _emailConfig.FromAddress,
            Destination = new Destination()
            {
                ToAddresses = new List<string>() { to },
            },
            ConfigurationSetName = "api-emails",
            Message = new Message()
            {
                Body = new Body(new Content(body)),
                Subject = new Content(subject),
            },
        };

        await _client.SendEmailAsync(sendRequest);
    }
}
