using System;
using UnityEngine;

namespace BojongsoangStory
{
    /// <summary>
    /// Visual Direction: Warm Twilight Bojongsoang Anime Visual Novel.
    /// Deep midnight-indigo frosted glass panels with warm amber-gold & sakura-rose accents,
    /// crisp 9-sliced rounded corners, layered shadows, and 4.5:1+ readable typography.
    /// </summary>
    public static class VNTheme
    {
        // Surface Palette (3-shade midnight glass family)
        public static readonly Color SurfaceDeep      = new Color(0.035f, 0.055f, 0.115f, 0.94f); // #090E1D
        public static readonly Color SurfaceGlass     = new Color(0.055f, 0.085f, 0.165f, 0.90f); // #0E162A
        public static readonly Color SurfaceCard      = new Color(0.095f, 0.140f, 0.245f, 0.92f); // #18243F
        public static readonly Color SurfaceCardHover = new Color(0.145f, 0.205f, 0.340f, 0.96f); // #253457
        public static readonly Color SurfaceDisabled  = new Color(0.065f, 0.085f, 0.140f, 0.65f);
        public static readonly Color BackdropDim      = new Color(0.015f, 0.025f, 0.065f, 0.72f);

        // Accents & Semantic Tokens
        public static readonly Color AccentAmber      = new Color(0.961f, 0.620f, 0.043f, 1.00f); // #F59E0B
        public static readonly Color AccentAmberDeep  = new Color(0.851f, 0.467f, 0.024f, 1.00f); // #D97706
        public static readonly Color AccentGoldSoft   = new Color(0.992f, 0.827f, 0.302f, 1.00f); // #FCD34D
        public static readonly Color AccentRose       = new Color(0.984f, 0.443f, 0.522f, 1.00f); // #FB7185
        public static readonly Color AccentRoseDeep   = new Color(0.882f, 0.114f, 0.282f, 1.00f); // #E11D48
        public static readonly Color AccentSky        = new Color(0.220f, 0.741f, 0.973f, 1.00f); // #38BDF8
        public static readonly Color AccentEmerald    = new Color(0.290f, 0.871f, 0.502f, 1.00f); // #4ADE80
        public static readonly Color AccentViolet     = new Color(0.655f, 0.545f, 0.980f, 1.00f); // #A78BFA
        public static readonly Color AccentOrange     = new Color(0.984f, 0.573f, 0.235f, 1.00f); // #FB923C
        public static readonly Color AccentDanger     = new Color(0.973f, 0.443f, 0.443f, 1.00f); // #F87171

        // Borders & Dividers
        public static readonly Color BorderSubtle     = new Color(0.45f, 0.55f, 0.75f, 0.24f);
        public static readonly Color BorderGlow       = new Color(0.98f, 0.75f, 0.24f, 0.55f);

        // Text Hierarchy
        public static readonly Color TextPrimary      = new Color(0.973f, 0.980f, 0.988f, 1.00f); // #F8FAFC
        public static readonly Color TextSecondary    = new Color(0.796f, 0.835f, 0.882f, 1.00f); // #CBD5E1
        public static readonly Color TextMuted        = new Color(0.580f, 0.639f, 0.722f, 1.00f); // #94A3B8
        public static readonly Color TextDisabled     = new Color(0.392f, 0.455f, 0.545f, 1.00f); // #64748B

        // Chat Bubbles
        public static readonly Color ChatBubbleIn     = new Color(0.145f, 0.200f, 0.325f, 0.96f);
        public static readonly Color ChatBubbleOut    = new Color(0.165f, 0.340f, 0.580f, 0.96f);
        public static readonly Color ChatPhoneBg      = new Color(0.045f, 0.070f, 0.135f, 0.95f);

        // Cached Fonts & Procedural Sprites
        private static Font regularFont;
        private static Font boldFont;

        private static Sprite roundedCardSprite;
        private static Sprite roundedPillSprite;
        private static Sprite borderedGlassSprite;
        private static Sprite softCircleSprite;
        private static Sprite bottomGradientSprite;
        private static Sprite vignetteSprite;

        public static Font RegularFont
        {
            get
            {
                if (regularFont == null)
                {
                    regularFont = LoadDynamicFont(new[] { "Segoe UI", "Calibri", "Verdana", "Arial" }, 32);
                }
                return regularFont;
            }
        }

        public static Font BoldFont
        {
            get
            {
                if (boldFont == null)
                {
                    boldFont = LoadDynamicFont(new[] { "Segoe UI Semibold", "Segoe UI Bold", "Segoe UI", "Arial Bold", "Arial" }, 32);
                }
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
                    roundedCardSprite = CreateRoundedRectSprite(96, 96, 20, 0, Color.white, Color.clear);
                return roundedCardSprite;
            }
        }

