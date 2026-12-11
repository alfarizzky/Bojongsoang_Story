using System;
using UnityEngine;

namespace BojongsoangStory
{
    /// <summary>
    /// Visual Direction: "Petal & Ink — Bojongsoang Indie Anime Notebook"
    /// Built strictly from the custom 5-color palette:
    ///   - Ink Black    (#001514) : crisp outlines, hard offset drop shadows, high-contrast body text
    ///   - Dry Sage     (#BBC7A4) : calm notebook headers, money/academic warmth, sage badges
    ///   - Petal Frost  (#FFE1EA) : tactile anime paper dialogue box, cards, pills, and modals
    ///   - Violet       (#FFA0FD) : soft romantic hover glow & sakura highlights
    ///   - Indigo Bloom (#642CA9) : signature brand accent, headings, nameplates, active controls
    /// </summary>
    public static class VNTheme
    {
        // =====================================================================
        // CUSTOM 5-COLOR SIGNATURE PALETTE
        // =====================================================================
        public static readonly Color InkBlack        = new Color(0.000f, 0.082f, 0.078f, 1.00f); // #001514
        public static readonly Color DrySage         = new Color(0.733f, 0.780f, 0.643f, 1.00f); // #BBC7A4
        public static readonly Color PetalFrost      = new Color(1.000f, 0.882f, 0.918f, 1.00f); // #FFE1EA
        public static readonly Color Violet          = new Color(1.000f, 0.627f, 0.992f, 1.00f); // #FFA0FD
        public static readonly Color IndigoBloom     = new Color(0.392f, 0.173f, 0.663f, 1.00f); // #642CA9

        // Harmonized Surfaces & States (derived directly from the 5-color palette)
        public static readonly Color PetalPaper      = new Color(1.000f, 0.945f, 0.962f, 0.96f); // Lighter Petal Frost for crisp modals
        public static readonly Color PetalDialogue   = new Color(1.000f, 0.898f, 0.929f, 0.95f); // #FFE1EA @ 95%
        public static readonly Color PetalHover      = new Color(1.000f, 0.780f, 0.955f, 0.98f); // Soft Petal -> Violet hover blend
        public static readonly Color SageCard        = new Color(0.840f, 0.875f, 0.775f, 0.96f); // Soft Dry Sage memo surface
        public static readonly Color SageDeep        = new Color(0.365f, 0.455f, 0.305f, 1.00f); // High-contrast Sage text/icon
        public static readonly Color IndigoDeep      = new Color(0.282f, 0.114f, 0.494f, 1.00f); // Deeper Indigo for hover/press
        public static readonly Color InkSoft         = new Color(0.000f, 0.082f, 0.078f, 0.88f); // Dark ink overlay
        public static readonly Color InkShadow       = new Color(0.000f, 0.082f, 0.078f, 0.78f); // Tactile hard drop-shadow
        public static readonly Color BackdropDim     = new Color(0.000f, 0.055f, 0.055f, 0.68f);
        public static readonly Color SurfaceDisabled = new Color(0.850f, 0.820f, 0.835f, 0.72f);

        // Text Hierarchy (designed for >10:1 contrast on Petal Frost!)
        public static readonly Color TextOnLight     = InkBlack;                                  // #001514
        public static readonly Color TextMutedLight  = new Color(0.26f, 0.31f, 0.32f, 1.00f);     // Slate-ink secondary
        public static readonly Color TextDisabled    = new Color(0.48f, 0.47f, 0.50f, 1.00f);
        public static readonly Color TextOnDark      = PetalFrost;                                // #FFE1EA on Ink/Indigo
        public static readonly Color TextWhite       = new Color(0.99f, 0.98f, 0.99f, 1.00f);

        // Semantic Helpers (mapped cleanly into the palette)
        public static readonly Color AccentAmber     = IndigoBloom;                               // Primary accent
        public static readonly Color AccentGoldSoft  = DrySage;                                   // Warm secondary accent
        public static readonly Color AccentRose      = new Color(0.82f, 0.18f, 0.48f, 1.00f);     // Romantic berry-rose
        public static readonly Color AccentSky       = IndigoBloom;                               // Thesis progress
        public static readonly Color AccentEmerald   = SageDeep;                                  // Money / Done
        public static readonly Color AccentViolet    = IndigoDeep;                                // Warnet
        public static readonly Color AccentDanger    = new Color(0.76f, 0.14f, 0.22f, 1.00f);     // Warning / Penalty

