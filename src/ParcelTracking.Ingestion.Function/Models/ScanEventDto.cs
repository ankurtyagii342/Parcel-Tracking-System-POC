using ParcelTracking.Domain.Enums;
using System;

namespace ParcelTracking.Ingestion.Function.Models
{
    public class ScanEventDto
    {
        public string TrackingId { get; set; } = string.Empty;
        public ParcelStatus Status { get; set; }
        public DateTime OccurredOn { get; set; } = DateTime.UtcNow;
        public string LocationId { get; set; } = string.Empty;
        public string ActorId { get; set; } = string.Empty;
        public string Metadata { get; set; } = string.Empty;
    }
}