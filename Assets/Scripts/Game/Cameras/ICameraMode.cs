namespace Ehliyet.Game.Cameras
{
    /// <summary>
    /// Bir görünüm (üstten, kabin, omuz bakışı...). Yeni görünüm eklemek sürüş koduna dokunmaz.
    /// </summary>
    public interface ICameraMode
    {
        /// <summary>Mod etkinleşince kamerayı hazırlar.</summary>
        void Enter(CameraRig rig);

        /// <summary>Mod kapanırken açtıklarını geri alır.</summary>
        void Exit();

        void LateTick(in CameraContext context);
    }
}
