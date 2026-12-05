using UnityEngine;

namespace Ehliyet.Game.Cameras
{
    /// <summary>
    /// Kendi aracımızın katmanları: dış gövdeyi üstten bakış, kabin içini kabin kamerası görür.
    /// Adlar Tags and Layers ayarındakilerle aynı olmalı.
    /// </summary>
    public static class CameraLayers
    {
        public static int OwnCarExterior => LayerMask.NameToLayer("OwnCarExterior");
        public static int CabinInterior => LayerMask.NameToLayer("CabinInterior");

        public static void Assign(GameObject root, int layer)
        {
            foreach (var child in root.GetComponentsInChildren<Transform>(true))
                child.gameObject.layer = layer;
        }
    }
}
