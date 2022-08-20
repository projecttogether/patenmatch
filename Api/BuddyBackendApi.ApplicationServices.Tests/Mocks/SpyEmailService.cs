using System.Threading.Tasks;
using BuddyBackendApi.ApplicationServices.Interfaces;
using BuddyBackendApi.DomainModel;

namespace BuddyBackendApi.ApplicationServices.Tests.Mocks;

public class SpyEmailService : IEmailService
{
    public bool EmailSent { get; set; }

    public Task SendMatchQueryConfirmationToUser(string confirmUrl, MatchQuery matchQuery)
    {
        EmailSent = true;
        return Task.CompletedTask;
    }

    public Task SendMatchResultToOrganization(MatchQuery matchQuery, Organization organization)
    {
        EmailSent = true;
        return Task.CompletedTask;
    }
}
