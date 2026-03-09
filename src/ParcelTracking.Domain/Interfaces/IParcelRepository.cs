using System.Threading.Tasks;
using ParcelTracking.Domain.Entities;
using ParcelTracking.Domain.ValueObjects;

namespace ParcelTracking.Domain.Interfaces;

public interface IParcelRepository
{
    Task AddAsync(Parcel parcel);
    Task<Parcel?> GetAsync(TrackingNumber trackingNumber);
    Task UpdateAsync(Parcel parcel);
}