using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

public static class ConvertToURPLit
{
    [MenuItem("Tools/Convert Selected Materials To URP Lit")]
    private static void Convert()
    {
        Shader lit = Shader.Find("Universal Render Pipeline/Lit");
        if (lit == null) { Debug.LogError("URP Lit shader not found."); return; }

        int done = 0;
        foreach (Object o in Selection.objects)
        {
            if (!(o is Material m) || m.shader == lit) continue;

            // Read everything BEFORE switching: the old shader defines these names.
            Texture albedo    = Tex(m, "_MainTex");
            Texture normal    = Tex(m, "_BumpMap");
            Texture metallic  = Tex(m, "_MetallicGlossMap");
            Texture occlusion = Tex(m, "_OcclusionMap");
            Color color = m.HasProperty("_Color") ? m.GetColor("_Color") : Color.white;
            bool cutout = m.GetTag("RenderType", false) == "TransparentCutout"
                       || m.IsKeywordEnabled("_ALPHATEST_ON");
            float cutoff = m.HasProperty("_Cutoff") ? m.GetFloat("_Cutoff") : 0.5f;
            string oldShader = m.shader.name;
            string[] oldTextures = m.GetTexturePropertyNames();

            Undo.RecordObject(m, "Convert to URP Lit");
            m.shader = lit;
            m.SetTexture("_BaseMap", albedo);
            m.SetColor("_BaseColor", color);
            if (normal)    { m.SetTexture("_BumpMap", normal); m.EnableKeyword("_NORMALMAP"); }
            if (metallic)  { m.SetTexture("_MetallicGlossMap", metallic);
                             m.EnableKeyword("_METALLICSPECGLOSSMAP"); }
            if (occlusion) { m.SetTexture("_OcclusionMap", occlusion);
                             m.EnableKeyword("_OCCLUSIONMAP"); }
            if (cutout)
            {
                m.SetFloat("_AlphaClip", 1f);
                m.SetFloat("_Cutoff", cutoff);
                m.EnableKeyword("_ALPHATEST_ON");
                m.renderQueue = (int)RenderQueue.AlphaTest;
            }
            EditorUtility.SetDirty(m);
            done++;

            if (albedo == null)
                Debug.LogWarning($"{m.name}: no _MainTex found on '{oldShader}'. "
                    + $"Its textures were: {string.Join(", ", oldTextures)}. "
                    + "Assign Base Map by hand.", m);
        }
        AssetDatabase.SaveAssets();
        Debug.Log($"Converted {done} materials to URP Lit.");
    }

    private static Texture Tex(Material m, string name) =>
        m.HasProperty(name) ? m.GetTexture(name) : null;
}