        // Chat Bubbles
        public static readonly Color ChatBubbleIn    = PetalFrost;
        public static readonly Color ChatBubbleOut   = DrySage;
        public static readonly Color ChatPhoneBg     = new Color(0.000f, 0.082f, 0.078f, 0.95f);

        // Cached Fonts & Procedural Sprites
        private static Font regularFont;
        private static Font boldFont;

        private static Sprite roundedCardSprite;
        private static Sprite roundedPillSprite;
        private static Sprite outlinedCardSprite;
        private static Sprite outlinedPillSprite;
        private static Sprite notebookIconSprite;
        private static Sprite softCircleSprite;
        private static Sprite bottomGradientSprite;
        private static Sprite vignetteSprite;

        public static Font RegularFont
        {
            get
            {
                if (regularFont == null)
                    regularFont = LoadDynamicFont(new[] { "Trebuchet MS", "Segoe UI", "Calibri", "Arial" }, 32);
                return regularFont;
            }
        }

        public static Font BoldFont
        {
            get
            {
                if (boldFont == null)
                    boldFont = LoadDynamicFont(new[] { "Trebuchet MS Bold", "Segoe UI Semibold", "Trebuchet MS", "Arial Bold" }, 32);
                return boldFont;
            }
        }

        private static Font LoadDynamicFont(string[] candidates, int baseSize)
        {
            try
            {
                Font osFont = Font.CreateDynamicFontFromOSFont(candidates, baseSize);
                if (osFont != null) return osFont;
            }
            catch { }

            Font builtin = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (builtin != null) return builtin;
            return Resources.GetBuiltinResource<Font>("Arial.ttf");
        }

        public static Sprite RoundedCardSprite
        {
            get
            {
                if (roundedCardSprite == null)
                    roundedCardSprite = CreateRoundedRectSprite(96, 96, 22, 0, Color.white, Color.clear);
                return roundedCardSprite;
            }
        }

        public static Sprite RoundedPillSprite
        {
            get
            {
                if (roundedPillSprite == null)
                    roundedPillSprite = CreateRoundedRectSprite(96, 96, 30, 0, Color.white, Color.clear);
                return roundedPillSprite;
            }
        }

        /// <summary>Tactile indie VN card with crisp Ink Black outline (matches Play Button.png aesthetic).</summary>
        public static Sprite OutlinedCardSprite
        {
            get
            {
                if (outlinedCardSprite == null)
                    outlinedCardSprite = CreateRoundedRectSprite(96, 96, 22, 3, Color.white, InkBlack);
                return outlinedCardSprite;
            }
        }

        /// <summary>Tactile indie VN pill with crisp Ink Black outline.</summary>
        public static Sprite OutlinedPillSprite
        {
            get
            {
                if (outlinedPillSprite == null)
                    outlinedPillSprite = CreateRoundedRectSprite(96, 96, 32, 3, Color.white, InkBlack);
                return outlinedPillSprite;
            }
        }

        /// <summary>Crisp handmade Notebook/Paper icon for the single clean HUD button.</summary>
        public static Sprite NotebookIconSprite
        {
            get
            {
                if (notebookIconSprite == null)
                    notebookIconSprite = CreateNotebookIcon(128);
                return notebookIconSprite;
            }
        }

        public static Sprite SoftCircleSprite
        {
            get
            {
                if (softCircleSprite == null)
                    softCircleSprite = CreateSoftGlowCircle(64);
                return softCircleSprite;
            }
        }

        public static Sprite BottomGradientSprite
        {
            get
            {
                if (bottomGradientSprite == null)
                    bottomGradientSprite = CreateVerticalGradient(8, 128, new Color(0.0f, 0.082f, 0.078f, 0.55f), new Color(0.0f, 0.082f, 0.078f, 0f));
                return bottomGradientSprite;
            }
        }

