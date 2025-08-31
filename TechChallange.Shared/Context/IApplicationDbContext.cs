using Microsoft.EntityFrameworkCore;
using TechChallangeSub.Shared.Entities;

namespace TechChallangeSub.Shared.Context
{
    public interface IApplicationDbContext
    {
        DbSet<Contact> Contacts { get; set; }
        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
