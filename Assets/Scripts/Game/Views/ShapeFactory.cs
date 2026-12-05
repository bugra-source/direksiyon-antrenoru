using Ehliyet.Core.Geometry;
using Ehliyet.Game.Common;
using UnityEngine;

namespace Ehliyet.Game.Views
{
    /// <summary>
    /// Sade şekilleri (collider'sız birim küp / silindir prefab'ı) oluşturur.
    /// Unity birim küpü 1×1×1, birim silindiri Ø1 × yükseklik 2'dir.
    /// </summary>
    public static class ShapeFactory
    {
        public static Renderer Create(Renderer prefab, Transform parent, string name, Material material)
        {
            var shape = Object.Instantiate(prefab, parent);
            shape.name = name;
            shape.sharedMaterial = material;
            return shape;
        }

        /// <summary>Küp: verilen ölçü (x = en, y = yükseklik, z = boy) ve yerel merkez.</summary>
        public static Renderer Box(Renderer cube, Transform parent, string name, Material material,
            Vector3 localCenter, Vector3 size)
        {
            var box = Create(cube, parent, name, material);
            box.transform.localPosition = localCenter;
            box.transform.localScale = size;
            return box;
        }

        /// <summary>Core yönlü dikdörtgenini yere oturan kutu olarak yerleştirir (dünya koordinatı).</summary>
        public static Renderer GroundRect(Renderer cube, Transform parent, string name, Material material,
            OrientedRect rect, float height, float bottom = 0f)
        {
            var box = Create(cube, parent, name, material);
            box.transform.SetPositionAndRotation(CoreToUnity.Position(rect.Center, bottom + height * 0.5f),
                CoreToUnity.Yaw(rect.Heading));
            box.transform.localScale = new Vector3(rect.HalfWidth * 2f, height, rect.HalfLength * 2f);
            return box;
        }

        /// <summary>Daire tabanlı dikey silindir (duba).</summary>
        public static Renderer Post(Renderer cylinder, Transform parent, string name, Material material,
            Circle baseCircle, float height)
        {
            var post = Create(cylinder, parent, name, material);
            post.transform.SetPositionAndRotation(CoreToUnity.Position(baseCircle.Center, height * 0.5f),
                Quaternion.identity);
            post.transform.localScale = new Vector3(baseCircle.Radius * 2f, height * 0.5f, baseCircle.Radius * 2f);
            return post;
        }
    }
}