        public static Sprite VignetteSprite
        {
            get
            {
                if (vignetteSprite == null)
                    vignetteSprite = CreateRadialVignette(128, 128);
                return vignetteSprite;
            }
        }

        private static Sprite CreateRoundedRectSprite(int w, int h, int radius, int borderWidth, Color fill, Color border)
        {
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.filterMode = FilterMode.Bilinear;

            Color[] pixels = new Color[w * h];
            float r = Mathf.Min(radius, Mathf.Min(w, h) * 0.48f);

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float dx = Mathf.Max(0f, Mathf.Max(r - x, x - (w - 1 - r)));
                    float dy = Mathf.Max(0f, Mathf.Max(r - y, y - (h - 1 - r)));
                    float dist = Mathf.Sqrt(dx * dx + dy * dy);
                    float edge = r - dist;

                    if (edge <= -0.5f)
                    {
                        pixels[y * w + x] = Color.clear;
                    }
                    else
                    {
                        float alpha = Mathf.Clamp01(edge + 0.5f);
                        bool isBorder = borderWidth > 0 && edge < borderWidth;
                        Color c = isBorder ? border : fill;
                        c.a *= alpha;
                        pixels[y * w + x] = c;
                    }
                }
            }

            tex.SetPixels(pixels);
            tex.Apply();

