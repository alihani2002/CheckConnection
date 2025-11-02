using Ping.Domain.Common;

namespace Ping.Domain.Entities
{
    /// <summary>
    /// Represents a network device to be monitored.
    /// </summary>
    public class PingData : BaseEntity
    {
        /// <summary>
        /// The name of the device or server.
        /// </summary>
        public string? Name { get; set; }

        /// <summary>
        /// The IPv4 or hostname to ping.
        /// </summary>
        public string? IPAddress { get; set; }

        /// <summary>
        /// Indicates whether the device is currently reachable.
        /// </summary>
        public bool IsConnected { get; set; } = false;

        /// <summary>
        /// Indicates the port for oracle db.
        /// </summary>
        public int Port { get; set; } = 1521;

        /// <summary>
        /// The last recorded round-trip time in milliseconds.
        /// </summary>
        public long? LastResponseTimeMs { get; set; }

        /// <summary>
        /// When the last connectivity check was performed.
        /// </summary>
        public DateTime? LastCheckedOn { get; set; }

        /// <summary>
        /// Collection of logs recording connection losses/restorations.
        /// </summary>
        public ICollection<PingLogs> PingLogs { get; set; } = new List<PingLogs>();
    }
}
