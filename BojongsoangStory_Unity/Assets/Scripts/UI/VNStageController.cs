using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BojongsoangStory
{
    public class VNStageController : MonoBehaviour
    {
        private RectTransform stageRoot;
        private UnityEngine.UI.Image bgBack;
        private UnityEngine.UI.Image bgFront;
        private UnityEngine.UI.Image bottomAtmosphere;
        private UnityEngine.UI.Image propImage;
        private CanvasGroup propGroup;
        private Coroutine propFadeRoutine;
        private UnityEngine.UI.Image vignetteOverlay;
        private UnityEngine.UI.Image flashOverlay;
        private UnityEngine.UI.Image blackCurtain;

        private readonly Dictionary<StageSlot, StageCharacterView> slotViews = new Dictionary<StageSlot, StageCharacterView>();
        private readonly List<BokehMote> motes = new List<BokehMote>();

        private Coroutine bgFadeRoutine;
        private Coroutine shakeRoutine;
        private bool horrorMode;
        private StageCinematicMode cinematicMode = StageCinematicMode.None;
        private float bgZoomPhase;
        private float cinematicPhase;
        private float flickerCooldown;
        private string currentBgKey = "black";
        private bool currentBgIsSplash;
        private string currentPropKey = "";

        private class StageCharacterView
        {
            public RectTransform root;
            public UnityEngine.UI.Image image;
            public CanvasGroup group;
            public string currentKey;
            public CharacterId ownerId;
            public SpriteFxMode fxMode;
            public float baseX;
            public float baseY;
            public float displayHeight;
            public bool visible;
            public bool isSpeaking;
            public Coroutine fadeRoutine;
            public float floatPhase;
        }

        private class BokehMote
        {
            public RectTransform rt;
            public UnityEngine.UI.Image img;
            public Vector2 velocity;
            public float phase;
            public float baseAlpha;
        }

        public void Initialize(Transform parentCanvas)
        {
            stageRoot = VNTheme.CreateRect("StageRoot", parentCanvas);
            VNTheme.StretchFull(stageRoot);

            // Solid base black behind backgrounds
            UnityEngine.UI.Image solidBase = VNTheme.CreatePanel("SolidBlackBase", stageRoot, Color.black, null, false);
            VNTheme.StretchFull(solidBase.rectTransform);

            // Dual background layers for seamless crossfading
            bgBack = CreateBackgroundLayer("BG_Back");
            bgFront = CreateBackgroundLayer("BG_Front");
            bgFront.color = new Color(1f, 1f, 1f, 0f);

            // Subtle drifting warm ambient light motes
            RectTransform moteContainer = VNTheme.CreateRect("AmbientMotes", stageRoot);
            VNTheme.StretchFull(moteContainer);
            BuildAmbientMotes(moteContainer, 18);

            // Character sprite layer (Left, Center, Right)
            RectTransform charLayer = VNTheme.CreateRect("CharacterLayer", stageRoot);
            VNTheme.StretchFull(charLayer);

            slotViews[StageSlot.Left]   = CreateCharacterSlot("Char_Left", charLayer, -440f);
            slotViews[StageSlot.Center] = CreateCharacterSlot("Char_Center", charLayer, 0f);
            slotViews[StageSlot.Right]  = CreateCharacterSlot("Char_Right", charLayer, 440f);

            // Centered Prop Overlay (e.g., buket bunga untuk Alya on Day 5 Date 2)
            RectTransform propRt = VNTheme.CreateRect("PropOverlay", stageRoot);
            propRt.anchorMin = new Vector2(0.5f, 0.54f);
            propRt.anchorMax = new Vector2(0.5f, 0.54f);
            propRt.pivot = new Vector2(0.5f, 0.5f);
            propRt.anchoredPosition = Vector2.zero;
            propRt.sizeDelta = new Vector2(460f, 560f);
            propImage = propRt.gameObject.AddComponent<UnityEngine.UI.Image>();
            propImage.preserveAspect = true;
            propImage.raycastTarget = false;
            propGroup = propRt.gameObject.AddComponent<CanvasGroup>();
            propGroup.alpha = 0f;
            propGroup.blocksRaycasts = false;

            // Subtle bottom atmospheric gradient so dialogue box sits luxuriously on screen
            bottomAtmosphere = VNTheme.CreatePanel("BottomAtmosphere", stageRoot, new Color(1f, 1f, 1f, 0.72f), VNTheme.BottomGradientSprite, false);
            bottomAtmosphere.type = UnityEngine.UI.Image.Type.Simple;
            bottomAtmosphere.rectTransform.anchorMin = new Vector2(0f, 0f);
            bottomAtmosphere.rectTransform.anchorMax = new Vector2(1f, 0.42f);
            bottomAtmosphere.rectTransform.offsetMin = Vector2.zero;
            bottomAtmosphere.rectTransform.offsetMax = Vector2.zero;

            // Vignette overlay (stronger during Horror Day 4)
            vignetteOverlay = VNTheme.CreatePanel("VignetteOverlay", stageRoot, new Color(1f, 1f, 1f, 0.25f), VNTheme.VignetteSprite, false);
            vignetteOverlay.type = UnityEngine.UI.Image.Type.Simple;
            VNTheme.StretchFull(vignetteOverlay.rectTransform);

            // Flash overlay (red/white transitions)
            flashOverlay = VNTheme.CreatePanel("FlashOverlay", stageRoot, new Color(1f, 1f, 1f, 0f), null, false);
            VNTheme.StretchFull(flashOverlay.rectTransform);

            // Black fade curtain
            blackCurtain = VNTheme.CreatePanel("BlackCurtain", stageRoot, new Color(0f, 0f, 0f, 0f), null, false);
            VNTheme.StretchFull(blackCurtain.rectTransform);
        }

        private UnityEngine.UI.Image CreateBackgroundLayer(string layerName)
        {
            UnityEngine.UI.Image img = VNTheme.CreatePanel(layerName, stageRoot, Color.white, null, false);
            VNTheme.StretchFull(img.rectTransform);
            img.preserveAspect = false;
            return img;
        }

        private StageCharacterView CreateCharacterSlot(string slotName, Transform parent, float xPos)
        {
            RectTransform rt = VNTheme.CreateRect(slotName, parent);
            rt.anchorMin = new Vector2(0.5f, 0f);
            rt.anchorMax = new Vector2(0.5f, 0f);
            rt.pivot = new Vector2(0.5f, 0f);
            rt.anchoredPosition = new Vector2(xPos, -24f);
            rt.sizeDelta = new Vector2(860f, 900f);

            UnityEngine.UI.Image img = rt.gameObject.AddComponent<UnityEngine.UI.Image>();
            img.preserveAspect = true;
            img.raycastTarget = false;
            img.color = Color.white;

            CanvasGroup cg = rt.gameObject.AddComponent<CanvasGroup>();
            cg.alpha = 0f;
            cg.blocksRaycasts = false;

            return new StageCharacterView
            {
                root = rt,
                image = img,
                group = cg,
                baseX = xPos,
                baseY = -24f,
                displayHeight = 900f,
                visible = false,
                fxMode = SpriteFxMode.Normal
            };
        }

        private void BuildAmbientMotes(Transform parent, int count)
        {
            for (int i = 0; i < count; i++)
            {
                UnityEngine.UI.Image img = VNTheme.CreatePanel($"Mote_{i}", parent, Color.white, VNTheme.SoftCircleSprite, false);
                img.type = UnityEngine.UI.Image.Type.Simple;
                float size = Random.Range(10f, 34f);
                img.rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
                img.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
                img.rectTransform.sizeDelta = new Vector2(size, size);
                img.rectTransform.anchoredPosition = new Vector2(Random.Range(-940f, 940f), Random.Range(-480f, 500f));

                float alpha = Random.Range(0.06f, 0.20f);
                img.color = new Color(1f, 0.88f, 0.62f, alpha);

                motes.Add(new BokehMote
                {
                    rt = img.rectTransform,
                    img = img,
                    velocity = new Vector2(Random.Range(-8f, 12f), Random.Range(10f, 26f)),
                    phase = Random.Range(0f, 6.28f),
                    baseAlpha = alpha
                });
            }
        }

        private void Update()
        {
            float dt = Time.unscaledDeltaTime;

            // Tailored cinematic camera & atmosphere motion per Ending / normal stage
            bgZoomPhase += dt * 0.14f;
            if (cinematicMode == StageCinematicMode.Thriller)
            {
                cinematicPhase += dt;
                float zoom = 1.055f + Mathf.Sin(cinematicPhase * 0.55f) * 0.025f;
                float swayRot = Mathf.Sin(cinematicPhase * 1.25f) * 0.85f;
                float swayX = Mathf.Sin(cinematicPhase * 0.90f) * 16f;
                float swayY = Mathf.Cos(cinematicPhase * 0.65f) * 8f;
                if (bgBack != null && bgBack.sprite != null)
                {
                    bgBack.rectTransform.localScale = new Vector3(zoom, zoom, 1f);
                    bgBack.rectTransform.localRotation = Quaternion.Euler(0f, 0f, swayRot);
                    bgBack.rectTransform.anchoredPosition = new Vector2(swayX, swayY);
                }
                if (vignetteOverlay != null)
                {
                    float pulseV = 0.84f + 0.14f * Mathf.Sin(cinematicPhase * 2.4f);
                    vignetteOverlay.color = new Color(1f, 0.90f, 0.92f, pulseV);
                }
                // Subtle eerie cold lamp flicker (non-strobing)
                flickerCooldown -= dt;
                if (flickerCooldown <= 0f)
                {
                    flickerCooldown = Random.Range(2.2f, 4.2f);
                    if (flashOverlay != null)
                    {
                        StartCoroutine(SubtleLampFlicker());
                    }
                }
            }
            else if (cinematicMode == StageCinematicMode.Celebration)
            {
                cinematicPhase += dt;
                // Smooth celebratory camera zoom-in on graduation photo
                float ease = 1f - Mathf.Exp(-cinematicPhase * 0.22f);
                float zoom = 1.00f + ease * 0.068f + Mathf.Sin(cinematicPhase * 0.35f) * 0.005f;
                if (bgBack != null && bgBack.sprite != null)
                {
                    bgBack.rectTransform.localScale = new Vector3(zoom, zoom, 1f);
                    bgBack.rectTransform.localRotation = Quaternion.identity;
                    bgBack.rectTransform.anchoredPosition = new Vector2(0f, ease * 10f);
                }
            }
            else if (cinematicMode == StageCinematicMode.Romance)
            {
                cinematicPhase += dt;
                // Dreamy slow sunset zoom-in + gentle romantic float on proposal CG
                float ease = 1f - Mathf.Exp(-cinematicPhase * 0.18f);
                float zoom = 1.015f + ease * 0.075f + Mathf.Sin(cinematicPhase * 0.40f) * 0.006f;
                float driftY = ease * 14f + Mathf.Sin(cinematicPhase * 0.55f) * 4f;
                if (bgBack != null && bgBack.sprite != null)
                {
                    bgBack.rectTransform.localScale = new Vector3(zoom, zoom, 1f);
                    bgBack.rectTransform.localRotation = Quaternion.identity;
                    bgBack.rectTransform.anchoredPosition = new Vector2(Mathf.Sin(cinematicPhase * 0.28f) * 8f, driftY);
                }
            }
            else if (bgBack != null && bgBack.sprite != null)
            {
                float zoom = 1.022f + Mathf.Sin(bgZoomPhase) * 0.012f;
                bgBack.rectTransform.localScale = new Vector3(zoom, zoom, 1f);
                bgBack.rectTransform.localRotation = Quaternion.identity;
                bgBack.rectTransform.anchoredPosition = Vector2.zero;
            }

            // Update drifting bokeh motes (tuned per Ending mood!)
            Color moteTint;
            float moteBoost = 1.0f;
            if (cinematicMode == StageCinematicMode.Celebration)
            {
                moteTint = new Color(1.0f, 0.90f, 0.52f, 1f); // Warm golden graduation sparkle
                moteBoost = 1.65f;
            }
            else if (cinematicMode == StageCinematicMode.Romance)
            {
                moteTint = new Color(1.0f, 0.72f, 0.96f, 1f); // Dreamy sakura-violet romance glow
                moteBoost = 1.75f;
            }
            else if (horrorMode || cinematicMode == StageCinematicMode.Thriller)
            {
                moteTint = new Color(0.68f, 0.80f, 0.95f, 1f); // Cold dusty pale motes
                moteBoost = 0.65f;
            }
            else
            {
                moteTint = new Color(1f, 0.78f, 0.96f, 1f);
            }

            for (int i = 0; i < motes.Count; i++)
            {
                BokehMote m = motes[i];
                Vector2 pos = m.rt.anchoredPosition + m.velocity * dt;
                pos.x += Mathf.Sin(Time.unscaledTime * 0.7f + m.phase) * 5f * dt;
                if (pos.y > 570f) pos.y = -560f;
                if (pos.x > 990f) pos.x = -990f;
                if (pos.x < -990f) pos.x = 990f;
                m.rt.anchoredPosition = pos;

                float pulse = 0.65f + 0.35f * Mathf.Sin(Time.unscaledTime * 1.4f + m.phase);
                m.img.color = new Color(moteTint.r, moteTint.g, moteTint.b, Mathf.Clamp01(m.baseAlpha * pulse * moteBoost));
            }

            // Smooth character highlight & ghostly animations
            foreach (KeyValuePair<StageSlot, StageCharacterView> kv in slotViews)
            {
                StageCharacterView v = kv.Value;
                if (!v.visible) continue;

                if (v.fxMode == SpriteFxMode.GhostFar)
                {
                    v.floatPhase += dt * 1.6f;
                    float yOff = 230f + Mathf.Sin(v.floatPhase) * 10f;
                    v.root.anchoredPosition = new Vector2(v.baseX + 25f, yOff);
                    v.root.localScale = Vector3.one * 0.42f;
                    v.image.color = new Color(0.92f, 0.96f, 1f, 0.76f);
                }
                else if (v.fxMode == SpriteFxMode.GhostFloat)
                {
                    v.floatPhase += dt * 2.2f;
                    float yOff = 55f + Mathf.Sin(v.floatPhase) * 20f;
                    v.root.anchoredPosition = new Vector2(v.baseX, yOff);
                    v.root.localScale = Vector3.one * 1.04f;
                    v.image.color = new Color(0.96f, 0.98f, 1f, 0.94f);
                }
                else
                {
                    float targetY = v.isSpeaking ? v.baseY + 8f : v.baseY;
                    float targetScale = v.isSpeaking ? 1.022f : 0.992f;
                    Color targetTint = v.isSpeaking ? Color.white : new Color(0.72f, 0.74f, 0.80f, 1f);

                    Vector2 curPos = v.root.anchoredPosition;
                    v.root.anchoredPosition = Vector2.Lerp(curPos, new Vector2(v.baseX, targetY), dt * 10f);
                    v.root.localScale = Vector3.Lerp(v.root.localScale, Vector3.one * targetScale, dt * 10f);
                    v.image.color = Color.Lerp(v.image.color, targetTint, dt * 10f);
                }
            }
        }

        public void SetHorrorAtmosphere(bool enabled)
        {
            horrorMode = enabled;
            if (vignetteOverlay != null && cinematicMode != StageCinematicMode.Thriller)
            {
                vignetteOverlay.color = enabled ? new Color(1f, 1f, 1f, 0.92f) : new Color(1f, 1f, 1f, 0.25f);
            }
        }

        public void SetCinematicMode(StageCinematicMode mode)
        {
            cinematicMode = mode;
            cinematicPhase = 0f;
            flickerCooldown = 1.6f;

            if (mode == StageCinematicMode.Thriller)
            {
                horrorMode = true;
            }
            else if (mode == StageCinematicMode.Celebration || mode == StageCinematicMode.Romance)
            {
                horrorMode = false;
                if (vignetteOverlay != null)
                {
                    vignetteOverlay.color = new Color(1f, 0.96f, 0.98f, 0.14f);
                }
            }
            else
            {
                if (bgBack != null)
                {
                    bgBack.rectTransform.localRotation = Quaternion.identity;
                    bgBack.rectTransform.anchoredPosition = Vector2.zero;
                }
                if (vignetteOverlay != null)
                {
                    vignetteOverlay.color = horrorMode ? new Color(1f, 1f, 1f, 0.92f) : new Color(1f, 1f, 1f, 0.25f);
                }
            }
        }

        public void SetThrillerEffect(bool enabled)
        {
            SetCinematicMode(enabled ? StageCinematicMode.Thriller : StageCinematicMode.None);
        }

        private IEnumerator SubtleLampFlicker()
        {
            if (flashOverlay == null) yield break;
            Color flickerDark = new Color(0.0f, 0.02f, 0.04f, 0.24f);
            flashOverlay.color = flickerDark;
            yield return new WaitForSecondsRealtime(0.07f);
            flashOverlay.color = new Color(0f, 0f, 0f, 0f);
            yield return new WaitForSecondsRealtime(0.09f);
            if (cinematicMode == StageCinematicMode.Thriller)
            {
                flashOverlay.color = new Color(0.0f, 0.02f, 0.04f, 0.16f);
                yield return new WaitForSecondsRealtime(0.06f);
                flashOverlay.color = new Color(0f, 0f, 0f, 0f);
            }
        }

        public StageSnapshot CaptureSnapshot()
        {
            StageSnapshot snap = new StageSnapshot
            {
                bgKey = currentBgKey,
                isSplash = currentBgIsSplash,
                propKey = currentPropKey,
                horrorMode = horrorMode,
                cinematicMode = cinematicMode
            };

            foreach (KeyValuePair<StageSlot, StageCharacterView> kv in slotViews)
            {
                StageCharacterView v = kv.Value;
                snap.slots.Add(new StageSlotSnapshot
                {
                    slot = kv.Key,
                    visible = v.visible,
                    spriteKey = v.currentKey,
                    ownerId = v.ownerId,
                    fxMode = v.fxMode
                });
            }
            return snap;
        }

        public void RestoreSnapshotImmediate(StageSnapshot snap)
        {
            if (snap == null) return;

            if (bgFadeRoutine != null)
            {
                StopCoroutine(bgFadeRoutine);
                bgFadeRoutine = null;
            }

            currentBgKey = string.IsNullOrEmpty(snap.bgKey) ? "black" : snap.bgKey;
            currentBgIsSplash = snap.isSplash;

            if (currentBgKey == "black")
            {
                bgBack.sprite = null;
                bgBack.color = new Color(1f, 1f, 1f, 0f);
                bgFront.color = new Color(1f, 1f, 1f, 0f);
            }
            else
            {
                Sprite targetSpr = currentBgIsSplash
                    ? VNAssetRegistry.LoadSplashArt(currentBgKey)
                    : VNAssetRegistry.LoadBackground(currentBgKey);
                if (targetSpr != null)
                {
                    ApplyAspectCover(bgBack, targetSpr);
                    bgBack.sprite = targetSpr;
                    bgBack.color = Color.white;
                    bgFront.color = new Color(1f, 1f, 1f, 0f);
                }
            }

            SetCinematicMode(snap.cinematicMode);
            SetHorrorAtmosphere(snap.horrorMode);

            if (propFadeRoutine != null)
            {
                StopCoroutine(propFadeRoutine);
                propFadeRoutine = null;
            }
            currentPropKey = snap.propKey ?? "";
            if (!string.IsNullOrEmpty(currentPropKey) && VNAssetRegistry.TryGetCharacterSprite(currentPropKey, out Sprite propSpr, out float propH))
            {
                float aspect = propSpr.rect.width / Mathf.Max(1f, propSpr.rect.height);
                propImage.sprite = propSpr;
                propImage.rectTransform.sizeDelta = new Vector2(propH * aspect, propH);
                propGroup.alpha = 1f;
            }
            else if (propGroup != null)
            {
                propGroup.alpha = 0f;
            }

            if (snap.slots != null)
            {
                for (int i = 0; i < snap.slots.Count; i++)
                {
                    StageSlotSnapshot ss = snap.slots[i];
                    if (!slotViews.TryGetValue(ss.slot, out StageCharacterView view)) continue;
                    if (view.fadeRoutine != null)
                    {
                        StopCoroutine(view.fadeRoutine);
                        view.fadeRoutine = null;
                    }

                    if (ss.visible && !string.IsNullOrEmpty(ss.spriteKey) &&
                        VNAssetRegistry.TryGetCharacterSprite(ss.spriteKey, out Sprite charSpr, out float charH))
                    {
                        float aspect = charSpr.rect.width / Mathf.Max(1f, charSpr.rect.height);
                        view.displayHeight = charH;
                        view.root.sizeDelta = new Vector2(charH * aspect, charH);
                        view.image.sprite = charSpr;
                        view.currentKey = ss.spriteKey;
                        view.ownerId = ss.ownerId;
                        view.fxMode = ss.fxMode;
                        view.visible = true;
                        view.isSpeaking = true;
                        view.group.alpha = 1f;
                    }
                    else
                    {
                        view.visible = false;
                        view.currentKey = "";
                        view.ownerId = CharacterId.Narrator;
                        view.group.alpha = 0f;
                    }
                }
            }
        }

        public void SetBackground(string bgKey, float duration = 0.45f, bool clearCharacters = true)
        {
            currentBgKey = string.IsNullOrEmpty(bgKey) ? "black" : bgKey;
            currentBgIsSplash = false;
            HideProp(0.15f);
            if (clearCharacters)
            {
                HideAllCharacters(0.2f);
            }

            if (currentBgKey == "black")
            {
                if (bgFadeRoutine != null) StopCoroutine(bgFadeRoutine);
                bgFadeRoutine = StartCoroutine(FadeBgToBlack(duration));
                return;
            }

            Sprite nextSprite = VNAssetRegistry.LoadBackground(currentBgKey);
            if (nextSprite == null) return;

            if (bgFadeRoutine != null) StopCoroutine(bgFadeRoutine);
            bgFadeRoutine = StartCoroutine(CrossfadeBackground(nextSprite, duration));
        }

        public void SetSplashArt(string splashKey, float duration = 0.6f)
        {
            currentBgKey = splashKey ?? "black";
            currentBgIsSplash = true;
            HideProp(0.15f);
            HideAllCharacters(0.2f);
            Sprite splashSprite = VNAssetRegistry.LoadSplashArt(splashKey);
            if (splashSprite == null) return;

            if (bgFadeRoutine != null) StopCoroutine(bgFadeRoutine);
            bgFadeRoutine = StartCoroutine(CrossfadeBackground(splashSprite, duration));
        }

        public void ShowProp(string propKey, float fadeDuration = 0.35f)
        {
            if (propImage == null || propGroup == null) return;
            if (!VNAssetRegistry.TryGetCharacterSprite(propKey, out Sprite spr, out float height)) return;

            currentPropKey = propKey;
            float aspect = spr.rect.width / Mathf.Max(1f, spr.rect.height);
            propImage.sprite = spr;
            propImage.rectTransform.sizeDelta = new Vector2(height * aspect, height);
            if (propFadeRoutine != null) StopCoroutine(propFadeRoutine);
            propFadeRoutine = StartCoroutine(FadeCanvasGroup(propGroup, propGroup.alpha, 1f, fadeDuration));
        }

        public void HideProp(float fadeDuration = 0.25f)
        {
            currentPropKey = "";
            if (propGroup == null || propGroup.alpha <= 0.01f) return;
            if (propFadeRoutine != null) StopCoroutine(propFadeRoutine);
            propFadeRoutine = StartCoroutine(FadeCanvasGroup(propGroup, propGroup.alpha, 0f, fadeDuration));
        }

        private IEnumerator CrossfadeBackground(Sprite nextSprite, float duration)
        {
            ApplyAspectCover(bgFront, nextSprite);
            bgFront.sprite = nextSprite;
            bgFront.color = new Color(1f, 1f, 1f, 0f);

            float elapsed = 0f;
            float dur = Mathf.Max(0.05f, duration);
            while (elapsed < dur)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.SmoothStep(0f, 1f, elapsed / dur);
                bgFront.color = new Color(1f, 1f, 1f, t);
                yield return null;
            }

            ApplyAspectCover(bgBack, nextSprite);
            bgBack.sprite = nextSprite;
            bgBack.color = Color.white;
            bgFront.color = new Color(1f, 1f, 1f, 0f);
            bgFadeRoutine = null;
        }

        private IEnumerator FadeBgToBlack(float duration)
        {
            float startA = bgBack.color.a;
            float elapsed = 0f;
            float dur = Mathf.Max(0.05f, duration);
            while (elapsed < dur)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(elapsed / dur);
                bgBack.color = new Color(1f, 1f, 1f, Mathf.Lerp(startA, 0f, t));
                yield return null;
            }
            bgBack.sprite = null;
            bgBack.color = new Color(1f, 1f, 1f, 0f);
            bgFront.color = new Color(1f, 1f, 1f, 0f);
            bgFadeRoutine = null;
        }

        private void ApplyAspectCover(UnityEngine.UI.Image img, Sprite spr)
        {
            if (spr == null) return;
            float targetRatio = 1920f / 1080f;
            float sprRatio = spr.rect.width / Mathf.Max(1f, spr.rect.height);

            RectTransform rt = img.rectTransform;
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = Vector2.zero;

            if (sprRatio >= targetRatio)
            {
                float h = 1080f;
                float w = h * sprRatio;
                rt.sizeDelta = new Vector2(w, h);
            }
            else
            {
                float w = 1920f;
                float h = w / sprRatio;
                rt.sizeDelta = new Vector2(w, h);
            }
        }

        public void ShowCharacter(
            string spriteKey,
            StageSlot slot,
            CharacterId ownerId,
            float fadeDuration = 0.28f,
            SpriteFxMode fxMode = SpriteFxMode.Normal)
        {
            if (!VNAssetRegistry.TryGetCharacterSprite(spriteKey, out Sprite spr, out float height)) return;

            // Pastikan karakter yang sama tidak tampil ganda di slot lain saat berpindah posisi
            foreach (KeyValuePair<StageSlot, StageCharacterView> kv in slotViews)
            {
                if (kv.Key != slot && kv.Value.visible && kv.Value.ownerId == ownerId)
                {
                    HideCharacter(kv.Key, 0.15f);
                }
            }

            StageCharacterView view = slotViews[slot];
            bool wasVisible = view.visible && view.ownerId == ownerId;

            float aspect = spr.rect.width / Mathf.Max(1f, spr.rect.height);
            view.displayHeight = height;
            view.root.sizeDelta = new Vector2(height * aspect, height);
            view.image.sprite = spr;
            view.currentKey = spriteKey;
            view.ownerId = ownerId;
            view.fxMode = fxMode;
            view.visible = true;
            view.isSpeaking = true;

            if (view.fadeRoutine != null) StopCoroutine(view.fadeRoutine);
            if (!wasVisible)
            {
                view.root.anchoredPosition = new Vector2(view.baseX, view.baseY - 18f);
                view.fadeRoutine = StartCoroutine(FadeCanvasGroup(view.group, 0f, 1f, fadeDuration));
            }
            else
            {
                view.group.alpha = 1f;
            }
        }

        public void HideCharacter(StageSlot slot, float fadeDuration = 0.22f)
        {
            StageCharacterView view = slotViews[slot];
            if (!view.visible) return;
            view.visible = false;
            view.ownerId = CharacterId.Narrator;
            if (view.fadeRoutine != null) StopCoroutine(view.fadeRoutine);
            view.fadeRoutine = StartCoroutine(FadeCanvasGroup(view.group, view.group.alpha, 0f, fadeDuration));
        }

        public void HideAllCharacters(float fadeDuration = 0.2f)
        {
            HideCharacter(StageSlot.Left, fadeDuration);
            HideCharacter(StageSlot.Center, fadeDuration);
            HideCharacter(StageSlot.Right, fadeDuration);
        }

        public void HighlightSpeaker(CharacterId speaker)
        {
            bool anySpecific = speaker != CharacterId.Narrator && speaker != CharacterId.System && speaker != CharacterId.Customer;
            foreach (KeyValuePair<StageSlot, StageCharacterView> kv in slotViews)
            {
                StageCharacterView v = kv.Value;
                if (!v.visible) continue;
                v.isSpeaking = !anySpecific || v.ownerId == speaker;
            }
        }

        public IEnumerator FlashColor(Color color, float inTime = 0.08f, float holdTime = 0.05f, float outTime = 0.30f)
        {
            float elapsed = 0f;
            while (elapsed < inTime)
            {
                elapsed += Time.unscaledDeltaTime;
                flashOverlay.color = new Color(color.r, color.g, color.b, Mathf.Lerp(0f, color.a, elapsed / inTime));
                yield return null;
            }
            flashOverlay.color = color;
            yield return new WaitForSecondsRealtime(holdTime);

            elapsed = 0f;
            while (elapsed < outTime)
            {
                elapsed += Time.unscaledDeltaTime;
                flashOverlay.color = new Color(color.r, color.g, color.b, Mathf.Lerp(color.a, 0f, elapsed / outTime));
                yield return null;
            }
            flashOverlay.color = new Color(color.r, color.g, color.b, 0f);
        }

        public void TriggerShake(float intensity = 18f, float duration = 0.38f)
        {
            if (shakeRoutine != null) StopCoroutine(shakeRoutine);
            shakeRoutine = StartCoroutine(ShakeCoroutine(intensity, duration));
        }

        private IEnumerator ShakeCoroutine(float intensity, float duration)
        {
            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float damp = 1f - (elapsed / duration);
                float ox = Random.Range(-intensity, intensity) * damp;
                float oy = Random.Range(-intensity * 0.6f, intensity * 0.6f) * damp;
                stageRoot.anchoredPosition = new Vector2(ox, oy);
                yield return null;
            }
            stageRoot.anchoredPosition = Vector2.zero;
            shakeRoutine = null;
        }

        public IEnumerator FadeBlack(bool toBlack, float duration = 0.45f)
        {
            float from = blackCurtain.color.a;
            float to = toBlack ? 1f : 0f;
            float elapsed = 0f;
            float dur = Mathf.Max(0.05f, duration);
            while (elapsed < dur)
            {
                elapsed += Time.unscaledDeltaTime;
                blackCurtain.color = new Color(0f, 0f, 0f, Mathf.Lerp(from, to, elapsed / dur));
                yield return null;
            }
            blackCurtain.color = new Color(0f, 0f, 0f, to);
        }

        private IEnumerator FadeCanvasGroup(CanvasGroup cg, float from, float to, float duration)
        {
            float elapsed = 0f;
            float dur = Mathf.Max(0.02f, duration);
            while (elapsed < dur)
            {
                elapsed += Time.unscaledDeltaTime;
                cg.alpha = Mathf.Lerp(from, to, elapsed / dur);
                yield return null;
            }
            cg.alpha = to;
        }
    }
}