            float b = radius + borderWidth + 2;
            return Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect, new Vector4(b, b, b, b));
        }

        private static Sprite CreateNotebookIcon(int size)
        {
            Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.filterMode = FilterMode.Bilinear;

            Color[] px = new Color[size * size];
            for (int i = 0; i < px.Length; i++) px[i] = Color.clear;

            // Paper sheet bounds (x: 24..104, y: 14..114, bottom-up coordinates)
            int x0 = 24, x1 = 104, y0 = 14, y1 = 114;
            int fold = 22;

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    bool inside = x >= x0 && x <= x1 && y >= y0 && y <= y1;
                    // Cut top-right folded corner
                    if (inside && (x - (x1 - fold)) + (y - (y1 - fold)) > fold)
                        inside = false;

                    if (!inside) continue;

                    bool isBorder = (x - x0 < 5) || (x1 - x < 5) || (y - y0 < 5) || (y1 - y < 5) ||
                                    ((x - (x1 - fold)) + (y - (y1 - fold)) >= fold - 5);

                    bool isFoldTriangle = x >= x1 - fold && y >= y1 - fold;
                    bool isHeader = y >= y1 - 22 && y <= y1 - 5 && x >= x0 + 5 && x <= x1 - fold - 2;

                    // 3 neat notebook checklist lines + indigo bullet squares
                    bool isBullet = (x >= 36 && x <= 44) &&
                                    ((y >= 70 && y <= 78) || (y >= 50 && y <= 58) || (y >= 30 && y <= 38));
                    bool isLine = (x >= 50 && x <= 90) &&
                                  ((y >= 72 && y <= 76) || (y >= 52 && y <= 56) || (y >= 32 && y <= 36));

                    if (isBorder) px[y * size + x] = InkBlack;
                    else if (isFoldTriangle) px[y * size + x] = DrySage;
                    else if (isHeader) px[y * size + x] = IndigoBloom;
                    else if (isBullet) px[y * size + x] = IndigoBloom;
                    else if (isLine) px[y * size + x] = InkBlack;
                    else px[y * size + x] = Color.white;
                }
            }

            tex.SetPixels(px);
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f);
        }

        private static Sprite CreateSoftGlowCircle(int size)
        {
            Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.filterMode = FilterMode.Bilinear;
            Color[] pixels = new Color[size * size];
            float center = (size - 1) * 0.5f;

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float d = Vector2.Distance(new Vector2(x, y), new Vector2(center, center)) / center;
                    float a = Mathf.Pow(Mathf.Clamp01(1f - d), 2.1f);
                    pixels[y * size + x] = new Color(1f, 1f, 1f, a);
                }
            }

            tex.SetPixels(pixels);
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f);
        }

        private static Sprite CreateVerticalGradient(int w, int h, Color bottomColor, Color topColor)
        {
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.filterMode = FilterMode.Bilinear;
            Color[] pixels = new Color[w * h];

            for (int y = 0; y < h; y++)
            {
                float t = (float)y / (h - 1);
                Color c = Color.Lerp(bottomColor, topColor, t);
                for (int x = 0; x < w; x++) pixels[y * w + x] = c;
            }

            tex.SetPixels(pixels);
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 100f);
        }

        private static Sprite CreateRadialVignette(int w, int h)
        {
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.filterMode = FilterMode.Bilinear;
            Color[] pixels = new Color[w * h];

            for (int y = 0; y < h; y++)
            {
                float ny = (y / (float)(h - 1)) * 2f - 1f;
                for (int x = 0; x < w; x++)
                {
                    float nx = (x / (float)(w - 1)) * 2f - 1f;
                    float d = Mathf.Sqrt(nx * nx + ny * ny);
                    float a = Mathf.SmoothStep(0.60f, 1.38f, d) * 0.72f;
                    pixels[y * w + x] = new Color(0.0f, 0.055f, 0.055f, a);
                }
            }

            tex.SetPixels(pixels);
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 100f);
        }

        // =====================================================================
        // UI BUILDER HELPERS (Tactile Indie Anime Style)
        // =====================================================================

        public static RectTransform CreateRect(string name, Transform parent)
        {
            GameObject go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            return go.GetComponent<RectTransform>();
        }

        public static void StretchFull(RectTransform rt, float left = 0f, float bottom = 0f, float right = 0f, float top = 0f)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.offsetMin = new Vector2(left, bottom);
            rt.offsetMax = new Vector2(-right, -top);
        }

        public static UnityEngine.UI.Image CreatePanel(string name, Transform parent, Color color, Sprite sprite = null, bool raycast = false)
        {
            RectTransform rt = CreateRect(name, parent);
            UnityEngine.UI.Image img = rt.gameObject.AddComponent<UnityEngine.UI.Image>();
            img.color = color;
            if (sprite != null)
            {
                img.sprite = sprite;
                img.type = UnityEngine.UI.Image.Type.Sliced;
            }
            img.raycastTarget = raycast;
            return img;
        }

        public static void AddHardShadow(GameObject go, float offsetX = 5f, float offsetY = -6f)
        {
            UnityEngine.UI.Shadow sh = go.AddComponent<UnityEngine.UI.Shadow>();
            sh.effectColor = InkShadow;
            sh.effectDistance = new Vector2(offsetX, offsetY);
        }

        public static UnityEngine.UI.Text CreateText(
            string name,
            Transform parent,
            string content,
            int fontSize,
            Color color,
            TextAnchor align = TextAnchor.MiddleLeft,
            bool bold = false,
            bool addShadow = false)
        {
            RectTransform rt = CreateRect(name, parent);
            UnityEngine.UI.Text txt = rt.gameObject.AddComponent<UnityEngine.UI.Text>();
            txt.text = content;
            txt.font = bold ? BoldFont : RegularFont;
            txt.fontSize = fontSize;
            txt.fontStyle = bold ? FontStyle.Bold : FontStyle.Normal;
            txt.color = color;
            txt.alignment = align;
            txt.horizontalOverflow = HorizontalWrapMode.Wrap;
            txt.verticalOverflow = VerticalWrapMode.Overflow;
            txt.lineSpacing = 1.18f;
            txt.supportRichText = true;
            txt.raycastTarget = false;

            if (addShadow)
            {
                UnityEngine.UI.Shadow sh = rt.gameObject.AddComponent<UnityEngine.UI.Shadow>();
                sh.effectColor = new Color(0f, 0.08f, 0.08f, 0.45f);
                sh.effectDistance = new Vector2(0f, -1.5f);
            }
            return txt;
        }

        public static UnityEngine.UI.Button CreateStyledButton(
            string name,
            Transform parent,
            string label,
            int fontSize,
            Color normalBg,
            Color hoverBg,
            Color textColor,
            Action onClick,
            Sprite shape = null,
            TextAnchor textAlign = TextAnchor.MiddleCenter,
            bool bold = true,
            bool hardShadow = true)
        {
            UnityEngine.UI.Image bg = CreatePanel(name, parent, normalBg, shape ?? OutlinedCardSprite, true);
            if (hardShadow) AddHardShadow(bg.gameObject, 4f, -5f);

            UnityEngine.UI.Button btn = bg.gameObject.AddComponent<UnityEngine.UI.Button>();
            btn.targetGraphic = bg;
            btn.transition = UnityEngine.UI.Selectable.Transition.None;

            VNButtonVisual fx = bg.gameObject.AddComponent<VNButtonVisual>();
            fx.Setup(bg, normalBg, hoverBg);

            if (!string.IsNullOrEmpty(label))
            {
                UnityEngine.UI.Text txt = CreateText("Label", bg.transform, label, fontSize, textColor, textAlign, bold, false);
                StretchFull(txt.rectTransform, 22f, 6f, 22f, 6f);
            }

            if (onClick != null)
            {
                btn.onClick.AddListener(() => onClick());
            }

            return btn;
        }

        public static UnityEngine.UI.Button CreateImageSpriteButton(
            string name,
            Transform parent,
            Sprite sprite,
            Vector2 size,
            Action onClick)
        {
            RectTransform rt = CreateRect(name, parent);
            rt.sizeDelta = size;

            UnityEngine.UI.Image img = rt.gameObject.AddComponent<UnityEngine.UI.Image>();
            img.sprite = sprite;
            img.preserveAspect = true;
            img.color = Color.white;
            img.raycastTarget = true;

            UnityEngine.UI.Button btn = rt.gameObject.AddComponent<UnityEngine.UI.Button>();
            btn.targetGraphic = img;
            btn.transition = UnityEngine.UI.Selectable.Transition.None;

            VNButtonVisual fx = rt.gameObject.AddComponent<VNButtonVisual>();
            fx.Setup(img, Color.white, new Color(1.0f, 0.90f, 1.0f, 1.0f), 1.045f);

            if (onClick != null)
            {
                btn.onClick.AddListener(() => onClick());
            }

            return btn;
        }
    }

    public class VNButtonVisual : MonoBehaviour,
        UnityEngine.EventSystems.IPointerEnterHandler,
        UnityEngine.EventSystems.IPointerExitHandler,
        UnityEngine.EventSystems.IPointerDownHandler,
        UnityEngine.EventSystems.IPointerUpHandler
    {
        private UnityEngine.UI.Image targetImage;
        private UnityEngine.UI.Button button;
        private Color normalColor;
        private Color hoverColor;
        private float hoverScale = 1.022f;
        private Vector3 baseScale = Vector3.one;
        private bool hovered;

        public void Setup(UnityEngine.UI.Image img, Color normal, Color hover, float scale = 1.022f)
        {
            targetImage = img;
            normalColor = normal;
            hoverColor = hover;
            hoverScale = scale;
            button = GetComponent<UnityEngine.UI.Button>();
            baseScale = transform.localScale;
        }

        private void Update()
        {
            bool interactable = button == null || button.interactable;
            Color desiredColor = !interactable ? VNTheme.SurfaceDisabled : (hovered ? hoverColor : normalColor);
            Vector3 desiredScale = (!interactable || !hovered) ? baseScale : baseScale * hoverScale;

            if (targetImage != null)
            {
                targetImage.color = Color.Lerp(targetImage.color, desiredColor, Time.unscaledDeltaTime * 15f);
            }
            transform.localScale = Vector3.Lerp(transform.localScale, desiredScale, Time.unscaledDeltaTime * 16f);
        }

        public void OnPointerEnter(UnityEngine.EventSystems.PointerEventData eventData) { hovered = true; }
        public void OnPointerExit(UnityEngine.EventSystems.PointerEventData eventData) { hovered = false; }

        public void OnPointerDown(UnityEngine.EventSystems.PointerEventData eventData)
        {
            if (button == null || button.interactable)
                transform.localScale = baseScale * 0.975f;
        }

        public void OnPointerUp(UnityEngine.EventSystems.PointerEventData eventData)
        {
            transform.localScale = hovered ? baseScale * hoverScale : baseScale;
        }
    }
}
