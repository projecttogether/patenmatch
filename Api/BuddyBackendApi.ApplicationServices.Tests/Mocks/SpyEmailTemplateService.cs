using System.Collections.Generic;
using System.Threading.Tasks;
using BuddyBackendApi.ApplicationServices.Interfaces;

namespace BuddyBackendApi.ApplicationServices.Tests.Mocks;

public class SpyEmailSendService : IEmailSendService
{
    public record Email(string Destination, string Subject);

    public ICollection<Email> Emails { get; } = new List<Email>();

    public bool EmailSent { get; private set; }

    public Task Send(string destinationEmail, string subject, string htmlContent, string textContent)
    {
        EmailSent = true;
        Emails.Add(new Email(destinationEmail, subject));

        return Task.CompletedTask;
    }
}
