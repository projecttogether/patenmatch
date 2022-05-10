using BuddyBackendApi.DomainModel;
using BuddyBackendApi.DomainServices.Services;

namespace BuddyBackendApi.DomainServices.Tests.Mocks;

class SpyEmailService : IEmailService
{
    public bool EmailSent { get; set; }

    public void SendMatchResultToOrganization(MatchQuery matchQuery, Organization organization)
    {
        EmailSent = true;
    }
}
