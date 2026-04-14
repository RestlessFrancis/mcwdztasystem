using McwdZta.Application.Interfaces;
using McwdZta.Core.Entities;
using McwdZta.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace McwdZta.Infrastructure.Repositories;

public class SqlDeviceRepository : IDeviceRepository
{
    private readonly AppDbContext _context;

    public SqlDeviceRepository(AppDbContext context) => _context = context;

    public async Task<EdgeDevice?> GetByIdAsync(Guid id)
    {
        return await _context.EdgeDevices
            .AsNoTracking() 
            .FirstOrDefaultAsync(d => d.Id == id);
    }

    public async Task<IEnumerable<TelemetryPayload>> GetRecentHistoryAsync(Guid deviceId, int count)
    {
        return await _context.TelemetryLogs
            .Where(t => t.DeviceId == deviceId)
            .OrderByDescending(t => t.Timestamp)
            .Take(count)
            .ToListAsync();
    }

    // UPDATED: This now handles both creating new devices and updating old ones
    public async Task UpdateStatusAsync(Guid id, DeviceStatus status)
    {
        var device = await _context.EdgeDevices.FindAsync(id);
        
        if (device != null)
        {
            device.Status = status;
        }
        else
        {
            // If the device doesn't exist, we create a record for it
            // This ensures it shows up on your Dashboard immediately
            var newDevice = new EdgeDevice 
            { 
                Id = id, 
                Status = status,
                HardwareUid = id.ToString().Substring(0, 8) // Temporary label
            };
            await _context.EdgeDevices.AddAsync(newDevice);
        }

        await _context.SaveChangesAsync();
    }

    public async Task<IEnumerable<EdgeDevice>> GetAllDevicesAsync()
    {
        // We use AsNoTracking here because the Dashboard is read-only
        return await _context.EdgeDevices
            .AsNoTracking()
            .ToListAsync();
    }
}