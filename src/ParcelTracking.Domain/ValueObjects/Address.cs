using System;

namespace ParcelTracking.Domain.ValueObjects;

public class Address
{
    public string Line1 { get; }
    public string City { get; }
    public string Country { get; }

    public Address(string line1, string city, string country)
    {
        if (string.IsNullOrWhiteSpace(line1))
            throw new ArgumentException("Invalid address");

        Line1 = line1;
        City = city;
        Country = country;
    }
}