        public static Sprite RoundedPillSprite
        {
            get
            {
                if (roundedPillSprite == null)
                    roundedPillSprite = CreateRoundedRectSprite(96, 96, 28, 0, Color.white, Color.clear);
                return roundedPillSprite;
            }
        }

        public static Sprite BorderedGlassSprite
        {
            get
            {
                if (borderedGlassSprite == null)
                    borderedGlassSprite = CreateRoundedRectSprite(96, 96, 22, 2, Color.white, new Color(1f, 1f, 1f, 0.28f));
                return borderedGlassSprite;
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
                    bottomGradientSprite = CreateVerticalGradient(8, 128, new Color(0.02f, 0.04f, 0.09f, 0.88f), new Color(0.02f, 0.04f, 0.09f, 0f));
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
                        Color c = isBorder ? Color.Lerp(fill, border, border.a) : fill;
                        if (isBorder) c.a = Mathf.Max(fill.a, border.a);
                        c.a *= alpha;
                        pixels[y * w + x] = c;
                    }
                }
            }

            tex.SetPixels(pixels);
            tex.Apply();

            float b = radius + 2;
            return Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect, new Vector4(b, b, b, b));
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
                for (int x = 0; x < w; x++)
                {
                    pixels[y * w + x] = c;
                }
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
                    float a = Mathf.SmoothStep(0.55f, 1.35f, d) * 0.78f;
                    pixels[y * w + x] = new Color(0.02f, 0.01f, 0.04f, a);
                }
            }

            tex.SetPixels(pixels);
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 100f);
        }

        // =====================================================================
        // UI BUILDER HELPERS (Fully-qualified UnityEngine.UI types)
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

        public static UnityEngine.UI.Text CreateText(
            string name,
            Transform parent,
            string content,
            int fontSize,
            Color color,
            TextAnchor align = TextAnchor.MiddleLeft,
            bool bold = false,
            bool addShadow = true)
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
                sh.effectColor = new Color(0f, 0f, 0f, 0.55f);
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
            bool bold = true)
        {
            UnityEngine.UI.Image bg = CreatePanel(name, parent, normalBg, shape ?? RoundedCardSprite, true);
            UnityEngine.UI.Button btn = bg.gameObject.AddComponent<UnityEngine.UI.Button>();
            btn.targetGraphic = bg;
            btn.transition = UnityEngine.UI.Selectable.Transition.None;

            // Smooth hover/press color & subtle scale helper component
            VNButtonVisual fx = bg.gameObject.AddComponent<VNButtonVisual>();
            fx.Setup(bg, normalBg, hoverBg);

            if (!string.IsNullOrEmpty(label))
            {
                UnityEngine.UI.Text txt = CreateText("Label", bg.transform, label, fontSize, textColor, textAlign, bold, true);
                StretchFull(txt.rectTransform, 22f, 6f, 22f, 6f);
            }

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
        private Vector3 baseScale = Vector3.one;
        private bool hovered;

        public void Setup(UnityEngine.UI.Image img, Color normal, Color hover)
        {
            targetImage = img;
            normalColor = normal;
            hoverColor = hover;
            button = GetComponent<UnityEngine.UI.Button>();
            baseScale = transform.localScale;
        }

        private void Update()
        {
            bool interactable = button == null || button.interactable;
            Color desiredColor = !interactable ? VNTheme.SurfaceDisabled : (hovered ? hoverColor : normalColor);
            Vector3 desiredScale = (!interactable || !hovered) ? baseScale : baseScale * 1.018f;

            if (targetImage != null)
            {
                targetImage.color = Color.Lerp(targetImage.color, desiredColor, Time.unscaledDeltaTime * 14f);
            }
            transform.localScale = Vector3.Lerp(transform.localScale, desiredScale, Time.unscaledDeltaTime * 16f);
        }

        public void OnPointerEnter(UnityEngine.EventSystems.PointerEventData eventData)
        {
            hovered = true;
        }

        public void OnPointerExit(UnityEngine.EventSystems.PointerEventData eventData)
        {
            hovered = false;
        }

        public void OnPointerDown(UnityEngine.EventSystems.PointerEventData eventData)
        {
            if (button == null || button.interactable)
                transform.localScale = baseScale * 0.985f;
        }

        public void OnPointerUp(UnityEngine.EventSystems.PointerEventData eventData)
        {
            transform.localScale = hovered ? baseScale * 1.018f : baseScale;
        }
    }
}
