using System;

namespace Ehliyet.Game.Cameras
{
    /// <summary>
    /// Baş dönüşü: düğmeler basılıyken hedef açıya, bırakılınca öne doğru sabit hızla döner.
    /// Açı derece; sol negatif, sağ pozitif. Unity'ye bağımlı değil (testli).
    /// </summary>
    public sealed class HeadTurn
    {
        private readonly float _maxAngle;
        private readonly float _speed;

        public HeadTurn(float maxAngle, float speedPerSecond)
        {
            _maxAngle = maxAngle;
            _speed = speedPerSecond;
        }

        public float Yaw { get; private set; }

        /// <summary>İkisi birden basılıysa ya da hiçbiri basılı değilse öne bakar.</summary>
        public void Step(float deltaTime, bool left, bool right)
        {
            var target = left == right ? 0f : left ? -_maxAngle : _maxAngle;
            var step = _speed * deltaTime;
            Yaw = Math.Abs(target - Yaw) <= step ? target : Yaw + Math.Sign(target - Yaw) * step;
        }

        /// <summary>Baş, aynalara bakılamayacak kadar döndü mü.</summary>
        public bool IsLookingAway(float hideAngle) => Math.Abs(Yaw) > hideAngle;
    }
}
