using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using ParcelTracking.Domain.Entities;
using ParcelTracking.Domain.ValueObjects;
using ParcelTracking.Domain.Interfaces;
using ParcelTracking.Domain.Enums;
using ParcelTracking.Ingestion.Function.Models;
using System.Threading.Tasks;

namespace ParcelTracking.Ingestion.Function.Functions
{
    public class ScanIngestionFunction
    {
        private readonly IParcelRepository _repository;
        private readonly ILogger _logger;

        public ScanIngestionFunction(IParcelRepository repository, ILoggerFactory loggerFactory)
        {
            _repository = repository;
            _logger = loggerFactory.CreateLogger<ScanIngestionFunction>();
        }

        [Function("ScanIngestion")]
        public async Task Run(
            [QueueTrigger("scan-events-queue", Connection = "AzureWebJobsStorage")] ScanEventDto scanEvent)
        {
            _logger.LogInformation($"Processing scan event for {scanEvent.TrackingId}");

            var parcel = await _repository.GetAsync(new TrackingNumber(scanEvent.TrackingId));
            if (parcel == null)
            {
                _logger.LogWarning($"Parcel {scanEvent.TrackingId} not found");
                return;
            }

            var parcelEvent = new ParcelEvent(
                scanEvent.Status,
                scanEvent.OccurredOn,
                scanEvent.LocationId,
                scanEvent.ActorId,
                scanEvent.Metadata
            );

            parcel.AddEvent(parcelEvent);
            await _repository.UpdateAsync(parcel);

            _logger.LogInformation($"Scan event processed for {scanEvent.TrackingId}");
        }
  }
}