using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using UnityEditor.U2D.Sprites;
using System.IO;

public class BatchAutoSlice
{
    [MenuItem("Assets/Batch Auto Slice (Multiple)")]
    public static void AutoSliceSelected()
    {
        Object[] selected = Selection.objects;
        if (selected.Length == 0)
        {
            
        }

        int count = 0;
        var factory = new SpriteDataProviderFactories();
        factory.Init();

        foreach (Object obj in selected)
        {
            string path = AssetDatabase.GetAssetPath(obj);
            if (string.IsNullOrEmpty(path) || !path.EndsWith(".png")) continue;

            TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null) continue;

            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Multiple;
            importer.SaveAndReimport();

            byte[] fileData = File.ReadAllBytes(path);
            Texture2D tex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            tex.LoadImage(fileData);

            int width = tex.width;
            int height = tex.height;
            Color32[] pixels = tex.GetPixels32();

            int minX = width, maxX = -1, minY = height, maxY = -1;
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    if (pixels[y * width + x].a > 0)
                    {
                        if (x < minX) minX = x;
                        if (x > maxX) maxX = x;
                        if (y < minY) minY = y;
                        if (y > maxY) maxY = y;
                    }
                }
            }
            Object.DestroyImmediate(tex);

            if (maxX >= minX && maxY >= minY)
            {
                Rect sliceRect = new Rect(minX, minY, maxX - minX + 1, maxY - minY + 1);

                var dataProvider = factory.GetSpriteEditorDataProviderFromObject(importer);
                dataProvider.InitSpriteEditorDataProvider();

                var rectData = new SpriteRect
                {
                    name = obj.name + "_0",
                    rect = sliceRect,
                    alignment = SpriteAlignment.Center, // <-- Środek
                    pivot = new Vector2(0.5f, 0.5f),    // <-- (0.5, 0.5)
                    spriteID = GUID.Generate()
                };

                dataProvider.SetSpriteRects(new[] { rectData });
                dataProvider.Apply();

                importer.SaveAndReimport();
                count++;
            }
        }

        AssetDatabase.Refresh();
        Debug.Log($"Gotowe! Automatycznie pocięto {count} plików PNG ze środkiem na Center.");
    }
}
