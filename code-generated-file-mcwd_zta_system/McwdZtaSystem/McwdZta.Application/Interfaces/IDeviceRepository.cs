using McwdZta.Core.Entities;

namespace McwdZta.Application.Interfaces; // Ensure this matches the folder!

public interface IDeviceRepository
{
    Task<IEnumerable<EdgeDevice>> GetAllDevicesAsync();
    Task<EdgeDevice?> GetByIdAsync(Guid id);
    // This was missing! Adding it now:
    Task<IEnumerable<TelemetryPayload>> GetRecentHistoryAsync(Guid deviceId, int count);
    Task UpdateStatusAsync(Guid id, DeviceStatus status);
}