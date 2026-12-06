using UnityEngine;

internal static class MapMarker
{
    private static Sprite markerSprite;

    public static void Place(Transform parent, string markerName, Color color, float duration)
    {
        if (parent == null || Map.Instance == null)
            return;

        Transform existingMarker = parent.Find(markerName);
        if (existingMarker != null)
            Object.Destroy(existingMarker.gameObject);

        GameObject marker = new GameObject(markerName);
        marker.transform.SetParent(parent, false);
        marker.transform.localPosition = Vector3.zero;

        MapCustom mapCustom = marker.AddComponent<MapCustom>();
        mapCustom.sprite = GetSprite();
        mapCustom.color = color;

        Object.Destroy(marker, duration);
    }

    private static Sprite GetSprite()
    {
        if (markerSprite != null)
            return markerSprite;

        const int size = 40;
        const float pixelsPerUnit = size * 5f;

        Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
        Vector2 center = new Vector2(size / 2f, size / 2f);
        float radius = size / 2f;

        for (int x = 0; x < size; x++)
        {
            for (int y = 0; y < size; y++)
            {
                float distance = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), center);
                bool inside = distance <= radius;
                texture.SetPixel(x, y, new Color(1f, 1f, 1f, inside ? 1f : 0f));
            }
        }

        texture.Apply();

        markerSprite = Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), pixelsPerUnit);

        return markerSprite;
    }
}
