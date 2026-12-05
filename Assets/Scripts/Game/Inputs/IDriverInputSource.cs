namespace Ehliyet.Game.Inputs
{
    /// <summary>Her karede simülasyondan önce sorulan girdi kaynağı (klavye, dokunma…).</summary>
    public interface IDriverInputSource
    {
        void Poll(float deltaTime, DriverControls controls);
    }
}
