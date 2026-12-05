namespace Ehliyet.Core.Vehicles
{
    /// <summary>Parçalı doğrusal tablo; uçlarda sabit tutar.</summary>
    public static class TorqueCurve
    {
        public static float Evaluate((float speed, float torque)[] curve, float speed)
        {
            if (speed <= curve[0].speed) return curve[0].torque;
            var last = curve.Length - 1;
            if (speed >= curve[last].speed) return curve[last].torque;
            for (int i = 1; i <= last; i++)
            {
                if (speed <= curve[i].speed)
                {
                    var a = curve[i - 1];
                    var b = curve[i];
                    var t = (speed - a.speed) / (b.speed - a.speed);
                    return a.torque + (b.torque - a.torque) * t;
                }
            }
            return curve[last].torque;
        }
    }
}
