using System.Text.Json.Serialization;
using BuddyBackendApi.ApplicationServices.Interfaces;

namespace BuddyBackendApi.Infrastructure.AWSStubs.Services;

public class StubEmailSendService : IEmailSendService
{
    public class LastEmailT
    {
        [JsonPropertyName("recipient")]
        public string? Recipient { get; set; }

        [JsonPropertyName("subject")]
        public string? Subject { get; set; }

        [JsonPropertyName("html")]
        public string? HtmlContent { get; set; }

        [JsonPropertyName("text")]
        public string? TextContent { get; set; }
    }

    private readonly Queue<LastEmailT> _lastEmails = new Queue<LastEmailT>();

    public Task Send(string destinationEmail, string subject, string htmlContent, string textContent)
    {
        Console.WriteLine($"[testing] Send email with subject '{subject}' to '{destinationEmail}'");

        _lastEmails.Enqueue(new LastEmailT()
        {
            Recipient = destinationEmail,
            Subject = subject,
            HtmlContent = htmlContent,
            TextContent = textContent,
        });
        return Task.CompletedTask;
    }

    public LastEmailT? PopEmail()
    {
        if (_lastEmails.Count == 0)
            return null;

        return _lastEmails.Dequeue();
    }

    public ICollection<LastEmailT> PopEmails()
    {
        var emails = _lastEmails.ToList();
        _lastEmails.Clear();
        return emails;
    }
}
