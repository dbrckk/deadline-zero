using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace DeadlineZero.Gameplay
{
    /// <summary>
    /// Shared code-built primitives/materials for the ported gameplay actors.
    /// Every visual is built from Unity builtin meshes so gameplay compiles and runs
    /// before DzAssetLibrary/URP materials exist; replacement art can swap children later.
    /// </summary>
    public static class DzGameplayVisuals
    {
        private static readonly Dictionary<string, Mesh> Meshes = new Dictionary<string, Mesh>();

        public static Mesh Cube
        {
            get { return Builtin("Cube.fbx"); }
        }

        public static Mesh Sphere
        {
            get { return Builtin("Sphere.fbx"); }
        }

        public static Mesh Quad
        {
            get { return Builtin("Quad.fbx"); }
        }

        public static Mesh Cylinder
        {
            get { return Builtin("Cylinder.fbx"); }
        }

        public static Mesh Capsule
        {
            get { return Builtin("Capsule.fbx"); }
        }

        private static Mesh Builtin(string resourceName)
        {
            Mesh mesh;
            if (Meshes.TryGetValue(resourceName, out mesh))
            {
                return mesh;
            }
            mesh = Resources.GetBuiltinResource<Mesh>(resourceName);
            Meshes[resourceName] = mesh;
            return mesh;
        }

        /// <summary>URP/Unlit (or Standard fallback) material with optional emission/transparency.</summary>
        public static Material Unlit(Color color, float emission = 0f, bool transparent = false)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Unlit");
            if (shader == null)
            {
                shader = Shader.Find("Sprites/Default");
            }
            if (shader == null)
            {
                shader = Shader.Find("Standard");
            }
            if (shader == null)
            {
                return null;
            }

            Material material = new Material(shader);
            material.color = color;
            if (material.HasProperty("_BaseColor"))
            {
                material.SetColor("_BaseColor", color);
            }
            if (material.HasProperty("_Color"))
            {
                material.SetColor("_Color", color);
            }
            if (emission > 0f)
            {
                material.EnableKeyword("_EMISSION");
                if (material.HasProperty("_EmissionColor"))
                {
                    material.SetColor("_EmissionColor", new Color(color.r * emission, color.g * emission, color.b * emission, 1f));
                }
            }
            if (transparent)
            {
                if (material.HasProperty("_Surface"))
                {
                    material.SetFloat("_Surface", 1f);
                }
                if (material.HasProperty("_Blend"))
                {
                    material.SetFloat("_Blend", 0f);
                }
                if (material.HasProperty("_Mode"))
                {
                    material.SetFloat("_Mode", 3f);
                }
                material.renderQueue = (int)RenderQueue.Transparent;
            }
            return material;
        }

        /// <summary>Creates a primitive child renderer with shadows disabled.</summary>
        public static GameObject Part(
            string name,
            Transform parent,
            Mesh mesh,
            Vector3 localPosition,
            Vector3 localScale,
            Material material,
            Quaternion? localRotation = null)
        {
            GameObject part = new GameObject(name);
            part.transform.SetParent(parent, false);
            part.transform.localPosition = localPosition;
            part.transform.localScale = localScale;
            part.transform.localRotation = localRotation ?? Quaternion.identity;
            if (mesh != null)
            {
                MeshFilter filter = part.AddComponent<MeshFilter>();
                filter.sharedMesh = mesh;
                MeshRenderer renderer = part.AddComponent<MeshRenderer>();
                renderer.shadowCastingMode = ShadowCastingMode.Off;
                renderer.receiveShadows = false;
                if (material != null)
                {
                    renderer.sharedMaterial = material;
                }
            }
            return part;
        }

        public static void SetMaterial(GameObject part, Material material)
        {
            if (part == null || material == null)
            {
                return;
            }
            MeshRenderer renderer = part.GetComponent<MeshRenderer>();
            if (renderer != null)
            {
                renderer.sharedMaterial = material;
            }
        }

        public static void SetActive(GameObject part, bool active)
        {
            if (part != null && part.activeSelf != active)
            {
                part.SetActive(active);
            }
        }
    }
}
