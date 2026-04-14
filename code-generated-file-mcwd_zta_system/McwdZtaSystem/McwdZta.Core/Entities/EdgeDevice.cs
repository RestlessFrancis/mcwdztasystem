namespace McwdZta.Core.Entities;

public enum DeviceStatus { Active, Compromised, Maintenance, Quarantined }

public class EdgeDevice {
    public Guid Id { get; set; }
    public required string HardwareUid { get; set; } // SRAM-PUF unique ID
    public DeviceStatus Status { get; set; }
}