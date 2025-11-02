
using Ping.Application.Common.Interfaces.Repositories;
using Ping.Domain.Entities;

namespace Ping.Application.Common.Interfaces
{
    public interface IUnitOfWork
    {
        IBaseRepository<PingData> PingsData { get; }
        IBaseRepository<PingLogs> PingsLogs { get; }

        int Complete();

    }
}
