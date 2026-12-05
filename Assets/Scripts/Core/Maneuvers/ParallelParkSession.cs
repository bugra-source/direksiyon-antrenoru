using System;
using System.Collections.Generic;
using System.Numerics;
using Ehliyet.Core.Exam;
using Ehliyet.Core.Geometry;
using Ehliyet.Core.World;

namespace Ehliyet.Core.Maneuvers
{
    /// <summary>Park ihlallerinin kural kodları (rules.json ve dil dosyasıyla aynı).</summary>
    public static class ParkCodes
    {
        public const string ContactCone = "park.contact_cone";
        public const string ContactCurb = "park.contact_curb";
        public const string BumperOverCurb = "park.bumper_over_curb";
        public const string OutsideBay = "park.outside_bay";
        public const string CurbDistance = "park.curb_distance";
        public const string TooManyMoves = "park.too_many_moves";
        public const string TooManyAttempts = "park.too_many_attempts";
        public const string ForwardEntry = "park.forward_entry";
    }

    /// <summary>
    /// Bir geri geri park denemesi: giriş denemelerini ve alan içindeki hamleleri sayar, temasları
    /// kaydeder, "bitirdim" denince aracın alandaki konumunu ölçer.
    /// • Hamle: tek yöndeki hareket. Aynı yönde dur-devam yeni hamle değildir (kolay kontrolde parmak
    ///   kalkınca araç durur).
    /// • Araç "alana girdi": gövde merkezi alanın içinde.
    /// • Giriş denemesi: alan dışındayken başlayıp alana taşan her geri hamle.
    /// • Tampon: geri giderken gövdenin bir köşesi kaldırımın yol tarafı kenarını geçerse.
    /// </summary>
    public sealed class ParallelParkSession
    {
        /// <summary>Köşe tam çizgideyken yuvarlama hatası ihlal saymasın (m); ayar değeri değil.</summary>
        private const float EdgeTolerance = 1e-4f;

        private readonly ParallelParkLayout _layout;
        private readonly ParallelParkRules _rules;
        private readonly float _minMove;
        private readonly float _stationarySpeed;
        private readonly List<string> _violations = new List<string>();
        private readonly List<string> _log = new List<string>();
        private readonly Vector2[] _corners = new Vector2[4];

        private int _direction;
        private float _moveStart;
        private bool _moveCounted;
        private bool _moveStartedInside;
        private bool _moveAttempted;
        private bool _wasInside;

        public ParallelParkSession(ParallelParkDefinition def, ParallelParkLayout layout, ParallelParkRules rules)
        {
            if (def == null) throw new ArgumentNullException(nameof(def));
            _layout = layout ?? throw new ArgumentNullException(nameof(layout));
            _rules = rules ?? throw new ArgumentNullException(nameof(rules));
            _minMove = def.MinMoveDistance;
            _stationarySpeed = def.StationarySpeed;
            Reset();
        }

        public int EntryAttempts { get; private set; }
        public int MovesInside { get; private set; }
        /// <summary>Gövde merkezi alanın içinde.</summary>
        public bool IsInside { get; private set; }
        public bool IsStationary { get; private set; }
        /// <summary>Kaldırıma en uzak kalan kaldırım tarafı köşesinin mesafesi (m).</summary>
        public float CurbDistance { get; private set; }
        public bool Finished { get; private set; }
        /// <summary>Bitirildi ve hiçbir ihlal yok.</summary>
        public bool Succeeded => Finished && _violations.Count == 0;
        /// <summary>Oluş sırasıyla, her kod bir kez.</summary>
        public IReadOnlyList<string> Violations => _violations;
        /// <summary>Hata sayacı için olay kaydı: her yeni temas ayrı sayılır.</summary>
        public IReadOnlyList<string> Log => _log;
        public bool CanFinish => !Finished && IsInside && IsStationary;

        public void Reset()
        {
            _violations.Clear();
            _log.Clear();
            _direction = 0;
            _moveCounted = false;
            _moveAttempted = false;
            _moveStartedInside = false;
            _wasInside = false;
            EntryAttempts = 0;
            MovesInside = 0;
            IsInside = false;
            IsStationary = true;
            CurbDistance = 0f;
            Finished = false;
        }

