using ParcelTracking.Domain.Entities;
using ParcelTracking.Domain.Interfaces;
using ParcelTracking.Domain.ValueObjects;
using System.Collections.Concurrent;
using System.Threading.Tasks;

namespace ParcelTracking.Infrastructure.Repositories
{
    public class InMemoryParcelRepository : IParcelRepository
    {
        // Thread-safe in-memory store
        private readonly ConcurrentDictionary<string, Parcel> _store = new();

        public Task AddAsync(Parcel parcel)
        {
            if (!_store.TryAdd(parcel.TrackingNumber.Value, parcel))
            {
                throw new InvalidOperationException($"Parcel with TrackingNumber {parcel.TrackingNumber.Value} already exists.");
            }

            return Task.CompletedTask;
        }

        public Task<Parcel?> GetAsync(TrackingNumber trackingNumber)
        {
            _store.TryGetValue(trackingNumber.Value, out var parcel);
            return Task.FromResult(parcel);
        }

        public Task UpdateAsync(Parcel parcel)
        {
            // Overwrite the existing parcel
            _store[parcel.TrackingNumber.Value] = parcel;
            return Task.CompletedTask;
        }
    }
}