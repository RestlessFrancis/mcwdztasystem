using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MCWD_ZTA.Controllers
{
    [ApiController]
    [Route("api")]
    public class TelemetryController : ControllerBase
    {
        private static List<Gateway> _gateways = new List<Gateway>
        {
            new Gateway { Id = "GW-MANDAUE-01", Location = "Mandaue City", Segment = "SEG-NORTH", Pressure = 52.0, Salinity = 0.45, Status = "Verified" },
            new Gateway { Id = "GW-LAPULAPU-02", Location = "Lapu-Lapu City", Segment = "SEG-ISLAND", Pressure = 48.0, Salinity = 0.51, Status = "Verified" },
            new Gateway { Id = "GW-CEBU-03", Location = "Cebu City South", Segment = "SEG-SOUTH", Pressure = 55.0, Salinity = 0.38, Status = "Verified" }
        };

        private static List<AuditLog> _logs = new List<AuditLog> { 
            new AuditLog { Level = "Success", Message = "ZTA Enforcement Engine Active.", Timestamp = DateTime.Now } 
        };

        [HttpGet("gateways")]
        public IActionResult GetGateways() {
            var rng = new Random();
            foreach (var g in _gateways) {
                if (!g.IsUnderAttack) {
                    g.Pressure += (rng.NextDouble() - 0.5);
                    g.Salinity = 0.4 + (rng.NextDouble() * 0.1);
                    g.Status = "Verified";
                } else {
                    g.Pressure = 98.5; // "Ghost" injection signature
                    g.Salinity = 1.15; 
                    g.Status = "Quarantined"; // Enforce isolation

                    if (!_logs.Any(l => l.Message.Contains($"[FORENSIC-MARK] {g.Id}"))) {
                        _logs.Add(new AuditLog { 
                            Level = "Critical", 
                            Message = $"[FORENSIC-MARK] {g.Id} isolated. Reason: Non-variant pressure signature (98.5 PSI).", 
                            Timestamp = DateTime.Now 
                        });
                    }
                }
            }
            return Ok(_gateways);
        }

        [HttpGet("logs")]
        public IActionResult GetLogs() => Ok(_logs.OrderByDescending(l => l.Timestamp).Take(15).ToList());

        [HttpPost("logs/add")]
        public IActionResult AddManualLog([FromBody] AuditLog log) {
            if (log == null) return BadRequest();
            log.Timestamp = DateTime.Now;
            _logs.Insert(0, log);
            return Ok();
        }

        [HttpPost("simulate-attack")]
        public IActionResult Attack([FromBody] AttackRequest req) {
            var target = _gateways.FirstOrDefault(g => g.Id == req.GatewayId);
            if (target != null) {
                target.IsUnderAttack = true;
                _logs.Insert(0, new AuditLog { 
                    Level = "Critical", Message = $"ZTA Protocol: Automated Quarantine engaged for {target.Id}.", Timestamp = DateTime.Now 
                });
            }
            return Ok();
        }

        [HttpPost("reset")]
        public IActionResult Reset() {
            foreach (var g in _gateways) { g.IsUnderAttack = false; g.Status = "Verified"; }
            _logs.Clear();  
            _logs.Add(new AuditLog { Level = "Success", Message = "System Reset: Micro-segmentation restored.", Timestamp = DateTime.Now });
            return Ok();
        }
    }

    public class Gateway {
        public string Id { get; set; }
        public string Location { get; set; }
        public string Segment { get; set; }
        public double Pressure { get; set; }
        public double Salinity { get; set; }
        public string Status { get; set; }
        public bool IsUnderAttack { get; set; }
    }

    public class AuditLog {
        public string Level { get; set; }
        public string Message { get; set; }
        public DateTime Timestamp { get; set; }
    }

    public class AttackRequest { public string GatewayId { get; set; } }
}