        /// <param name="speed">m/s, ileri pozitif.</param>
        /// <param name="signedDistance">Aracın başlangıçtan beri işaretli yolu (m).</param>
        public void Step(in OrientedRect footprint, float speed, float signedDistance)
        {
            if (Finished) return;

            IsStationary = Math.Abs(speed) <= _stationarySpeed;
            IsInside = _layout.Bay.Contains(footprint.Center);
            CurbDistance = DistanceToCurb(footprint);

            if (!IsStationary)
            {
                var direction = Math.Sign(speed);
                if (direction != _direction)
                {
                    _direction = direction;
                    _moveStart = signedDistance;
                    _moveStartedInside = _wasInside;
                    _moveCounted = false;
                    _moveAttempted = false;
                }

                if (!_moveCounted && Math.Abs(signedDistance - _moveStart) >= _minMove)
                {
                    _moveCounted = true;
                    if (_moveStartedInside && ++MovesInside > _rules.MaxMovesInside)
                        Add(ParkCodes.TooManyMoves);
                }

                if (_direction < 0 && !_moveStartedInside && !_moveAttempted &&
                    Collision.Overlaps(_layout.Bay, footprint))
                {
                    _moveAttempted = true;
                    if (++EntryAttempts > _rules.MaxEntryAttempts)
                        Add(ParkCodes.TooManyAttempts);
                }

                if (_direction < 0 && _rules.BumperOverCurbForbidden && IsPastCurbLine(footprint))
                    Add(ParkCodes.BumperOverCurb);

                if (IsInside && !_wasInside && _direction > 0 && _rules.ReverseEntryRequired)
                    Add(ParkCodes.ForwardEntry);
            }

            _wasInside = IsInside;
        }

        public void OnContact(ObstacleKind kind)
        {
            if (Finished || !_rules.ContactForbidden) return;
            var code = kind == ObstacleKind.Curb ? ParkCodes.ContactCurb : ParkCodes.ContactCone;
            if (_violations.Contains(code)) _log.Add(code);
            else Add(code);
        }

        /// <summary>Sürücü "bitirdim" dedi: son konum ölçülür. Alanda ve duruyor olmalı.</summary>
        public bool Finish(in OrientedRect footprint)
        {
            if (!CanFinish) return false;

            if (_rules.MustBeFullyInside && !IsFullyInside(footprint))
                Add(ParkCodes.OutsideBay);
            CurbDistance = DistanceToCurb(footprint);
            if (CurbDistance > _rules.MaxCurbDistance + EdgeTolerance)
                Add(ParkCodes.CurbDistance);
            Finished = true;
            return true;
        }

        public bool IsFullyInside(in OrientedRect footprint)
        {
            footprint.GetCorners(_corners);
            var bay = _layout.Bay;
            var grown = new OrientedRect(bay.Center, bay.HalfLength + EdgeTolerance, bay.HalfWidth + EdgeTolerance,
                bay.Heading);
            for (int i = 0; i < 4; i++)
                if (!grown.Contains(_corners[i]))
                    return false;
            return true;
        }

        private bool IsPastCurbLine(in OrientedRect footprint)
        {
            footprint.GetCorners(_corners);
            var edge = _layout.Curb.Center.Y + _layout.Curb.HalfWidth;
            for (int i = 0; i < 4; i++)
                if (_corners[i].Y < edge - EdgeTolerance)
                    return true;
            return false;
        }

        // Kaldırım −y tarafında: kaldırıma en yakın iki köşe aracın kaldırım yanıdır.
        private float DistanceToCurb(in OrientedRect footprint)
        {
            footprint.GetCorners(_corners);
            var edge = _layout.Curb.Center.Y + _layout.Curb.HalfWidth;
            float nearest = float.MaxValue, second = float.MaxValue;
            for (int i = 0; i < 4; i++)
            {
                var d = _corners[i].Y - edge;
                if (d < nearest)
                {
                    second = nearest;
                    nearest = d;
                }
                else if (d < second)
                {
                    second = d;
                }
            }
            return Math.Max(0f, second);
        }

        private void Add(string code)
        {
            if (_violations.Contains(code)) return;
            _violations.Add(code);
            _log.Add(code);
        }
    }
}
