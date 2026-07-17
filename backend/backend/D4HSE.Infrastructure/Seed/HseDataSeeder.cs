using D4HSE.Core.Entities;
using D4HSE.Core.Enums;
using D4HSE.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace D4HSE.Infrastructure.Seed;

public static class HseDataSeeder
{
    public static async Task SeedAsync(HseDbContext db)
    {
        if (await db.Sites.AnyAsync()) return;

        var now = DateTime.UtcNow;
        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        // ── Sites ────────────────────────────────────────────────────────────
        var refineryX = new Site { SiteId = Guid.Parse("11111111-0000-0000-0000-000000000001"), SiteName = "Refinery X – Jubail", Region = "Eastern Province", Country = "Saudi Arabia", CreatedAt = now };
        var offshoreA = new Site { SiteId = Guid.Parse("11111111-0000-0000-0000-000000000002"), SiteName = "Offshore Platform Alpha", Region = "North Sea", Country = "United Kingdom", CreatedAt = now };
        var chemPlant = new Site { SiteId = Guid.Parse("11111111-0000-0000-0000-000000000003"), SiteName = "Chemical Plant Beta", Region = "Rotterdam", Country = "Netherlands", CreatedAt = now };

        db.Sites.AddRange(refineryX, offshoreA, chemPlant);

        // ── Assets ───────────────────────────────────────────────────────────
        var cduUnit  = new Asset { AssetId = Guid.NewGuid(), SiteId = refineryX.SiteId, AssetName = "Crude Distillation Unit 1", AssetType = "Process Unit", CreatedAt = now };
        var hpFlare  = new Asset { AssetId = Guid.NewGuid(), SiteId = refineryX.SiteId, AssetName = "HP Flare Stack", AssetType = "Safety System", CreatedAt = now };
        var wellhead = new Asset { AssetId = Guid.NewGuid(), SiteId = offshoreA.SiteId, AssetName = "Wellhead Platform W-12", AssetType = "Production", CreatedAt = now };
        var fireHdr  = new Asset { AssetId = Guid.NewGuid(), SiteId = offshoreA.SiteId, AssetName = "Fire & Gas Header FG-04", AssetType = "Safety System", CreatedAt = now };
        var reactor1 = new Asset { AssetId = Guid.NewGuid(), SiteId = chemPlant.SiteId, AssetName = "Reactor R-101", AssetType = "Process Unit", CreatedAt = now };
        var scrubber = new Asset { AssetId = Guid.NewGuid(), SiteId = chemPlant.SiteId, AssetName = "Scrubber SC-22", AssetType = "Environmental", CreatedAt = now };

        db.Assets.AddRange(cduUnit, hpFlare, wellhead, fireHdr, reactor1, scrubber);

        // ── Critical Barriers ────────────────────────────────────────────────
        var b1 = new CriticalBarrier { BarrierId = Guid.NewGuid(), SiteId = refineryX.SiteId, AssetId = cduUnit.AssetId, BarrierName = "High-Pressure Relief System", BarrierType = "Pressure Protection", CriticalityRank = 1, CreatedAt = now };
        var b2 = new CriticalBarrier { BarrierId = Guid.NewGuid(), SiteId = refineryX.SiteId, AssetId = hpFlare.AssetId, BarrierName = "Flare Ignition System", BarrierType = "Ignition Control", CriticalityRank = 2, CreatedAt = now };
        var b3 = new CriticalBarrier { BarrierId = Guid.NewGuid(), SiteId = refineryX.SiteId, AssetId = null, BarrierName = "Emergency Shutdown System (ESD)", BarrierType = "Shutdown", CriticalityRank = 3, CreatedAt = now };
        var b4 = new CriticalBarrier { BarrierId = Guid.NewGuid(), SiteId = offshoreA.SiteId, AssetId = wellhead.AssetId, BarrierName = "Subsea Isolation Valve", BarrierType = "Isolation", CriticalityRank = 1, CreatedAt = now };
        var b5 = new CriticalBarrier { BarrierId = Guid.NewGuid(), SiteId = offshoreA.SiteId, AssetId = fireHdr.AssetId, BarrierName = "Fire & Gas Detection System", BarrierType = "Detection", CriticalityRank = 2, CreatedAt = now };
        var b6 = new CriticalBarrier { BarrierId = Guid.NewGuid(), SiteId = offshoreA.SiteId, AssetId = null, BarrierName = "Platform Deluge System", BarrierType = "Suppression", CriticalityRank = 3, CreatedAt = now };
        var b7 = new CriticalBarrier { BarrierId = Guid.NewGuid(), SiteId = chemPlant.SiteId, AssetId = reactor1.AssetId, BarrierName = "Reactor Cooling System", BarrierType = "Thermal Protection", CriticalityRank = 1, CreatedAt = now };
        var b8 = new CriticalBarrier { BarrierId = Guid.NewGuid(), SiteId = chemPlant.SiteId, AssetId = scrubber.AssetId, BarrierName = "Toxic Gas Scrubber", BarrierType = "Environmental", CriticalityRank = 2, CreatedAt = now };
        var b9 = new CriticalBarrier { BarrierId = Guid.NewGuid(), SiteId = chemPlant.SiteId, AssetId = null, BarrierName = "Chemical Containment Bunds", BarrierType = "Containment", CriticalityRank = 3, CreatedAt = now };

        db.CriticalBarriers.AddRange(b1, b2, b3, b4, b5, b6, b7, b8, b9);

        // ── Barrier Health Observations (last 30 days trend) ─────────────────
        var observations = new List<BarrierHealthObservation>();
        void AddObs(CriticalBarrier b, int daysAgo, RagStatus status, decimal score, string notes = "")
            => observations.Add(new BarrierHealthObservation
            {
                ObservationId = Guid.NewGuid(), BarrierId = b.BarrierId,
                ObservedAt = today.AddDays(-daysAgo), RagStatus = status,
                ConditionScore = score, Notes = notes,
                SourceCategory = "barrier-inspections",
                DataQualityStatus = DataQualityStatus.Valid, IngestedAt = now
            });

        // b1 – Green → Green (healthy)
        AddObs(b1, 28, RagStatus.Green, 92, "Annual inspection passed");
        AddObs(b1, 14, RagStatus.Green, 90);
        AddObs(b1, 0,  RagStatus.Green, 91);

        // b2 – Green → Amber (degraded)
        AddObs(b2, 30, RagStatus.Green, 88);
        AddObs(b2, 15, RagStatus.Amber, 71, "Pilot igniter intermittent fault");
        AddObs(b2, 2,  RagStatus.Amber, 68, "Fault persists – maintenance scheduled");

        // b3 – Red (critical)
        AddObs(b3, 20, RagStatus.Amber, 65);
        AddObs(b3, 7,  RagStatus.Red,   42, "ESD test failed – partial stroke issue");
        AddObs(b3, 0,  RagStatus.Red,   38, "Overdue for recertification");

        // b4 – Green
        AddObs(b4, 25, RagStatus.Green, 95);
        AddObs(b4, 10, RagStatus.Green, 94);
        AddObs(b4, 1,  RagStatus.Green, 96);

        // b5 – Amber → Red (rapid degradation)
        AddObs(b5, 21, RagStatus.Green, 85);
        AddObs(b5, 10, RagStatus.Amber, 70, "2 detectors offline");
        AddObs(b5, 1,  RagStatus.Red,   52, "4 detectors offline – bypass in place");

        // b6 – Green
        AddObs(b6, 14, RagStatus.Green, 93);
        AddObs(b6, 0,  RagStatus.Green, 94);

        // b7 – Green → Amber
        AddObs(b7, 28, RagStatus.Green, 87);
        AddObs(b7, 10, RagStatus.Amber, 72, "Cooling water flow reduced 15%");
        AddObs(b7, 2,  RagStatus.Amber, 69);

        // b8 – Green
        AddObs(b8, 20, RagStatus.Green, 90);
        AddObs(b8, 5,  RagStatus.Green, 91);

        // b9 – Amber (persistent)
        AddObs(b9, 25, RagStatus.Amber, 74, "Bund liner cracking in NE section");
        AddObs(b9, 12, RagStatus.Amber, 71);
        AddObs(b9, 1,  RagStatus.Amber, 69, "Repair quoted – awaiting approval");

        db.BarrierHealthObservations.AddRange(observations);

        // ── Incidents ────────────────────────────────────────────────────────
        var incidents = new List<Incident>
        {
            new() { IncidentId = Guid.NewGuid(), SiteId = refineryX.SiteId, AssetId = cduUnit.AssetId, IncidentDate = today.AddDays(-45), Severity = Severity.Medium, IncidentType = "Process Leak", Description = "Minor hydrocarbon leak from valve gland – contained immediately", IngestedAt = now },
            new() { IncidentId = Guid.NewGuid(), SiteId = refineryX.SiteId, AssetId = null, IncidentDate = today.AddDays(-12), Severity = Severity.High, IncidentType = "Fire", Description = "Small flare header fire – extinguished within 10 minutes", IngestedAt = now },
            new() { IncidentId = Guid.NewGuid(), SiteId = refineryX.SiteId, AssetId = null, IncidentDate = today.AddDays(-3), Severity = Severity.Low, IncidentType = "Slip/Trip", Description = "Operator slipped on wet grating – minor bruising", IngestedAt = now },
            new() { IncidentId = Guid.NewGuid(), SiteId = offshoreA.SiteId, AssetId = fireHdr.AssetId, IncidentDate = today.AddDays(-60), Severity = Severity.Critical, IncidentType = "Gas Release", Description = "Uncontrolled gas release from wellhead – emergency shutdown activated", IngestedAt = now },
            new() { IncidentId = Guid.NewGuid(), SiteId = offshoreA.SiteId, AssetId = null, IncidentDate = today.AddDays(-22), Severity = Severity.Medium, IncidentType = "Equipment Failure", Description = "Crane hydraulic failure – no injuries, load dropped safely", IngestedAt = now },
            new() { IncidentId = Guid.NewGuid(), SiteId = offshoreA.SiteId, AssetId = null, IncidentDate = today.AddDays(-5), Severity = Severity.High, IncidentType = "Fire", Description = "Electrical cabinet fire in accommodation module", IngestedAt = now },
            new() { IncidentId = Guid.NewGuid(), SiteId = chemPlant.SiteId, AssetId = reactor1.AssetId, IncidentDate = today.AddDays(-30), Severity = Severity.High, IncidentType = "Chemical Exposure", Description = "Operator exposed to chlorine gas – treated on site, no hospitalisation", IngestedAt = now },
            new() { IncidentId = Guid.NewGuid(), SiteId = chemPlant.SiteId, AssetId = scrubber.AssetId, IncidentDate = today.AddDays(-8), Severity = Severity.Medium, IncidentType = "Environmental", Description = "Scrubber bypass for maintenance – minor VOC exceedance reported to regulator", IngestedAt = now },
        };
        db.Incidents.AddRange(incidents);

        // ── Near Misses ───────────────────────────────────────────────────────
        var nearMisses = new List<NearMiss>
        {
            new() { NearMissId = Guid.NewGuid(), SiteId = refineryX.SiteId, AssetId = cduUnit.AssetId, EventDate = today.AddDays(-20), PotentialSeverity = Severity.High, Description = "Pressure relief valve found stuck open – potential runaway avoided", IngestedAt = now },
            new() { NearMissId = Guid.NewGuid(), SiteId = refineryX.SiteId, EventDate = today.AddDays(-6), PotentialSeverity = Severity.Medium, Description = "Dropped object from scaffold – landed in exclusion zone (unoccupied)", IngestedAt = now },
            new() { NearMissId = Guid.NewGuid(), SiteId = offshoreA.SiteId, AssetId = wellhead.AssetId, EventDate = today.AddDays(-18), PotentialSeverity = Severity.Critical, Description = "Annulus pressure spike detected – HIPPS responded, production interrupted", IngestedAt = now },
            new() { NearMissId = Guid.NewGuid(), SiteId = offshoreA.SiteId, EventDate = today.AddDays(-9), PotentialSeverity = Severity.Medium, Description = "Life ring missing from emergency station – replaced within 1 hour", IngestedAt = now },
            new() { NearMissId = Guid.NewGuid(), SiteId = offshoreA.SiteId, EventDate = today.AddDays(-2), PotentialSeverity = Severity.High, Description = "ESD test revealed unexpected valve failure mode – under investigation", IngestedAt = now },
            new() { NearMissId = Guid.NewGuid(), SiteId = chemPlant.SiteId, AssetId = reactor1.AssetId, EventDate = today.AddDays(-15), PotentialSeverity = Severity.High, Description = "Temperature sensor malfunction in R-101 – manual intervention prevented overheating", IngestedAt = now },
            new() { NearMissId = Guid.NewGuid(), SiteId = chemPlant.SiteId, EventDate = today.AddDays(-4), PotentialSeverity = Severity.Medium, Description = "Permit to Work issued with incorrect isolation scope – caught in pre-job briefing", IngestedAt = now },
        };
        db.NearMisses.AddRange(nearMisses);

        // ── Maintenance Records ───────────────────────────────────────────────
        var maintenance = new List<MaintenanceRecord>
        {
            new() { MaintenanceId = Guid.NewGuid(), AssetId = cduUnit.AssetId, SiteId = refineryX.SiteId, MaintenanceDate = today.AddDays(-30), ActivityType = "Planned Inspection", Outcome = "Completed", Notes = "No defects found", IngestedAt = now },
            new() { MaintenanceId = Guid.NewGuid(), AssetId = hpFlare.AssetId, SiteId = refineryX.SiteId, MaintenanceDate = today.AddDays(-10), ActivityType = "Corrective Maintenance", Outcome = "In Progress", Notes = "Pilot igniter replacement ordered", IngestedAt = now },
            new() { MaintenanceId = Guid.NewGuid(), AssetId = wellhead.AssetId, SiteId = offshoreA.SiteId, MaintenanceDate = today.AddDays(-45), ActivityType = "Planned Inspection", Outcome = "Completed", Notes = "Subsea valve tested and certified", IngestedAt = now },
            new() { MaintenanceId = Guid.NewGuid(), AssetId = fireHdr.AssetId, SiteId = offshoreA.SiteId, MaintenanceDate = today.AddDays(-5), ActivityType = "Corrective Maintenance", Outcome = "Partial", Notes = "4 detectors replaced, 2 awaiting parts", IngestedAt = now },
            new() { MaintenanceId = Guid.NewGuid(), AssetId = reactor1.AssetId, SiteId = chemPlant.SiteId, MaintenanceDate = today.AddDays(-20), ActivityType = "Planned Inspection", Outcome = "Completed", Notes = "Cooling coils inspected – minor fouling noted", IngestedAt = now },
            new() { MaintenanceId = Guid.NewGuid(), AssetId = scrubber.AssetId, SiteId = chemPlant.SiteId, MaintenanceDate = today.AddDays(-3), ActivityType = "Planned Inspection", Outcome = "Completed", Notes = "Packing replaced, efficiency restored", IngestedAt = now },
        };
        db.MaintenanceRecords.AddRange(maintenance);

        // ── Risk Items ────────────────────────────────────────────────────────
        var risks = new List<RiskItem>
        {
            new() { RiskId = Guid.NewGuid(), SiteId = refineryX.SiteId, BarrierId = b3.BarrierId, RiskDescription = "ESD partial stroke failure increases blowout risk on CDU", Severity = Severity.Critical, Status = RiskItemStatus.Open, IdentifiedAt = today.AddDays(-7) },
            new() { RiskId = Guid.NewGuid(), SiteId = refineryX.SiteId, AssetId = hpFlare.AssetId, RiskDescription = "Flare ignition unreliable – potential unburned hydrocarbon release", Severity = Severity.High, Status = RiskItemStatus.Open, IdentifiedAt = today.AddDays(-15) },
            new() { RiskId = Guid.NewGuid(), SiteId = offshoreA.SiteId, BarrierId = b5.BarrierId, RiskDescription = "Fire & gas detection degraded – reduced hazard coverage on platform", Severity = Severity.Critical, Status = RiskItemStatus.Open, IdentifiedAt = today.AddDays(-1) },
            new() { RiskId = Guid.NewGuid(), SiteId = offshoreA.SiteId, RiskDescription = "HIPPS response time exceeding design specification", Severity = Severity.High, Status = RiskItemStatus.Monitoring, IdentifiedAt = today.AddDays(-18) },
            new() { RiskId = Guid.NewGuid(), SiteId = chemPlant.SiteId, BarrierId = b7.BarrierId, RiskDescription = "Cooling water flow reduction risks thermal runaway in R-101", Severity = Severity.High, Status = RiskItemStatus.Open, IdentifiedAt = today.AddDays(-10) },
            new() { RiskId = Guid.NewGuid(), SiteId = chemPlant.SiteId, BarrierId = b9.BarrierId, RiskDescription = "Bund liner failure risks soil contamination from chemical spill", Severity = Severity.Medium, Status = RiskItemStatus.Open, IdentifiedAt = today.AddDays(-25) },
            new() { RiskId = Guid.NewGuid(), SiteId = refineryX.SiteId, RiskDescription = "Dropped object incidents increasing – scaffold inspection overdue", Severity = Severity.Medium, Status = RiskItemStatus.Open, IdentifiedAt = today.AddDays(-6) },
        };
        db.RiskItems.AddRange(risks);

        // ── Compliance Records ────────────────────────────────────────────────
        var compliance = new List<ComplianceRecord>
        {
            new() { ComplianceId = Guid.NewGuid(), SiteId = refineryX.SiteId, PeriodStart = today.AddDays(-90), PeriodEnd = today, Status = ComplianceStatus.NonCompliant, Notes = "ESD recertification overdue; 2 open critical risks", AssessedAt = now },
            new() { ComplianceId = Guid.NewGuid(), SiteId = offshoreA.SiteId, PeriodStart = today.AddDays(-90), PeriodEnd = today, Status = ComplianceStatus.NonCompliant, Notes = "Fire & gas detection degraded; HIPPS timing non-compliant", AssessedAt = now },
            new() { ComplianceId = Guid.NewGuid(), SiteId = chemPlant.SiteId, PeriodStart = today.AddDays(-90), PeriodEnd = today, Status = ComplianceStatus.Compliant, Notes = "All major inspections current; bund repair in progress under accepted risk", AssessedAt = now },
        };
        db.ComplianceRecords.AddRange(compliance);

        await db.SaveChangesAsync();
    }
}
