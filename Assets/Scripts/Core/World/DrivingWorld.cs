using System;
using System.Collections.Generic;
using Ehliyet.Core.Geometry;
using Ehliyet.Core.Vehicles;

namespace Ehliyet.Core.World
{
    /// <summary>
    /// Araç + durağan engeller. Her adımda aracı ilerletir ve temasları günceller.
    /// Yalnız tespit: temas fiziksel tepki üretmez (araç durdurulmaz).
    /// Duba gövdeyle, alçak kaldırım yalnız tekerle temas eder (tampon üstünden geçer).
    /// </summary>
    public sealed class DrivingWorld
    {
        private readonly List<Obstacle> _current = new List<Obstacle>();
        private readonly List<Obstacle> _previous = new List<Obstacle>();
        private readonly List<Obstacle> _began = new List<Obstacle>();
        private readonly List<Obstacle> _ended = new List<Obstacle>();
        private readonly OrientedRect[] _wheels = new OrientedRect[4];

        public IVehicle Vehicle { get; }
        public IReadOnlyList<Obstacle> Obstacles { get; }

        /// <summary>Şu an temasta olan engeller.</summary>
        public IReadOnlyList<Obstacle> CurrentContacts => _current;
        /// <summary>Son Step'te temas başlayanlar.</summary>
        public IReadOnlyList<Obstacle> ContactsBegan => _began;
        /// <summary>Son Step'te teması biten engeller.</summary>
        public IReadOnlyList<Obstacle> ContactsEnded => _ended;

        public DrivingWorld(IVehicle vehicle, IReadOnlyList<Obstacle> obstacles)
        {
            Vehicle = vehicle ?? throw new ArgumentNullException(nameof(vehicle));
            Obstacles = obstacles ?? throw new ArgumentNullException(nameof(obstacles));
            DetectInto(_current);
        }

        public void Step(float dt, in DriverInputs inputs)
        {
            Vehicle.Step(dt, inputs);

            _previous.Clear();
            _previous.AddRange(_current);
            DetectInto(_current);

            _began.Clear();
            foreach (var o in _current)
                if (!_previous.Contains(o)) _began.Add(o);

            _ended.Clear();
            foreach (var o in _previous)
                if (!_current.Contains(o)) _ended.Add(o);
        }

        /// <summary>Aracı yerleştirir; temaslar yeniden hesaplanır, başlayan/biten listeleri temizlenir.</summary>
        public void Teleport(VehiclePose pose)
        {
            Vehicle.Teleport(pose);
            _began.Clear();
            _ended.Clear();
            DetectInto(_current);
        }

        private void DetectInto(List<Obstacle> target)
        {
            target.Clear();
            var footprint = Vehicle.GetFootprint();
            Vehicle.GetWheelFootprints(_wheels);
            for (int i = 0; i < Obstacles.Count; i++)
            {
                var obstacle = Obstacles[i];
                var hit = obstacle.Kind == ObstacleKind.Curb
                    ? AnyWheelOn(obstacle)
                    : obstacle.Overlaps(footprint);
                if (hit) target.Add(obstacle);
            }
        }

        private bool AnyWheelOn(Obstacle obstacle)
        {
            for (int i = 0; i < _wheels.Length; i++)
                if (obstacle.Overlaps(_wheels[i]))
                    return true;
            return false;
        }
    }
}
