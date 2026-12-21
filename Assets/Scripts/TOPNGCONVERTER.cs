using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using System.IO;

public class ExtractSubSprites
{
    [MenuItem("Assets/Extract Sprites to PNG")]
    public static void Extract()
    {
        Object selected = Selection.activeObject;
        if (selected == null)
        {
            Debug.LogError("Zaznacz najpierw plik z animacją (ten z niebieską kostką)!");
            return;
        }

        string assetPath = AssetDatabase.GetAssetPath(selected);
        Object[] allAssets = AssetDatabase.LoadAllAssetsAtPath(assetPath);

        // Tworzy folder obok zaznaczonego pliku
        string outputFolder = Path.Combine(Path.GetDirectoryName(assetPath), selected.name + "_Extracted");
        Directory.CreateDirectory(outputFolder);

        int count = 0;
        foreach (Object obj in allAssets)
        {
            if (obj is Sprite sprite)
            {
                Texture2D extracted = ExtractSpriteTexture(sprite);
                byte[] pngData = extracted.EncodeToPNG();
                string filePath = Path.Combine(outputFolder, sprite.name + ".png");
                File.WriteAllBytes(filePath, pngData);
                Object.DestroyImmediate(extracted);
                count++;
            }
        }

        AssetDatabase.Refresh();
        Debug.Log($"Gotowe! Wypakowano {count} sprite'ów do folderu: {outputFolder}");
    }

    private static Texture2D ExtractSpriteTexture(Sprite sprite)
    {
        Texture2D source = sprite.texture;
        Rect rect = sprite.rect;

        // Zapisujemy aktualny stan i tworzymy czysty bufor
        RenderTexture rt = RenderTexture.GetTemporary(
            source.width,
            source.height,
            0,
            RenderTextureFormat.ARGB32,
            RenderTextureReadWrite.sRGB
        );
        rt.filterMode = FilterMode.Point;

        RenderTexture previous = RenderTexture.active;
        RenderTexture.active = rt;
        GL.Clear(true, true, Color.clear);

        // Rysujemy teksturę 1:1 bez użycia wadliwego shadera
        Graphics.Blit(source, rt);

        Texture2D readable = new Texture2D((int)rect.width, (int)rect.height, TextureFormat.RGBA32, false);
        readable.filterMode = FilterMode.Point;
        readable.ReadPixels(new Rect(rect.x, rect.y, rect.width, rect.height), 0, 0);

        // Pobieramy kolor piksela z samego rogu (np. lewego dolnego), bo tam zawsze jest tło
        Color bgColor = readable.GetPixel(0, 0);
        Color[] pixels = readable.GetPixels();
        for (int i = 0; i < pixels.Length; i++)
        {
            // Jeśli piksel jest bardzo podobny do koloru tła z rogu, robimy go przezroczystym
            if (Vector4.Distance(pixels[i], bgColor) < 0.05f)
                pixels[i] = Color.clear;
        }
        readable.SetPixels(pixels);
        readable.Apply();

        RenderTexture.active = previous;
        RenderTexture.ReleaseTemporary(rt);

        return readable;
    }
}