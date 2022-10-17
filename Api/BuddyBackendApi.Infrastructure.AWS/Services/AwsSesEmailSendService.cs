using Amazon;
using Amazon.SimpleEmail;
using Amazon.SimpleEmail.Model;
using BuddyBackendApi.ApplicationServices.Interfaces;

namespace BuddyBackendApi.Infrastructure.AWS.Services;

public sealed class AwsSesEmailSendService : IEmailSendService, IDisposable
{
    private readonly EmailConfig _emailConfig;
    private readonly AwsConfig _awsConfig;

    private readonly AmazonSimpleEmailServiceClient _client;

    /// <summary>
    /// Limits the amount of emails send per second to 10 (=1000ms/100) to not exceed email send rate
    /// </summary>
    private const int WaitMillisecondsAfterSend = 100;

    public AwsSesEmailSendService(EmailConfig emailConfig, AwsConfig awsConfig)
    {
        _emailConfig = emailConfig;
        _awsConfig = awsConfig;

        _client = new AmazonSimpleEmailServiceClient(RegionEndpoint.GetBySystemName(awsConfig.Region));
    }

    public void Dispose()
    {
        _client.Dispose();
    }

    public async Task Send(string destinationEmail, string subject, string htmlContent, string textContent)
    {
        var sendRequest = new SendEmailRequest()
        {
            Source = _emailConfig.FromAddress,
            Destination = new Destination()
            {
                ToAddresses = new List<string>() { destinationEmail },
            },
            ConfigurationSetName = "api-emails", // TODO: Add project prefix
            Message = new Message()
            {
                Subject = new Content(subject),
                Body = new Body()
                {
                    Html = new Content(htmlContent),
                    Text = new Content(textContent)
                }
            }
        };

        await _client.SendEmailAsync(sendRequest);

        await Task.Delay(WaitMillisecondsAfterSend);
    }
}
