using System;
using ParcelTracking.Domain.Enums;

public class ParcelEvent
{
    public ParcelStatus Status { get; }
    public DateTime OccurredOn { get; }
    public string LocationId { get; }
    public string ActorId { get; }
    public string Metadata { get; }

    public ParcelEvent(ParcelStatus status, DateTime occurredOn, string locationId, string actorId, string metadata)
    {
        Status = status;
        OccurredOn = occurredOn;
        LocationId = locationId;
        ActorId = actorId;
        Metadata = metadata;
    }
}