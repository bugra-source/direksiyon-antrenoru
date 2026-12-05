using Ehliyet.Core.Common;
using Ehliyet.Core.Data;

namespace Ehliyet.Core.Vehicles
{
    /// <summary>Tanımın kendi içinde tutarlı olduğunu denetler; hatalıysa DataException.</summary>
    public static class VehicleDefinitionValidator
    {
        public static void Validate(VehicleDefinition d, string label)
        {
            var b = d.Body;
            Positive(b.Wheelbase, label, "body.wheelbase");
            NonNegative(b.FrontOverhang, label, "body.frontOverhang");
            NonNegative(b.RearOverhang, label, "body.rearOverhang");
            Positive(b.Width, label, "body.width");
            Positive(b.Height, label, "body.height");
            Positive(b.TrackWidth, label, "body.trackWidth");
            Check(b.TrackWidth <= b.Width, label, "body.trackWidth must be <= body.width");
            Positive(b.WheelRadius, label, "body.wheelRadius");
            Positive(b.TyreWidth, label, "body.tyreWidth");
            Positive(b.Mass, label, "body.mass");

            Check(d.Steering.MaxWheelAngle > 0f && d.Steering.MaxWheelAngle < Units.Pi / 2f, label,
                "steering.maxWheelAngle must be in (0, 90) deg");
            Positive(d.Steering.WheelAngleRate, label, "steering.wheelAngleRate");

            var e = d.Engine;
            Positive(e.StallSpeed, label, "engine.stallSpeed");
            Check(e.StallSpeed < e.IdleSpeed && e.IdleSpeed < e.MaxSpeed, label,
                "engine: stallSpeed < idleSpeed < maxSpeed required");
            Check(e.TorqueCurve.Length >= 2, label, "engine.torqueCurve needs at least 2 points");
            for (int i = 1; i < e.TorqueCurve.Length; i++)
                Check(e.TorqueCurve[i].speed > e.TorqueCurve[i - 1].speed, label,
                    "engine.torqueCurve speeds must be strictly increasing");
            Positive(e.Inertia, label, "engine.inertia");
            NonNegative(e.FrictionTorque, label, "engine.frictionTorque");
            NonNegative(e.FrictionPerSpeed, label, "engine.frictionPerSpeed");
            Positive(e.IdleGovernorGain, label, "engine.idleGovernorGain");
            Positive(e.IdleGovernorMaxTorque, label, "engine.idleGovernorMaxTorque");

            if (d.Transmission == TransmissionType.Manual)
            {
                var c = d.Clutch;
                Check(c.FullEngagementPedal >= 0f && c.FullEngagementPedal < c.EngagementStartPedal &&
                      c.EngagementStartPedal <= 1f, label,
                    "clutch: 0 <= fullEngagementPedal < engagementStartPedal <= 1 required");
                Positive(c.MaxTorque, label, "clutch.maxTorque");

                var g = d.ManualGearbox;
                Ratios(g.ForwardRatios, label, "gearbox.forwardRatios");
                Positive(g.ReverseRatio, label, "gearbox.reverseRatio");
                Positive(g.FinalDrive, label, "gearbox.finalDrive");
                Check(g.ShiftMinClutchPedal > 0f && g.ShiftMinClutchPedal <= 1f, label,
                    "gearbox.shiftMinClutchPedal must be in (0, 1]");
                NonNegative(g.DirectionChangeMaxSpeed, label, "gearbox.directionChangeMaxSpeed");
            }
            else
            {
                var g = d.AutomaticGearbox;
                Ratios(g.ForwardRatios, label, "gearbox.forwardRatios");
                Positive(g.ReverseRatio, label, "gearbox.reverseRatio");
                Positive(g.FinalDrive, label, "gearbox.finalDrive");
                int n = g.ForwardRatios.Length - 1;
                Check(g.UpshiftSpeeds.Length == n && g.DownshiftSpeeds.Length == n, label,
                    "gearbox: upshiftSpeeds and downshiftSpeeds need (forward gear count - 1) entries");
                for (int i = 0; i < n; i++)
                {
                    Check(g.DownshiftSpeeds[i] < g.UpshiftSpeeds[i], label,
                        "gearbox: each downshiftSpeed must be below its upshiftSpeed");
                    if (i > 0)
                        Check(g.UpshiftSpeeds[i] > g.UpshiftSpeeds[i - 1], label,
                            "gearbox.upshiftSpeeds must be increasing");
                }
                NonNegative(g.DirectionChangeMaxSpeed, label, "gearbox.directionChangeMaxSpeed");
                Positive(d.TorqueConverter.CapacityFactor, label, "torqueConverter.capacityFactor");
            }

            if (d.Tyres != null)
            {
                var t = d.Tyres;
                Positive(t.SlidingFriction, label, "tyres.slidingFriction");
                Check(t.SlidingFriction <= t.PeakFriction, label, "tyres: slidingFriction <= peakFriction required");
                Check(t.DrivenAxleLoadShare > 0f && t.DrivenAxleLoadShare <= 1f, label,
                    "tyres.drivenAxleLoadShare must be in (0, 1]");
                Positive(t.DrivenWheelInertia, label, "tyres.drivenWheelInertia");
            }

            NonNegative(d.Brakes.MaxForce, label, "brakes.maxForce");
            NonNegative(d.Brakes.HandbrakeForce, label, "brakes.handbrakeForce");
            NonNegative(d.Resistance.RollingCoefficient, label, "resistance.rollingCoefficient");
            NonNegative(d.Resistance.AeroDrag, label, "resistance.aeroDrag");
            Positive(d.Simulation.MaxSubstep, label, "simulation.maxSubstep");
        }

        private static void Ratios(float[] ratios, string label, string name)
        {
            Check(ratios.Length >= 1, label, name + " must not be empty");
            for (int i = 0; i < ratios.Length; i++)
            {
                Positive(ratios[i], label, name);
                if (i > 0)
                    Check(ratios[i] < ratios[i - 1], label, name + " must be decreasing");
            }
        }

        private static void Positive(float v, string label, string name) =>
            Check(v > 0f, label, name + " must be > 0");

        private static void NonNegative(float v, string label, string name) =>
            Check(v >= 0f, label, name + " must be >= 0");

        private static void Check(bool ok, string label, string message)
        {
            if (!ok) throw new DataException($"{label}: {message}.");
        }
    }
}
