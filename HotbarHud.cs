using System.IO;
using UnityEngine;
using UnityEngine.UI;

// code is VERY messy (duh cuz its UI) so i'll be your guide for today
public static class HotbarHud
{
    public static Image[] Full = new Image[10];
    public static Image[] Half = new Image[10];
    public static RectTransform Selector; // the chosen one
    public static Image Crosshair;
    public static Image[] Armor = new Image[10];
    public static Image[] Icons = new Image[9];
    public static Image[] Bubbles = new Image[10];
    public static Image Fuel;
    public static void Build(string dir, int hearts = 10, int scale = 3)
    {
        var canva = new GameObject("Hearthbar").AddComponent<Canvas>();
        canva.renderMode = RenderMode.ScreenSpaceOverlay; // it shouldn't be in the 3D world
        var csgo = canva.gameObject.AddComponent<CanvasScaler>();
        csgo.uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize;
        csgo.scaleFactor = scale; // 3x3

        Add(canva, dir, "inventory_bar", 182, 22, -91, 0);

        string[] icons = { null, "icon_probe", "icon_scope", "icon_translator", "icon_flashlight", null, null, null, null };

        for (int i = 0; i < 9; i++)
            if (icons[i] != null)
                Icons[i] = Add(canva, dir, icons[i], 16, 16, -88 + i * 20, 3, true);

        for (int i = 0; i < 10; i++)
        {
            int x = -91 + i * 8;
            Add(canva, dir, "heart_empty", 9, 9, x, 30); // Try number 3 of aligning it properly
            Full[i] = Add(canva, dir, "heart_full", 9, 9, x, 30);
            Half[i] = Add(canva, dir, "heart_half", 9, 9, x, 30);
        }

        for (int i = 0; i < 10; i++)
        {
            int x = -91 + i * 8;
            Add(canva, dir, "armor_empty", 9, 9, x, 40);
            Armor[i] = Add(canva, dir, "armor_full", 9, 9, x, 40);
        }

        Selector = Add(canva, dir, "hotbar_selected", 24, 24, -92, -1).rectTransform;
        Crosshair = Add(canva, dir, "crosshair", 16, 16, 0, 0);
        var rt = Crosshair.rectTransform;
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = Vector2.zero;
        Crosshair.enabled = false;
        Add(canva, dir, "xp_empty", 182, 5, -91, 24);
        Fuel = Add(canva, dir, "xp_full", 182, 5, -91, 24);
        Fuel.type = Image.Type.Filled;
        Fuel.fillMethod = Image.FillMethod.Horizontal;
        Fuel.fillOrigin = 0;
        for (int i = 0; i < 10; i++)
            Bubbles[i] = Add(canva, dir, "bubble_full", 9, 9, 91 - 9 - i * 8, 40);
    }

    public static void Select(int slot) => Selector.anchoredPosition = new Vector2(-92 + slot * 20, -1); // holy mess

    static Image Add(Canvas c, string dir, string name, int w, int h, int x, int y, bool smooth = false)
    {
        var t = new Texture2D(2, 2) { filterMode = smooth ? FilterMode.Trilinear : FilterMode.Point }; // make a blank texture
        t.LoadImage(File.ReadAllBytes(Path.Combine(dir, name + ".png"))); // load the texture into image
        var r = new GameObject(name).AddComponent<Image>();
        r.sprite = Sprite.Create(t, new Rect(0, 0, t.width, t.height), Vector2.zero, 1); // transform it into a skinwalker of the image
        var rt = r.rectTransform; // boring placement logic
                 //rektTransform
        rt.SetParent(c.transform, false);
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0);
        rt.pivot = Vector2.zero;
        rt.sizeDelta = new Vector2(w, h);
        rt.anchoredPosition = new Vector2(x, y);
        return r;
    }
}