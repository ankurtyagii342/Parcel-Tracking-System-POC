using System;
using ParcelTracking.Domain.Entities;
using ParcelTracking.Domain.Enums;
using ParcelTracking.Domain.ValueObjects;
using Xunit;

namespace ParcelTracking.UnitTests
{
    public class ParcelTests
    {
        [Fact]
        public void Should_Create_Large_Parcel()
        {
            var parcel = new Parcel(
                new TrackingNumber("TRK123"),
                new Address("A Street", "CityA", "CountryA"),
                new Address("B Street", "CityB", "CountryB"),
                length: 60,
                width: 20,
                height: 10,
                weight: 5
            );

            Assert.Equal(ParcelSize.LARGE, parcel.Size);
        }

        [Fact]
        public void Should_Create_Normal_Parcel()
        {
            var parcel = new Parcel(
                new TrackingNumber("TRK124"),
                new Address("A Street", "CityA", "CountryA"),
                new Address("B Street", "CityB", "CountryB"),
                length: 20,
                width: 20,
                height: 20,
                weight: 2
            );

            Assert.Equal(ParcelSize.NORMAL, parcel.Size);
        }

        [Fact]
        public void Should_Add_ParcelEvent_And_Update_Status()
        {
            var parcel = new Parcel(
                new TrackingNumber("TRK125"),
                new Address("A Street", "CityA", "CountryA"),
                new Address("B Street", "CityB", "CountryB"),
                length: 30,
                width: 20,
                height: 10,
                weight: 3
            );

            var parcelEvent = new ParcelEvent(
                ParcelStatus.SOURCE_SORT,
                DateTime.UtcNow,
                locationId: "HUB1",
                actorId: "AGENT1",
                metadata: "Test scan event"
            );

            parcel.AddEvent(parcelEvent);

            Assert.Equal(ParcelStatus.SOURCE_SORT, parcel.CurrentStatus);
            Assert.Contains(parcelEvent, parcel.Events);
        }
    }
}