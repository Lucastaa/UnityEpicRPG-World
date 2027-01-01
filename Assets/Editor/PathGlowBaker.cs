using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Tilemaps;

/// <summary>
/// Ve lai ban do loi di (Assets/Materials/PathMask.png) tu cac Tilemap dang mo,
/// de shader lam sang co sat duong. Chay lai sau khi sua duong: Tools > Loi Di Sang > Ve lai.
/// </summary>
public static class PathGlowBaker
{
    const string MaskPath = "Assets/Materials/PathMask.png";
    const string MaterialPath = "Assets/Materials/GrassPathGlow.mat";

    const int MinPathCells = 25;   // cum dat nho hon so o nay khong tinh la duong
    const float GlowWidth = 1.7f;  // co cach duong toi da bao nhieu o thi con sang
    const float DirtGlow = 0.6f;   // duong dat sang yeu hon duong da

    static readonly string[] StoneTiles = { "stone path", "stone ground", "gravel to" };
    static readonly string[] DirtTiles = { "dirt1 to grass", "dirt2 to grass" };
    static readonly string[] GroundMaps = { "Ground2", "LowGround", "DecorGround" };

    [MenuItem("Tools/Loi Di Sang/Ve lai")]
    public static void Bake()
    {
        var maps = new List<Tilemap>();
        foreach (Tilemap map in Object.FindObjectsByType<Tilemap>(FindObjectsSortMode.None))
            if (System.Array.IndexOf(GroundMaps, map.name) >= 0)
                maps.Add(map);
        if (maps.Count == 0)
        {
            Debug.LogWarning("Khong thay Tilemap mat dat, hay mo scene GamePlay truoc.");
            return;
        }

        BoundsInt area = maps[0].cellBounds;
        foreach (Tilemap map in maps)
        {
            area.SetMinMax(Vector3Int.Min(area.min, map.cellBounds.min), Vector3Int.Max(area.max, map.cellBounds.max));
        }
        int w = area.size.x, h = area.size.y;

        var glow = new float[w, h];
        foreach (Tilemap map in maps)
            for (int x = 0; x < w; x++)
                for (int y = 0; y < h; y++)
                    glow[x, y] = Mathf.Max(glow[x, y], PathGlow(map.GetSprite(new Vector3Int(area.xMin + x, area.yMin + y, 0))));

        RemoveSmallPatches(glow, w, h);

        var pixels = new Color32[w * h];
        int r = Mathf.CeilToInt(GlowWidth);
        for (int x = 0; x < w; x++)
            for (int y = 0; y < h; y++)
            {
                float best = 0f;
                for (int dx = -r; dx <= r; dx++)
                    for (int dy = -r; dy <= r; dy++)
                    {
                        int nx = x + dx, ny = y + dy;
                        if (nx >= 0 && ny >= 0 && nx < w && ny < h)
                            best = Mathf.Max(best, glow[nx, ny] * Mathf.Clamp01(1f - Mathf.Sqrt(dx * dx + dy * dy) / GlowWidth));
                    }
                byte v = (byte)Mathf.RoundToInt(255 * best);
                pixels[y * w + x] = new Color32(v, v, v, 255);
            }

        var tex = new Texture2D(w, h, TextureFormat.RGB24, false);
        tex.SetPixels32(pixels);
        File.WriteAllBytes(MaskPath, tex.EncodeToPNG());
        Object.DestroyImmediate(tex);
        AssetDatabase.ImportAsset(MaskPath);

        var importer = (TextureImporter)AssetImporter.GetAtPath(MaskPath);
        importer.textureType = TextureImporterType.Default;
        importer.sRGBTexture = false;
        importer.mipmapEnabled = false;
        importer.npotScale = TextureImporterNPOTScale.None;
        importer.wrapMode = TextureWrapMode.Clamp;
        importer.filterMode = FilterMode.Bilinear;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.SaveAndReimport();

        var mat = AssetDatabase.LoadAssetAtPath<Material>(MaterialPath);
        mat.SetTexture("_PathMask", AssetDatabase.LoadAssetAtPath<Texture2D>(MaskPath));
        Vector3 origin = maps[0].CellToWorld(area.min);
        mat.SetVector("_PathRect", new Vector4(origin.x, origin.y, w, h));
        EditorUtility.SetDirty(mat);
        AssetDatabase.SaveAssets();
    }

    static float PathGlow(Sprite sprite)
    {
        if (sprite == null) return 0f;
        foreach (string key in StoneTiles)
            if (sprite.texture.name.StartsWith(key)) return 1f;
        foreach (string key in DirtTiles)
            if (sprite.texture.name.StartsWith(key)) return DirtGlow;
        return 0f;
    }

    static void RemoveSmallPatches(float[,] cells, int w, int h)
    {
        var seen = new bool[w, h];
        for (int x = 0; x < w; x++)
            for (int y = 0; y < h; y++)
            {
                if (cells[x, y] <= 0f || seen[x, y]) continue;
                var patch = new List<Vector2Int> { new Vector2Int(x, y) };
                seen[x, y] = true;
                for (int i = 0; i < patch.Count; i++)
                    for (int dx = -1; dx <= 1; dx++)
                        for (int dy = -1; dy <= 1; dy++)
                        {
                            int nx = patch[i].x + dx, ny = patch[i].y + dy;
                            if (nx < 0 || ny < 0 || nx >= w || ny >= h || seen[nx, ny] || cells[nx, ny] <= 0f) continue;
                            seen[nx, ny] = true;
                            patch.Add(new Vector2Int(nx, ny));
                        }
                if (patch.Count < MinPathCells)
                    foreach (Vector2Int c in patch) cells[c.x, c.y] = 0f;
            }
    }
}
