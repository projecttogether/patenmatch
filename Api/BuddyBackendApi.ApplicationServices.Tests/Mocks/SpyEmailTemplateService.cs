using System.Threading.Tasks;
using BuddyBackendApi.ApplicationServices.Interfaces;

namespace BuddyBackendApi.ApplicationServices.Tests.Mocks;

public class SpyEmailSendService : IEmailSendService
{
    public bool EmailSent { get; set; }

    public Task Send(string destinationEmail, string subject, string htmlContent, string textContent)
    {
        EmailSent = true;
        return Task.CompletedTask;
    }
}
