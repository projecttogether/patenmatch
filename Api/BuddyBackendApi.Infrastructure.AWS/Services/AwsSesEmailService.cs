using System.Text.Json;
using Amazon;
using Amazon.SimpleEmail;
using Amazon.SimpleEmail.Model;
using BuddyBackendApi.DomainModel;
using BuddyBackendApi.DomainServices.Services;

namespace BuddyBackendApi.Infrastructure.AWS.Services;

internal class MatchConfirmationQueryTemplateParams
{

}

public class AwsSesEmailService : IEmailService, IDisposable
{
    private readonly EmailConfig _config;

    private readonly AmazonSimpleEmailServiceClient
        _client = new AmazonSimpleEmailServiceClient(RegionEndpoint.EUWest1);

    private const string MatchQueryConfirmationSubject = "Match query confirmation mail (TODO)";

    public AwsSesEmailService(EmailConfig config)
    {
        _config = config;
    }

    public void Dispose()
    {
        _client.Dispose();
    }

    public async Task SendMatchQueryConfirmationToUser(string token, MatchQuery matchQuery)
    {
        var templateParams = new MatchConfirmationQueryTemplateParams()
        {
            // TODO
        };

        var sendRequest = new SendTemplatedEmailRequest()
        {
            Source = _config.FromAddress,
            Destination =
            {
                ToAddresses = new List<string>() { matchQuery.Email },
            },
            Template = "TODO_TEMPLATE",
            TemplateData = JsonSerializer.Serialize(templateParams),
            ConfigurationSetName = "TODO",
        };

        await _client.SendTemplatedEmailAsync(sendRequest);
    }

    public Task SendMatchResultToOrganization(MatchQuery matchQuery, Organization organization)
    {
        throw new NotImplementedException();
    }
}
