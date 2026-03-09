using System;

namespace ParcelTracking.Domain.ValueObjects;

public sealed class Dimensions
{
    public double Length { get; }
    public double Width { get; }
    public double Height { get; }
    public double Weight { get; }

    public Dimensions(double length, double width, double height, double weight)
    {
        if (length <= 0 || width <= 0 || height <= 0 || weight <= 0)
            throw new ArgumentException("Invalid parcel dimensions");

        Length = length;
        Width = width;
        Height = height;
        Weight = weight;
    }
}