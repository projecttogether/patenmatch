using System.Text.Json;
using Amazon;
using Amazon.SimpleEmail;
using Amazon.SimpleEmail.Model;
using BuddyBackendApi.DomainModel;
using BuddyBackendApi.DomainServices.ApplicationServices;
using BuddyBackendApi.DomainServices.Services;

namespace BuddyBackendApi.Infrastructure.AWS.Services;

internal class MatchConfirmationQueryTemplateParams
{

}

public class AwsSesEmailService : IEmailService, IDisposable
{
    private readonly EmailConfig _emailConfig;
    private readonly AwsConfig _awsConfig;

    private readonly AmazonSimpleEmailServiceClient _client;

    private const string MatchQueryConfirmationSubject = "Match query confirmation"; // TODO

    public AwsSesEmailService(EmailConfig emailConfig, AwsConfig awsConfig)
    {
        _emailConfig = emailConfig;
        _awsConfig = awsConfig;

        _client = new AmazonSimpleEmailServiceClient(RegionEndpoint.GetBySystemName(_awsConfig.Region));
    }

    public void Dispose()
    {
        _client.Dispose();
    }

    public async Task SendMatchQueryConfirmationToUser(string token, MatchQuery matchQuery)
    {
        /*var templateParams = new MatchConfirmationQueryTemplateParams()
        {
            // TODO
        };

        var sendRequest = new SendTemplatedEmailRequest()
        {
            Source = _emailConfig.FromAddress,
            Destination =
            {
                ToAddresses = new List<string>() { matchQuery.Email },
            },
            Template = "TODO_TEMPLATE",
            TemplateData = JsonSerializer.Serialize(templateParams),
            ConfigurationSetName = "TODO",
        };

        await _client.SendTemplatedEmailAsync(sendRequest);*/

        await SendEmail(matchQuery.Email, MatchQueryConfirmationSubject,
            $"Match query confirmation: https://api.buddyapp.do-not.press/v1/matchquery/by-token?token={token}");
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
