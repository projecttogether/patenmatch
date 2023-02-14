using System.Collections.Generic;
using System.Threading.Tasks;
using BuddyBackendApi.DomainModel.Locals;
using BuddyBackendApi.DomainServices.Repositories.Locals;

namespace BuddyBackendApi.DomainServices.Tests.Mocks.Locals;

public class FakeContactOrganizationStatRepository : IContactOrganizationStatRepository
{
    public ICollection<ContactOrganizationStat> Stats { get; } = new List<ContactOrganizationStat>();

    public Task Create(ContactOrganizationStat stat)
    {
        Stats.Add(stat);
        return Task.CompletedTask;
    }
}
