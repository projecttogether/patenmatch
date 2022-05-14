using BuddyBackendApi.DomainModel;
using BuddyBackendApi.DomainServices.Services;

namespace BuddyBackendApi.DomainServices.Tests.Mocks;

class SpyEmailService : IEmailService
{
    public bool EmailSent { get; set; }

    public void SendMatchQueryConfirmationToUser(string token, MatchQuery matchQuery)
    {
        EmailSent = true;
    }

    public void SendMatchResultToOrganization(MatchQuery matchQuery, Organization organization)
    {
        EmailSent = true;
    }
}
