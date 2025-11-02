using Microsoft.EntityFrameworkCore;
using Ping.Domain.Entities;

namespace Ping.Application.Common.Interfaces
{
    public interface IApplicationDbContext
    {
        public DbSet<PingData> PingsData { get; set; }
        public DbSet<PingLogs> PingsLogs { get; set; }

        int SaveChanges();
    }
}
