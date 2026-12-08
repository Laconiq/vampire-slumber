using System.Collections.Generic;
using TMPro;
using UnityEditor;

// TextMesh Pro fills a dynamic font atlas with every glyph it renders, in Play Mode as in the Editor,
// and the next save writes that atlas (megabytes of texture) into the font asset. Clearing the
// dynamic data just before the save keeps the file as committed; TMP adds the glyphs back on demand.
public class DynamicFontSaveGuard : AssetModificationProcessor
{
    private static string[] OnWillSaveAssets(string[] paths)
    {
        foreach (string path in paths)
        {
            if (!path.EndsWith(".asset")) continue;
            var font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(path);
            if (font != null && font.atlasPopulationMode == AtlasPopulationMode.Dynamic
                && new SerializedObject(font).FindProperty("m_ClearDynamicDataOnBuild").boolValue)
            {
                // The ligatures come from the source font file, not from rendering: keep them.
                var ligatures = new List<LigatureSubstitutionRecord>(font.fontFeatureTable.ligatureRecords);
                font.ClearFontAssetData(true);
                font.fontFeatureTable.ligatureRecords = ligatures;
            }
        }
        return paths;
    }
}
