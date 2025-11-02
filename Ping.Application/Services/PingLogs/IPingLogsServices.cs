using Ping.Domain.Entities;

namespace Ping.Application.Services
{
    public interface IPingLogsServices
    {
        /// <summary>
        /// Retrieves all ping logs with their related device information.
        /// </summary>
        Task<IEnumerable<PingLogs>> GetAllAsync();

        /// <summary>
        /// Retrieves all ping logs for a specific device (PingDataId).
        /// </summary>
        Task<IEnumerable<PingLogs>> GetByPingDataIdAsync(int pingDataId);
    }
}
