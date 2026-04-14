using System;

namespace McwdZta.Core.Entities; // This address must match exactly!

public class TelemetryPayload
{
    public Guid Id { get; set; }
    public Guid DeviceId { get; set; }
    public double Salinity { get; set; }
    public double Pressure { get; set; }
    public required string DigitalSignature { get; set; } // 'required' for .NET 10
    public DateTime Timestamp { get; set; }
}