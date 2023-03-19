using System.Collections.Generic;
using System.Threading.Tasks;
using Patenmatch.Domain.Model.Locals;
using Patenmatch.Domain.Repositories.Locals;

namespace Patenmatch.Domain.Tests.Mocks.Locals;

public class FakeContactOrganizationStatRepository : IContactOrganizationStatRepository
{
    public ICollection<ContactOrganizationStat> Stats { get; } = new List<ContactOrganizationStat>();

    public Task Create(ContactOrganizationStat stat)
    {
        Stats.Add(stat);
        return Task.CompletedTask;
    }
}
