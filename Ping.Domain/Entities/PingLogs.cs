using Ping.Domain.Common;

namespace Ping.Domain.Entities
{
    /// <summary>
    /// Represents a downtime or restoration period for a specific device.
    /// </summary>
    public class PingLogs : BaseEntity
    {
        /// <summary>
        /// The foreign key linking to the monitored device.
        /// </summary>
        public int PingDataId { get; set; }

        /// <summary>
        /// Navigation property for the parent PingData.
        /// </summary>
        public PingData PingData { get; set; } = null!;

        /// <summary>
        /// The timestamp when connection was lost.
        /// </summary>
        public DateTime StartDate { get; set; }

        /// <summary>
        /// The timestamp when the connection was restored (null if still down).
        /// </summary>
        public DateTime? EndDate { get; set; }

        /// <summary>
        /// Whether this outage has been restored.
        /// </summary>
        public bool IsRestored => EndDate.HasValue;

        /// <summary>
        /// Optional: duration of downtime (if restored).
        /// </summary>
        public TimeSpan? Duration => EndDate.HasValue ? EndDate.Value - StartDate : null;
    }
}
