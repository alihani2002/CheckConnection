using Microsoft.EntityFrameworkCore;
using Ping.Application.Common.Interfaces;
using Ping.Domain.Entities;

namespace Ping.Application.Services
{
    public class PingLogsServices : IPingLogsServices
    {
        private readonly IUnitOfWork _unitOfWork;

        public PingLogsServices(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        /// <summary>
        /// Retrieves all ping logs with their related device information.
        /// </summary>
        public async Task<IEnumerable<PingLogs>> GetAllAsync()
        {
            var logs = _unitOfWork.PingsLogs
                .GetQueryable()
                .Include(l => l.PingData)
                .OrderByDescending(l => l.StartDate);

            return await Task.FromResult(logs.ToList());
        }

        /// <summary>
        /// Retrieves all ping logs for a specific PingData (device) by its ID.
        /// </summary>
        public async Task<IEnumerable<PingLogs>> GetByPingDataIdAsync(int pingDataId)
        {
            var logs = _unitOfWork.PingsLogs
                .GetQueryable()
                .Include(l => l.PingData)
                .Where(l => l.PingDataId == pingDataId)
                .OrderByDescending(l => l.StartDate);

            return await Task.FromResult(logs.ToList());
        }
    }
}
