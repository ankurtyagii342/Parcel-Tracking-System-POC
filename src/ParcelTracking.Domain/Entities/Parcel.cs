using System.Collections.Generic;
using BuildingBlocks.Domain;
using ParcelTracking.Domain.Enums;
using ParcelTracking.Domain.ValueObjects;

namespace ParcelTracking.Domain.Entities
{
    public class Parcel : AggregateRoot
    {
        public TrackingNumber TrackingNumber { get; private set; }
        public Address From { get; private set; }
        public Address To { get; private set; }
        public Dimensions Dimensions { get; private set; }
        public ParcelSize Size { get; private set; }
        public ParcelStatus CurrentStatus { get; private set; } = ParcelStatus.COLLECTED;

        private readonly List<ParcelEvent> _events = new();
        public IReadOnlyCollection<ParcelEvent> Events => _events.AsReadOnly();

        public Parcel(
            TrackingNumber trackingNumber,
            Address from,
            Address to,
            double length,
            double width,
            double height,
            double weight)
        {
            TrackingNumber = trackingNumber;
            From = from;
            To = to;
            Dimensions = new Dimensions(length, width, height, weight);

            Size = (length > 50 || width > 50 || height > 50)
                ? ParcelSize.LARGE
                : ParcelSize.NORMAL;
        }

        public void AddEvent(ParcelEvent parcelEvent)
        {
            _events.Add(parcelEvent);
            CurrentStatus = parcelEvent.Status;
        }
    }
}