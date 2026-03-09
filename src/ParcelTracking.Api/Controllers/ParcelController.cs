using Microsoft.AspNetCore.Mvc;
using ParcelTracking.Domain.Entities;
using ParcelTracking.Domain.Enums;
using ParcelTracking.Domain.Interfaces;
using ParcelTracking.Domain.ValueObjects;
using BuildingBlocks;

namespace ParcelTracking.Api.Controllers;

[ApiController]
[Route("api/parcels")]
public class ParcelController : ControllerBase
{
    private readonly IParcelRepository _repository;
    private readonly IEventPublisher _eventPublisher;

    public ParcelController(
        IParcelRepository repository,
        IEventPublisher eventPublisher)
    {
        _repository = repository;
        _eventPublisher = eventPublisher;
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateParcelRequest request)
    {
        var parcel = new Parcel(
            new TrackingNumber(request.TrackingId),
            new Address(request.FromAddress, "City", "Country"),
            new Address(request.ToAddress, "City", "Country"),
            request.Length,
            request.Width,
            request.Height,
            request.Weight);

        await _repository.AddAsync(parcel);

        // 🔥 Publish event to queue
        await _eventPublisher.PublishAsync(new 
        {
            TrackingId = request.TrackingId,
            Status = ParcelStatus.COLLECTED,
            LocationId = "SOURCE",
            ActorId = "SYSTEM",
            Metadata = "",
            OccurredOn = DateTime.UtcNow
        });

        return Ok(parcel);
    }

    [HttpPost("{trackingId}/scan")]
    public async Task<IActionResult> Scan(string trackingId, ScanRequest request)
    {
        var parcel = await _repository.GetAsync(new TrackingNumber(trackingId));

         var parcelEvent = new ParcelEvent(
            request.Status,
            DateTime.UtcNow,
            request.LocationId,
            request.ActorId,
            request.Metadata);

            if (parcel == null)
            {
                return null;
            }
            parcel.AddEvent(parcelEvent);

            await _repository.UpdateAsync(parcel);

            await _eventPublisher.PublishAsync(new
            {
                trackingId,
                status = request.Status.ToString(),
                locationId = request.LocationId,
                actorId = request.ActorId,
                metadata = request.Metadata,
                occurredOn = DateTime.UtcNow
            });
        
        return Ok("Scan event published");
    }
}

public record CreateParcelRequest(
    string TrackingId,
    double Length,
    double Width,
    double Height,
    double Weight,
    string FromAddress,
    string ToAddress);

public record ScanRequest(
    ParcelStatus Status,
    string LocationId,
    string ActorId,
    string Metadata);