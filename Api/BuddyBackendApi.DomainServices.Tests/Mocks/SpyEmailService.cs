using System.Threading.Tasks;
using BuddyBackendApi.DomainModel;
using BuddyBackendApi.DomainServices.ApplicationServices;

namespace BuddyBackendApi.DomainServices.Tests.Mocks;

class SpyEmailService : IEmailService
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
