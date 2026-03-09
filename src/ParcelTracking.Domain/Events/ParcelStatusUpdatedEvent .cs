using System;
using BuildingBlocks.Domain;

namespace ParcelTracking.Domain.Events;

public class ParcelStatusUpdatedEvent : IDomainEvent
{
    public Guid ParcelId { get; }
    public string Status { get; }
    public string Location { get; }
    public DateTime OccurredOn { get; }

    public ParcelStatusUpdatedEvent(Guid parcelId, string status, string location)
    {
        ParcelId = parcelId;
        Status = status;
        Location = location;
        OccurredOn = DateTime.UtcNow; // set at creation
    }
}