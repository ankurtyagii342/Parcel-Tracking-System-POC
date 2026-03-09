using System;

namespace ParcelTracking.Domain.ValueObjects;

public class TrackingNumber
{
    public string Value { get; }

    public TrackingNumber(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Tracking number cannot be empty");

        Value = value;
    }

    public override string ToString() => Value;
}