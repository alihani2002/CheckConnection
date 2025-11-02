using Ping.Domain.Entities;

namespace Ping.Application.Services
{   
        public interface IPingServices
        {
            Task<IEnumerable<PingData>> GetAllAsync();
            Task<IEnumerable<PingLogs>> GetAllLogsAsync();
            Task<PingData?> GetByIdAsync(int id);
            Task<PingData> CreateAsync(PingData entity);
            Task<bool> UpdateAsync(PingData entity);
            Task<bool> DeleteAsync(int id);

        // 👇 Add this new method
        Task CheckAndUpdateAllAsync();
        }
}

