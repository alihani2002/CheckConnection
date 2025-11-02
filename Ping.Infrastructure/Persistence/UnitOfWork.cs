using Pi.Infrastructure.Persistence.Repositories;
using Ping.Application.Common.Interfaces;
using Ping.Application.Common.Interfaces.Repositories;
using Ping.Domain.Entities;

namespace Ping.Infrastructure.Persistence
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _context;

        public UnitOfWork(ApplicationDbContext context)
        {
            _context = context;

        }

        public IBaseRepository<ApplicationUser> Users => new BaseRepository<ApplicationUser>(_context);

        public IBaseRepository<PingData> PingsData => new BaseRepository<PingData>(_context);
        public IBaseRepository<PingLogs> PingsLogs => new BaseRepository<PingLogs>(_context);

        public int Complete()
        {
            return _context.SaveChanges();
        }
    }
}