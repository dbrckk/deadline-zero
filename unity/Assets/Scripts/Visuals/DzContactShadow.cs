using UnityEngine;
using UnityEngine.Rendering;

namespace DeadlineZero.Visuals
{
    /// <summary>
    /// Cheap soft contact shadow quad (radial blob) used to ground characters on mobile
    /// where per-character real-time shadows are disabled. Shares the baked contact shadow
    /// material and a built-in quad mesh; no new textures or materials are created.
    /// </summary>
    public static class DzContactShadow
    {
        private static Mesh _quad;

        public static GameObject Attach(Transform host, float radius, float opacity = 0.55f)
        {
            if (host == null)
            {
                return null;
            }
            Mesh mesh = QuadMesh();
            if (mesh == null)
            {
                return null;
            }
            GameObject shadow = new GameObject("DzContactShadow");
            Transform t = shadow.transform;
            t.SetParent(host, false);
            t.localPosition = new Vector3(0f, 0.015f, 0f);
            t.localRotation = Quaternion.Euler(90f, 0f, 0f);
            float diameter = Mathf.Max(0.05f, radius) * 2f;
            t.localScale = new Vector3(diameter, diameter, 1f);
            MeshFilter filter = shadow.AddComponent<MeshFilter>();
            filter.sharedMesh = mesh;
            MeshRenderer renderer = shadow.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = DzAssetLibrary.ContactShadowMaterial();
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            MaterialPropertyBlock block = new MaterialPropertyBlock();
            block.SetColor("_Color", new Color(1f, 1f, 1f, Mathf.Clamp01(opacity)));
            renderer.SetPropertyBlock(block);
            return shadow;
        }

        private static Mesh QuadMesh()
        {
            if (_quad != null)
            {
                return _quad;
            }
            GameObject temp = GameObject.CreatePrimitive(PrimitiveType.Quad);
            MeshFilter filter = temp.GetComponent<MeshFilter>();
            _quad = filter != null ? filter.sharedMesh : null;
            Collider collider = temp.GetComponent<Collider>();
            if (collider != null)
            {
                if (Application.isPlaying)
                {
                    Object.Destroy(collider);
                }
                else
                {
                    Object.DestroyImmediate(collider);
                }
            }
            if (Application.isPlaying)
            {
                Object.Destroy(temp);
            }
            else
            {
                Object.DestroyImmediate(temp);
            }
            return _quad;
        }
    }
}
