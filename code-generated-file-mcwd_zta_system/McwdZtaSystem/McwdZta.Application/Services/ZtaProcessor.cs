using McwdZta.Core.Entities;
using McwdZta.Application.Interfaces;
using Microsoft.Extensions.Logging;

namespace McwdZta.Application.Services;

public class ZtaProcessor
{
    private readonly IDeviceRepository _repo;
    private readonly ILogger<ZtaProcessor> _logger;

    // Standard constructor assignment to fix the "never assigned" warning
    public ZtaProcessor(IDeviceRepository repo, ILogger<ZtaProcessor> logger) 
    {
        _repo = repo;
        _logger = logger;
    }

    public async Task<bool> ProcessTelemetryAsync(TelemetryPayload payload) 
    {
        var device = await _repo.GetByIdAsync(payload.DeviceId);
        
        if (device == null || device.Status == DeviceStatus.Compromised || device.Status == DeviceStatus.Quarantined) 
        {
            return false;
        }

        var history = await _repo.GetRecentHistoryAsync(payload.DeviceId, 5);
        
        if (history.Any())
        {
            var avgPressure = history.Average(h => h.Pressure);
            if (Math.Abs(payload.Pressure - avgPressure) > 40) 
            {
                _logger.LogWarning("Ghost Telemetry detected from {Id}.", device.Id);
                await _repo.UpdateStatusAsync(device.Id, DeviceStatus.Quarantined);
                return false;
            }
        }

        return true;
    }
}