using BuddyBackendApi.DomainModel.Locals;
using BuddyBackendApi.DomainServices.Repositories.Locals;

namespace BuddyBackendApi.Infrastructure.PostgresEFCore.Repositories.Locals;

public class EfContactOrganizationStatRepository : IContactOrganizationStatRepository
{
    private readonly EfContext _context;

    public EfContactOrganizationStatRepository(EfContext context)
    {
        _context = context;
    }

    public Task Create(ContactOrganizationStat stat)
    {
        _context.LocalsContactOrganizationStats.Add(stat);
        return _context.SaveChangesAsync();
    }
}
