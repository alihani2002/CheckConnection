using Ping.Domain.Entities;

namespace Ping.WebUI.Models
{
    public class PingDataDetailsViewModel
    {
        public PingData PingData { get; set; } = null!;
        public List<PingLogs> Logs { get; set; } = new();
    }
}
