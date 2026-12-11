using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BojongsoangStory
{
    public class VNScreensUI : MonoBehaviour
    {
        private VNAudioManager audioManager;
        private GameSettingsData settings;
        private GameState liveState;
        private VNDialogueUI dialogueUI;

        // Top HUD
        private GameObject hudRoot;
        private UnityEngine.UI.Image hudBadgeBg;
        private UnityEngine.UI.Text hudDayText;
        private UnityEngine.UI.Text hudSlotText;
        private UnityEngine.UI.Image hudMoneyIcon;
        private UnityEngine.UI.Text hudMoneyVal;
        private UnityEngine.UI.Text hudMoneyHint;
        private UnityEngine.UI.Text hudThesisVal;
        private UnityEngine.UI.Image hudThesisFill;
        private UnityEngine.UI.Image hudLoveIcon;
        private UnityEngine.UI.Text hudLoveVal;
        private UnityEngine.UI.Image hudLoveFill;
        private float shownThesisFill = 0.1f;
        private float shownLoveFill = 0.4f;

        // Toast
        private CanvasGroup toastGroup;
        private RectTransform toastRect;
        private UnityEngine.UI.Image toastAccent;
        private UnityEngine.UI.Text toastText;
        private Coroutine toastRoutine;

        // Day Banner
        private CanvasGroup bannerGroup;
        private UnityEngine.UI.Text bannerTitle;
        private UnityEngine.UI.Text bannerSub;

        // Main Menu
        private GameObject mainMenuRoot;
        private UnityEngine.UI.Image mainMenuBg;

        // Activity Selector
        private GameObject activityRoot;
        private UnityEngine.UI.Text activityHeader;
        private RectTransform activityGrid;

        // Ending Summary
        private GameObject endingRoot;
        private UnityEngine.UI.Text endingBadge;
        private UnityEngine.UI.Text endingTitle;
        private UnityEngine.UI.Text endingDesc;
        private UnityEngine.UI.Text endMoneyVal;
        private UnityEngine.UI.Text endMoneySub;
        private UnityEngine.UI.Text endThesisVal;
        private UnityEngine.UI.Text endThesisSub;
        private UnityEngine.UI.Text endLoveVal;
        private UnityEngine.UI.Text endLoveSub;

        // Modals
        private GameObject targetModalRoot;
        private UnityEngine.UI.Text targetLiveBody;

        private GameObject backlogModalRoot;
        private RectTransform backlogContent;
        private UnityEngine.UI.ScrollRect backlogScroll;

        private GameObject saveLoadModalRoot;
        private UnityEngine.UI.Text saveLoadTitle;
        private RectTransform saveLoadGrid;
        private bool isSaveMode;

        private GameObject settingsModalRoot;
        private UnityEngine.UI.Slider bgmSlider;
        private UnityEngine.UI.Slider sfxSlider;
        private UnityEngine.UI.Slider speedSlider;
        private UnityEngine.UI.Slider autoSlider;
        private UnityEngine.UI.Text bgmPctTxt;
        private UnityEngine.UI.Text sfxPctTxt;
        private UnityEngine.UI.Text speedValTxt;
        private UnityEngine.UI.Text autoValTxt;
        private GameObject returnMenuBtnObj;

        private GameObject aboutModalRoot;

        // Callbacks to Bootstrap / StoryRunner
        public Action OnStartNewGame;
        public Action<GameState> OnLoadGameState;
        public Action OnReturnToMainMenu;

        private bool inGameplay;

        public void Initialize(
            Transform parentCanvas,
            VNAudioManager audio,
            GameSettingsData gameSettings,
            GameState state,
            VNDialogueUI dialogue)
        {
            audioManager = audio;
            settings = gameSettings;
            liveState = state;
            dialogueUI = dialogue;

            BuildStatusHud(parentCanvas);
            BuildToast(parentCanvas);
            BuildActivitySelector(parentCanvas);
            BuildDayBanner(parentCanvas);
            BuildEndingSummary(parentCanvas);
            BuildMainMenu(parentCanvas);

            BuildTargetModal(parentCanvas);
            BuildBacklogModal(parentCanvas);
            BuildSaveLoadModal(parentCanvas);
            BuildSettingsModal(parentCanvas);
            BuildAboutModal(parentCanvas);

            SetHudVisible(false);
            ShowMainMenu(true);
        }

        public void BindState(GameState state)
        {
            liveState = state;
            RefreshHudImmediate();
        }

        private void Update()
        {
            if (liveState != null && hudRoot != null && hudRoot.activeSelf)
            {
                float dt = Time.unscaledDeltaTime * 7f;
                shownThesisFill = Mathf.Lerp(shownThesisFill, Mathf.Clamp01(liveState.thesis / 100f), dt);
                shownLoveFill = Mathf.Lerp(shownLoveFill, Mathf.Clamp01(liveState.love / 100f), dt);

                if (hudThesisFill != null)
                {
                    hudThesisFill.rectTransform.anchorMax = new Vector2(shownThesisFill, 1f);
                }
                if (hudLoveFill != null)
                {
                    hudLoveFill.rectTransform.anchorMax = new Vector2(shownLoveFill, 1f);
                }
            }
        }

        private void PlayClick()
        {
            if (audioManager != null) audioManager.PlaySfx("click");
        }

        private void UpdateModalBlock()
        {
            bool anyModal =
                (targetModalRoot != null && targetModalRoot.activeSelf) ||
                (backlogModalRoot != null && backlogModalRoot.activeSelf) ||
                (saveLoadModalRoot != null && saveLoadModalRoot.activeSelf) ||
                (settingsModalRoot != null && settingsModalRoot.activeSelf) ||
                (aboutModalRoot != null && aboutModalRoot.activeSelf) ||
                (activityRoot != null && activityRoot.activeSelf) ||
                (endingRoot != null && endingRoot.activeSelf) ||
                (mainMenuRoot != null && mainMenuRoot.activeSelf);

            if (dialogueUI != null) dialogueUI.SetModalBlocking(anyModal);
        }

        // =====================================================================
        // 1. MAIN MENU (Full-bleed art + glass right panel)
        // =====================================================================

        private void BuildMainMenu(Transform parent)
        {
            RectTransform root = VNTheme.CreateRect("MainMenuScreen", parent);
            VNTheme.StretchFull(root);
            mainMenuRoot = root.gameObject;

            mainMenuBg = VNTheme.CreatePanel("MenuBackdrop", root, Color.white, null, true);
            VNTheme.StretchFull(mainMenuBg.rectTransform);
            mainMenuBg.preserveAspect = false;
            Sprite menuSpr = VNAssetRegistry.LoadBackground("main_menu");
            if (menuSpr != null)
            {
                mainMenuBg.sprite = menuSpr;
                UnityEngine.UI.AspectRatioFitter arf = mainMenuBg.gameObject.AddComponent<UnityEngine.UI.AspectRatioFitter>();
                arf.aspectMode = UnityEngine.UI.AspectRatioFitter.AspectMode.EnvelopeParent;
                arf.aspectRatio = menuSpr.rect.width / Mathf.Max(1f, menuSpr.rect.height);
            }

            // Subtle dark ambient vignette
            UnityEngine.UI.Image vig = VNTheme.CreatePanel("MenuVignette", root, new Color(1f, 1f, 1f, 0.55f), VNTheme.VignetteSprite, false);
            vig.type = UnityEngine.UI.Image.Type.Simple;
            VNTheme.StretchFull(vig.rectTransform);

            // Asymmetric frosted glass right sidebar
            UnityEngine.UI.Image panel = VNTheme.CreatePanel("MenuSidebar", root, new Color(0.035f, 0.055f, 0.12f, 0.88f), null, true);
            panel.rectTransform.anchorMin = new Vector2(1f, 0f);
            panel.rectTransform.anchorMax = new Vector2(1f, 1f);
            panel.rectTransform.pivot = new Vector2(1f, 0.5f);
            panel.rectTransform.anchoredPosition = Vector2.zero;
            panel.rectTransform.sizeDelta = new Vector2(680f, 0f);

            // Left gold hairline border on sidebar
            UnityEngine.UI.Image border = VNTheme.CreatePanel("SidebarAccent", panel.transform, VNTheme.BorderGlow, null, false);
            border.rectTransform.anchorMin = new Vector2(0f, 0f);
            border.rectTransform.anchorMax = new Vector2(0f, 1f);
            border.rectTransform.sizeDelta = new Vector2(3f, 0f);

            RectTransform col = VNTheme.CreateRect("MenuColumn", panel.transform);
            VNTheme.StretchFull(col, 64f, 64f, 64f, 64f);

            UnityEngine.UI.VerticalLayoutGroup vlg = col.gameObject.AddComponent<UnityEngine.UI.VerticalLayoutGroup>();
            vlg.spacing = 14f;
            vlg.childAlignment = TextAnchor.MiddleLeft;
            vlg.childControlWidth = true;
            vlg.childControlHeight = false;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            CreateTitleText(col, "MBC LABORATORY WORKSHOP 2026 • GAME TECH", 18, VNTheme.AccentAmber, true, 30f);
            CreateTitleText(col, "BOJONGSOANG", 66, VNTheme.TextPrimary, true, 78f);
            CreateTitleText(col, "STORY", 56, VNTheme.AccentGoldSoft, true, 68f);

            UnityEngine.UI.Image divider = VNTheme.CreatePanel("TitleRule", col, VNTheme.AccentAmber, null, false);
            divider.rectTransform.sizeDelta = new Vector2(180f, 4f);
            UnityEngine.UI.LayoutElement divLe = divider.gameObject.AddComponent<UnityEngine.UI.LayoutElement>();
            divLe.preferredHeight = 4f;

            CreateTitleText(col, "7 Hari  •  Skripsi  •  Kerja Paruh Waktu  •  Cinta", 22, VNTheme.TextSecondary, false, 36f);
            AddSpacer(col, 24f);

            AddMenuButton(col, "Mulai Permainan", VNTheme.AccentAmberDeep, VNTheme.AccentAmber, Color.white, 70f, () =>
            {
                PlayClick();
                inGameplay = true;
                ShowMainMenu(false);
                OnStartNewGame?.Invoke();
            });

            AddMenuButton(col, "Muat Permainan (Load)", VNTheme.SurfaceCard, VNTheme.SurfaceCardHover, VNTheme.TextPrimary, 60f, () =>
            {
                PlayClick();
                OpenSaveLoadModal(false);
            });

            AddMenuButton(col, "Pengaturan (Settings)", VNTheme.SurfaceCard, VNTheme.SurfaceCardHover, VNTheme.TextPrimary, 60f, () =>
            {
                PlayClick();
                OpenSettingsModal();
            });

            AddMenuButton(col, "Tentang Game (About)", VNTheme.SurfaceCard, VNTheme.SurfaceCardHover, VNTheme.TextPrimary, 60f, () =>
            {
                PlayClick();
                OpenAboutModal();
            });

            AddMenuButton(col, "Keluar", new Color(0.16f, 0.09f, 0.14f, 0.9f), new Color(0.45f, 0.14f, 0.18f, 0.96f), VNTheme.TextPrimary, 60f, () =>
            {
                PlayClick();
#if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
#else
                Application.Quit();
#endif
            });

            AddSpacer(col, 22f);
            CreateTitleText(col, $"v{GameConfig.Version}  •  2D Visual Novel  •  Unity Edition", 18, VNTheme.TextMuted, false, 28f);
        }

        private void CreateTitleText(Transform parent, string text, int size, Color color, bool bold, float height)
        {
            UnityEngine.UI.Text t = VNTheme.CreateText("Txt", parent, text, size, color, TextAnchor.MiddleLeft, bold, true);
            t.rectTransform.sizeDelta = new Vector2(0f, height);
            UnityEngine.UI.LayoutElement le = t.gameObject.AddComponent<UnityEngine.UI.LayoutElement>();
            le.preferredHeight = height;
        }

        private void AddSpacer(Transform parent, float h)
        {
            RectTransform sp = VNTheme.CreateRect("Spacer", parent);
            sp.sizeDelta = new Vector2(0f, h);
            UnityEngine.UI.LayoutElement le = sp.gameObject.AddComponent<UnityEngine.UI.LayoutElement>();
            le.preferredHeight = h;
        }

        private void AddMenuButton(Transform parent, string label, Color bg, Color hover, Color txtColor, float height, Action onClick)
        {
            UnityEngine.UI.Button btn = VNTheme.CreateStyledButton(
                "MenuBtn_" + label,
                parent,
                label,
                26,
                bg,
                hover,
                txtColor,
                onClick,
                VNTheme.RoundedCardSprite,
                TextAnchor.MiddleLeft,
                true
            );
            RectTransform rt = btn.GetComponent<RectTransform>();
            rt.sizeDelta = new Vector2(0f, height);
            UnityEngine.UI.LayoutElement le = btn.gameObject.AddComponent<UnityEngine.UI.LayoutElement>();
            le.preferredHeight = height;
        }

        public void ShowMainMenu(bool show)
        {
            if (mainMenuRoot != null) mainMenuRoot.SetActive(show);
            if (show)
            {
                inGameplay = false;
                SetHudVisible(false);
                if (endingRoot != null) endingRoot.SetActive(false);
                if (activityRoot != null) activityRoot.SetActive(false);
                if (dialogueUI != null)
                {
                    dialogueUI.SetDialogueVisible(false);
                    dialogueUI.ClosePhoneImmediate();
                }
                if (audioManager != null) audioManager.PlayBgm("main_menu", 1.2f);
            }
            UpdateModalBlock();
        }

        // =====================================================================
        // 2. TOP STATUS HUD (Floating Frosted Glass Bar)
        // =====================================================================

        private void BuildStatusHud(Transform parent)
        {
            UnityEngine.UI.Image bar = VNTheme.CreatePanel("StatusHUD", parent, VNTheme.SurfaceGlass, VNTheme.BorderedGlassSprite, true);
            hudRoot = bar.gameObject;
            bar.rectTransform.anchorMin = new Vector2(0.5f, 1f);
            bar.rectTransform.anchorMax = new Vector2(0.5f, 1f);
            bar.rectTransform.pivot = new Vector2(0.5f, 1f);
            bar.rectTransform.anchoredPosition = new Vector2(0f, -20f);
            bar.rectTransform.sizeDelta = new Vector2(1840f, 94f);

            UnityEngine.UI.Shadow sh = bar.gameObject.AddComponent<UnityEngine.UI.Shadow>();
            sh.effectColor = new Color(0f, 0f, 0f, 0.42f);
            sh.effectDistance = new Vector2(0f, -4f);

            UnityEngine.UI.HorizontalLayoutGroup hlg = bar.gameObject.AddComponent<UnityEngine.UI.HorizontalLayoutGroup>();
            hlg.padding = new RectOffset(22, 22, 12, 12);
            hlg.spacing = 28f;
            hlg.childAlignment = TextAnchor.MiddleLeft;
            hlg.childControlWidth = false;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = false;
            hlg.childForceExpandHeight = true;

            // Day & Time-Slot Pill Badge
            hudBadgeBg = VNTheme.CreatePanel("DayBadge", bar.transform, VNTheme.AccentAmberDeep, VNTheme.RoundedCardSprite, false);
            hudBadgeBg.rectTransform.sizeDelta = new Vector2(265f, 70f);
            hudDayText = VNTheme.CreateText("DayTxt", hudBadgeBg.transform, "DAY 1 / 7", 22, Color.white, TextAnchor.UpperLeft, true, true);
            VNTheme.StretchFull(hudDayText.rectTransform, 18f, 34f, 12f, 8f);
            hudSlotText = VNTheme.CreateText("SlotTxt", hudBadgeBg.transform, "Slot 1 • Pagi–Siang", 16, new Color(1f, 0.95f, 0.80f, 1f), TextAnchor.LowerLeft, false, false);
            VNTheme.StretchFull(hudSlotText.rectTransform, 18f, 8f, 12f, 34f);

            // Money Block (dengan icon_uang.png dari gui/icon hud/)
            RectTransform moneyBox = VNTheme.CreateRect("MoneyBlock", bar.transform);
            moneyBox.sizeDelta = new Vector2(360f, 70f);
            hudMoneyIcon = VNTheme.CreatePanel("MoneyIcon", moneyBox, Color.white, null, false);
            hudMoneyIcon.preserveAspect = true;
            hudMoneyIcon.rectTransform.anchorMin = new Vector2(0f, 0.5f);
            hudMoneyIcon.rectTransform.anchorMax = new Vector2(0f, 0.5f);
            hudMoneyIcon.rectTransform.pivot = new Vector2(0f, 0.5f);
            hudMoneyIcon.rectTransform.anchoredPosition = new Vector2(0f, 0f);
            hudMoneyIcon.rectTransform.sizeDelta = new Vector2(72f, 34f);
            Sprite moneySpr = VNAssetRegistry.LoadHudIcon("uang");
            if (moneySpr != null) hudMoneyIcon.sprite = moneySpr;

            UnityEngine.UI.Text mCap = VNTheme.CreateText("Cap", moneyBox, "UANG", 15, VNTheme.TextMuted, TextAnchor.UpperLeft, true, false);
            VNTheme.StretchFull(mCap.rectTransform, 84f, 44f, 180f, 2f);
            hudMoneyHint = VNTheme.CreateText("Hint", moneyBox, "Target: Rp400k", 15, VNTheme.TextMuted, TextAnchor.UpperRight, true, false);
            VNTheme.StretchFull(hudMoneyHint.rectTransform, 145f, 44f, 0f, 2f);
            hudMoneyVal = VNTheme.CreateText("Val", moneyBox, "Rp200.000", 29, VNTheme.AccentAmber, TextAnchor.LowerLeft, true, true);
            VNTheme.StretchFull(hudMoneyVal.rectTransform, 84f, 2f, 0f, 24f);

            // Thesis Progress Block + Smooth Bar
            CreateHudBarBlock(bar.transform, "PROGRES SKRIPSI", 355f, VNTheme.AccentSky, out hudThesisVal, out hudThesisFill);

            // Love Meter Block (dengan 6 state ikon hati terbaru dari gui/icon hud/)
            RectTransform loveGroup = VNTheme.CreateRect("LoveGroup", bar.transform);
            loveGroup.sizeDelta = new Vector2(410f, 70f);

            hudLoveIcon = VNTheme.CreatePanel("LoveHeartIcon", loveGroup, Color.white, null, false);
            hudLoveIcon.preserveAspect = true;
            hudLoveIcon.rectTransform.anchorMin = new Vector2(0f, 0.5f);
            hudLoveIcon.rectTransform.anchorMax = new Vector2(0f, 0.5f);
            hudLoveIcon.rectTransform.pivot = new Vector2(0f, 0.5f);
            hudLoveIcon.rectTransform.anchoredPosition = new Vector2(0f, 0f);
            hudLoveIcon.rectTransform.sizeDelta = new Vector2(64f, 64f);
            Sprite initHeart = VNAssetRegistry.GetLoveHudIcon(GameConfig.StartLove);
            if (initHeart != null) hudLoveIcon.sprite = initHeart;

            RectTransform loveRight = VNTheme.CreateRect("LoveBarArea", loveGroup);
            VNTheme.StretchFull(loveRight, 76f, 0f, 0f, 0f);
            UnityEngine.UI.Text lCap = VNTheme.CreateText("Cap", loveRight, "LOVE METER ALYA", 15, VNTheme.TextMuted, TextAnchor.UpperLeft, true, false);
            VNTheme.StretchFull(lCap.rectTransform, 0f, 42f, 80f, 4f);
            hudLoveVal = VNTheme.CreateText("Val", loveRight, "40%", 21, VNTheme.AccentRose, TextAnchor.UpperRight, true, true);
            VNTheme.StretchFull(hudLoveVal.rectTransform, 140f, 40f, 0f, 2f);
            UnityEngine.UI.Image lTrack = VNTheme.CreatePanel("Track", loveRight, new Color(0.16f, 0.22f, 0.34f, 0.95f), VNTheme.RoundedPillSprite, false);
            lTrack.rectTransform.anchorMin = new Vector2(0f, 0f);
            lTrack.rectTransform.anchorMax = new Vector2(1f, 0f);
            lTrack.rectTransform.pivot = new Vector2(0.5f, 0f);
            lTrack.rectTransform.anchoredPosition = new Vector2(0f, 10f);
            lTrack.rectTransform.sizeDelta = new Vector2(0f, 18f);
            hudLoveFill = VNTheme.CreatePanel("Fill", lTrack.transform, VNTheme.AccentRose, VNTheme.RoundedPillSprite, false);
            hudLoveFill.rectTransform.anchorMin = new Vector2(0f, 0f);
            hudLoveFill.rectTransform.anchorMax = new Vector2(0.4f, 1f);
            hudLoveFill.rectTransform.offsetMin = Vector2.zero;
            hudLoveFill.rectTransform.offsetMax = Vector2.zero;

            // Target & Info Button
            UnityEngine.UI.Button infoBtn = VNTheme.CreateStyledButton(
                "TargetInfoBtn",
                bar.transform,
                "Target & Info",
                20,
                VNTheme.SurfaceCard,
                VNTheme.SurfaceCardHover,
                VNTheme.TextPrimary,
                () => { PlayClick(); OpenTargetModal(); },
                VNTheme.RoundedPillSprite
            );
            infoBtn.GetComponent<RectTransform>().sizeDelta = new Vector2(210f, 54f);
        }

        private void CreateHudBarBlock(Transform parent, string caption, float width, Color fillColor, out UnityEngine.UI.Text valTxt, out UnityEngine.UI.Image fillImg)
        {
            RectTransform block = VNTheme.CreateRect("Bar_" + caption, parent);
            block.sizeDelta = new Vector2(width, 70f);

            UnityEngine.UI.Text cap = VNTheme.CreateText("Cap", block, caption, 15, VNTheme.TextMuted, TextAnchor.UpperLeft, true, false);
            VNTheme.StretchFull(cap.rectTransform, 0f, 42f, 90f, 4f);

            valTxt = VNTheme.CreateText("Val", block, "0%", 21, fillColor, TextAnchor.UpperRight, true, true);
            VNTheme.StretchFull(valTxt.rectTransform, 140f, 40f, 0f, 2f);

            UnityEngine.UI.Image track = VNTheme.CreatePanel("Track", block, new Color(0.16f, 0.22f, 0.34f, 0.95f), VNTheme.RoundedPillSprite, false);
            track.rectTransform.anchorMin = new Vector2(0f, 0f);
            track.rectTransform.anchorMax = new Vector2(1f, 0f);
            track.rectTransform.pivot = new Vector2(0.5f, 0f);
            track.rectTransform.anchoredPosition = new Vector2(0f, 10f);
            track.rectTransform.sizeDelta = new Vector2(0f, 18f);

            fillImg = VNTheme.CreatePanel("Fill", track.transform, fillColor, VNTheme.RoundedPillSprite, false);
            fillImg.rectTransform.anchorMin = new Vector2(0f, 0f);
            fillImg.rectTransform.anchorMax = new Vector2(0.1f, 1f);
            fillImg.rectTransform.offsetMin = Vector2.zero;
            fillImg.rectTransform.offsetMax = Vector2.zero;
        }

        public void SetHudVisible(bool visible)
        {
            if (hudRoot != null) hudRoot.SetActive(visible);
            if (visible) RefreshHudImmediate();
        }

        public void RefreshHudImmediate()
        {
            if (liveState == null || hudDayText == null) return;

            hudDayText.text = $"DAY {liveState.day} / 7";
            hudSlotText.text = GameState.GetSlotName(liveState.currentSlot);
            hudBadgeBg.color = liveState.currentSlot == 1 ? VNTheme.AccentAmberDeep : new Color(0.31f, 0.27f, 0.65f, 1f);

            bool moneyOk = liveState.money >= GameConfig.TargetMoney;
            hudMoneyVal.text = GameState.FormatRupiah(liveState.money);
            hudMoneyVal.color = moneyOk ? VNTheme.AccentEmerald : VNTheme.AccentGoldSoft;
            hudMoneyHint.text = moneyOk ? "✓ Target Tercapai!" : "Target: Rp400.000";
            hudMoneyHint.color = moneyOk ? VNTheme.AccentEmerald : VNTheme.TextMuted;

            bool thesisOk = liveState.thesis >= GameConfig.TargetThesis;
            hudThesisVal.text = $"{liveState.thesis}%";
            hudThesisVal.color = thesisOk ? VNTheme.AccentEmerald : VNTheme.AccentSky;
            hudThesisFill.color = thesisOk ? VNTheme.AccentEmerald : VNTheme.AccentSky;

            hudLoveVal.text = $"{liveState.love}%";
            hudLoveVal.color = liveState.love >= GameConfig.TargetLoveGood ? VNTheme.AccentRose : VNTheme.AccentDanger;
            hudLoveFill.color = liveState.love >= GameConfig.TargetLoveProposal ? VNTheme.AccentRoseDeep : VNTheme.AccentRose;
            if (hudLoveIcon != null)
            {
                Sprite heartSpr = VNAssetRegistry.GetLoveHudIcon(liveState.love);
                if (heartSpr != null) hudLoveIcon.sprite = heartSpr;
            }
        }

        // =====================================================================
        // 3. TOAST NOTIFICATION
        // =====================================================================

        private void BuildToast(Transform parent)
        {
            UnityEngine.UI.Image bg = VNTheme.CreatePanel("StatusToast", parent, VNTheme.SurfaceDeep, VNTheme.BorderedGlassSprite, false);
            toastRect = bg.rectTransform;
            toastRect.anchorMin = new Vector2(0.5f, 1f);
            toastRect.anchorMax = new Vector2(0.5f, 1f);
            toastRect.pivot = new Vector2(0.5f, 1f);
            toastRect.anchoredPosition = new Vector2(0f, -130f);
            toastRect.sizeDelta = new Vector2(780f, 64f);

            toastGroup = bg.gameObject.AddComponent<CanvasGroup>();
            toastGroup.alpha = 0f;
            toastGroup.blocksRaycasts = false;

            toastAccent = VNTheme.CreatePanel("Accent", toastRect, VNTheme.AccentAmber, null, false);
            toastAccent.rectTransform.anchorMin = new Vector2(0f, 0f);
            toastAccent.rectTransform.anchorMax = new Vector2(0f, 1f);
            toastAccent.rectTransform.pivot = new Vector2(0f, 0.5f);
            toastAccent.rectTransform.anchoredPosition = new Vector2(14f, 0f);
            toastAccent.rectTransform.sizeDelta = new Vector2(8f, -22f);

            toastText = VNTheme.CreateText("ToastText", toastRect, "", 23, Color.white, TextAnchor.MiddleLeft, true, true);
            VNTheme.StretchFull(toastText.rectTransform, 36f, 6f, 24f, 6f);
        }

        public void ShowToast(string message, Color accent)
        {
            RefreshHudImmediate();
            if (toastRoutine != null) StopCoroutine(toastRoutine);
            toastRoutine = StartCoroutine(AnimateToast(message, accent));
        }

        private IEnumerator AnimateToast(string message, Color accent)
        {
            toastText.text = message;
            toastAccent.color = accent;

            float w = Mathf.Clamp(message.Length * 13.5f + 96f, 520f, 1100f);
            toastRect.sizeDelta = new Vector2(w, 64f);

            float t = 0f;
            while (t < 0.25f)
            {
                t += Time.unscaledDeltaTime;
                float p = Mathf.SmoothStep(0f, 1f, t / 0.25f);
                toastGroup.alpha = p;
                toastRect.anchoredPosition = new Vector2(0f, Mathf.Lerp(-108f, -130f, p));
                yield return null;
            }

            yield return new WaitForSecondsRealtime(2.35f);

            t = 0f;
            while (t < 0.28f)
            {
                t += Time.unscaledDeltaTime;
                float p = Mathf.Clamp01(t / 0.28f);
                toastGroup.alpha = 1f - p;
                toastRect.anchoredPosition = new Vector2(0f, Mathf.Lerp(-130f, -110f, p));
                yield return null;
            }
            toastGroup.alpha = 0f;
            toastRoutine = null;
        }

        // =====================================================================
        // 4. DAY TRANSITION BANNER
        // =====================================================================

        private void BuildDayBanner(Transform parent)
        {
            UnityEngine.UI.Image bg = VNTheme.CreatePanel("DayBanner", parent, new Color(0.02f, 0.03f, 0.08f, 0.94f), null, true);
            VNTheme.StretchFull(bg.rectTransform);
            bannerGroup = bg.gameObject.AddComponent<CanvasGroup>();
            bannerGroup.alpha = 0f;
            bannerGroup.blocksRaycasts = false;
            bg.gameObject.SetActive(false);

            RectTransform box = VNTheme.CreateRect("BannerBox", bg.transform);
            box.anchorMin = new Vector2(0.5f, 0.5f);
            box.anchorMax = new Vector2(0.5f, 0.5f);
            box.sizeDelta = new Vector2(1200f, 320f);

            UnityEngine.UI.VerticalLayoutGroup vlg = box.gameObject.AddComponent<UnityEngine.UI.VerticalLayoutGroup>();
            vlg.spacing = 16f;
            vlg.childAlignment = TextAnchor.MiddleCenter;
            vlg.childControlWidth = true;
            vlg.childControlHeight = false;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            UnityEngine.UI.Text brand = VNTheme.CreateText("Brand", box, "B O J O N G S O A N G   S T O R Y", 21, VNTheme.AccentAmber, TextAnchor.MiddleCenter, true, false);
            brand.rectTransform.sizeDelta = new Vector2(0f, 34f);

            bannerTitle = VNTheme.CreateText("Title", box, "DAY 1", 78, Color.white, TextAnchor.MiddleCenter, true, true);
            bannerTitle.rectTransform.sizeDelta = new Vector2(0f, 94f);

            UnityEngine.UI.Image rule = VNTheme.CreatePanel("Rule", box, VNTheme.AccentAmber, null, false);
            rule.rectTransform.sizeDelta = new Vector2(240f, 4f);
            UnityEngine.UI.LayoutElement rle = rule.gameObject.AddComponent<UnityEngine.UI.LayoutElement>();
            rle.preferredHeight = 4f;

            bannerSub = VNTheme.CreateText("Sub", box, "Awal Perjuangan", 31, VNTheme.TextSecondary, TextAnchor.MiddleCenter, false, true);
            bannerSub.rectTransform.sizeDelta = new Vector2(0f, 46f);
        }

        public IEnumerator ShowDayBanner(string title, string subtitle, float holdSeconds = 1.75f)
        {
            bannerTitle.text = title;
            bannerSub.text = subtitle;
            bannerGroup.gameObject.SetActive(true);
            bannerGroup.blocksRaycasts = true;

            float t = 0f;
            while (t < 0.45f)
            {
                t += Time.unscaledDeltaTime;
                bannerGroup.alpha = Mathf.SmoothStep(0f, 1f, t / 0.45f);
                yield return null;
            }
            bannerGroup.alpha = 1f;

            yield return new WaitForSecondsRealtime(holdSeconds);

            t = 0f;
            while (t < 0.45f)
            {
                t += Time.unscaledDeltaTime;
                bannerGroup.alpha = 1f - Mathf.SmoothStep(0f, 1f, t / 0.45f);
                yield return null;
            }
            bannerGroup.alpha = 0f;
            bannerGroup.blocksRaycasts = false;
            bannerGroup.gameObject.SetActive(false);
        }

        // =====================================================================
        // 5. ACTIVITY SELECTOR SCREEN (2x3 Aesthetic Card Grid)
        // =====================================================================

        private void BuildActivitySelector(Transform parent)
        {
            UnityEngine.UI.Image dim = VNTheme.CreatePanel("ActivitySelector", parent, VNTheme.BackdropDim, null, true);
            VNTheme.StretchFull(dim.rectTransform);
            activityRoot = dim.gameObject;

            UnityEngine.UI.Image cardFrame = VNTheme.CreatePanel("ActivityFrame", dim.transform, VNTheme.SurfaceDeep, VNTheme.BorderedGlassSprite, true);
            cardFrame.rectTransform.anchorMin = new Vector2(0.5f, 0.48f);
            cardFrame.rectTransform.anchorMax = new Vector2(0.5f, 0.48f);
            cardFrame.rectTransform.sizeDelta = new Vector2(1480f, 820f);

            UnityEngine.UI.VerticalLayoutGroup vlg = cardFrame.gameObject.AddComponent<UnityEngine.UI.VerticalLayoutGroup>();
            vlg.padding = new RectOffset(44, 44, 34, 34);
            vlg.spacing = 18f;
            vlg.childControlWidth = true;
            vlg.childControlHeight = false;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            activityHeader = VNTheme.CreateText("Header", cardFrame.transform, "PILIH AKTIVITAS", 34, VNTheme.AccentGoldSoft, TextAnchor.MiddleLeft, true, true);
            activityHeader.rectTransform.sizeDelta = new Vector2(0f, 44f);

            UnityEngine.UI.Text sub = VNTheme.CreateText("Sub", cardFrame.transform, "Atur waktumu dengan bijak. Kamu boleh memilih aktivitas yang sama di kedua slot.", 21, VNTheme.TextSecondary, TextAnchor.MiddleLeft, false, false);
            sub.rectTransform.sizeDelta = new Vector2(0f, 30f);

            UnityEngine.UI.Image div = VNTheme.CreatePanel("Div", cardFrame.transform, VNTheme.BorderSubtle, null, false);
            div.rectTransform.sizeDelta = new Vector2(0f, 2f);

            activityGrid = VNTheme.CreateRect("Grid", cardFrame.transform);
            activityGrid.sizeDelta = new Vector2(1392f, 620f);

            UnityEngine.UI.GridLayoutGroup grid = activityGrid.gameObject.AddComponent<UnityEngine.UI.GridLayoutGroup>();
            grid.cellSize = new Vector2(680f, 192f);
            grid.spacing = new Vector2(24f, 20f);
            grid.constraint = UnityEngine.UI.GridLayoutGroup.Constraint.FixedColumnCount;
            grid.constraintCount = 2;

            activityRoot.SetActive(false);
        }

        public IEnumerator ShowActivitySelector(int dayNum, int slotNum, Action<ActivityType> onPicked)
        {
            if (dialogueUI != null) dialogueUI.SetDialogueVisible(false);
            activityHeader.text = $"PILIH AKTIVITAS — DAY {dayNum} ({GameState.GetSlotName(slotNum)})";

            for (int i = activityGrid.childCount - 1; i >= 0; i--)
            {
                Destroy(activityGrid.GetChild(i).gameObject);
            }

            ActivityType? selected = null;

            // 1. Progres Skripsi
            bool thesisMax = liveState.thesis >= 100;
            AddActivityCard(
                "Progres Skripsi",
                thesisMax ? "SUDAH 100%" : "+18% Skripsi",
                "Bimbingan dosen atau mengerjakan revisi skripsi agar lulus semester 14.",
                "Biaya: Rp0  •  Tersedia di Slot 1 & 2",
                VNTheme.AccentSky,
                VNTheme.AccentEmerald,
                true,
                () => selected = ActivityType.Skripsi
            );

            // 2. Kerja Barista
            AddActivityCard(
                "Kerja – Barista",
                "+Rp75.000",
                "Ambil shift paruh waktu meracik kopi di kafe dekat kawasan kampus.",
                "Lokasi: Kafe Bojongsoang  •  Gaji sama dengan Kurir",
                VNTheme.AccentAmber,
                VNTheme.AccentEmerald,
                true,
                () => selected = ActivityType.Barista
            );

            // 3. Kerja Kurir
            AddActivityCard(
                "Kerja – Kurir",
                "+Rp75.000",
                "Keliling Bojongsoang mengantar pesanan pelanggan untuk tabungan kos & sidang.",
                "Lokasi: Jalanan Bojongsoang  •  Gaji sama dengan Barista",
                VNTheme.AccentOrange,
                VNTheme.AccentEmerald,
                true,
                () => selected = ActivityType.Kurir
            );

            // 4. Hangout Warnet (Slot 1 ONLY, -Rp30.000)
            bool warnetOk = slotNum == 1 && liveState.CanAffordWarnet();
            string warnetDesc;
            if (slotNum != 1)
                warnetDesc = "Hanya tersedia pada Slot 1 (Pagi–Siang) bersama Jonathan.";
            else if (warnetOk)
                warnetDesc = "Mabar game bareng Jonathan di warnet untuk melepas penat kuliah.";
            else if (liveState.dateScheduledToday && liveState.CanAfford(GameConfig.CostWarnet))
                warnetDesc = "Sisakan minimal Rp30.000 untuk Date bersama Alya di Slot 2 hari ini.";
            else
                warnetDesc = "Uang tidak mencukupi (butuh minimal Rp30.000).";

            AddActivityCard(
                "Hangout – Warnet",
                "-Rp30.000 • Slot 1",
                warnetDesc,
                "Lokasi: Warnet Bareng Jonathan",
                VNTheme.AccentViolet,
                VNTheme.AccentDanger,
                warnetOk,
                () => selected = ActivityType.Warnet
            );

            // 5. Hangout Karaoke (Slot 2 ONLY, Rp0, skips next Slot 1)
            bool karaokeOk = slotNum == 2;
            AddActivityCard(
                "Hangout – Karaoke",
                "Rp0 • Tidur Larut",
                karaokeOk
                    ? "Karaoke santai di kos Radit. Peringatan: Slot 1 besok otomatis dilewati!"
                    : "Hanya tersedia pada Slot 2 (Sore–Malam) saat Radit di kos.",
                "Tidak mengubah Uang, Skripsi, atau Love Meter",
                VNTheme.AccentEmerald,
                VNTheme.AccentAmber,
                karaokeOk,
                () => selected = ActivityType.Karaoke
            );

            // 6. Target Reminder Info Card
            UnityEngine.UI.Image infoCard = VNTheme.CreatePanel("TargetReminderCard", activityGrid, new Color(0.08f, 0.12f, 0.21f, 0.86f), VNTheme.BorderedGlassSprite, false);
            UnityEngine.UI.VerticalLayoutGroup iv = infoCard.gameObject.AddComponent<UnityEngine.UI.VerticalLayoutGroup>();
            iv.padding = new RectOffset(24, 24, 18, 18);
            iv.spacing = 8f;
            iv.childControlWidth = true;
            iv.childControlHeight = false;
            iv.childForceExpandWidth = true;
            iv.childForceExpandHeight = false;

            CreateTitleText(infoCard.transform, "CATATAN TARGET DAY 7 (6 ENDING)", 21, VNTheme.AccentGoldSoft, true, 28f);
            CreateTitleText(infoCard.transform, "• Good Ending: Uang >= Rp400.000, Skripsi 100%, Love >= 50%", 18, VNTheme.TextPrimary, false, 26f);
            CreateTitleText(infoCard.transform, "• Bonus Melamar Alya: Capai Good Ending dengan Love 100%!", 18, VNTheme.AccentRose, false, 26f);
            CreateTitleText(infoCard.transform, "• Tips: Sisakan Rp30.000 untuk Date di Day 2 & Day 5.", 17, VNTheme.TextMuted, false, 26f);

            activityRoot.SetActive(true);
            UpdateModalBlock();

            while (!selected.HasValue)
            {
                yield return null;
            }

            activityRoot.SetActive(false);
            UpdateModalBlock();
            onPicked?.Invoke(selected.Value);
        }

        private void AddActivityCard(
            string title,
            string badge,
            string desc,
            string footer,
            Color titleColor,
            Color badgeColor,
            bool interactable,
            Action onClick)
        {
            UnityEngine.UI.Button btn = VNTheme.CreateStyledButton(
                "Card_" + title,
                activityGrid,
                "",
                24,
                interactable ? VNTheme.SurfaceCard : VNTheme.SurfaceDisabled,
                interactable ? VNTheme.SurfaceCardHover : VNTheme.SurfaceDisabled,
                Color.white,
                () => { PlayClick(); onClick?.Invoke(); },
                VNTheme.BorderedGlassSprite
            );
            btn.interactable = interactable;

            RectTransform rt = btn.GetComponent<RectTransform>();

            // Left semantic accent bar
            UnityEngine.UI.Image bar = VNTheme.CreatePanel("Stripe", rt, interactable ? titleColor : VNTheme.TextDisabled, null, false);
            bar.rectTransform.anchorMin = new Vector2(0f, 0f);
            bar.rectTransform.anchorMax = new Vector2(0f, 1f);
            bar.rectTransform.pivot = new Vector2(0f, 0.5f);
            bar.rectTransform.anchoredPosition = Vector2.zero;
            bar.rectTransform.sizeDelta = new Vector2(8f, -24f);

            UnityEngine.UI.Text tTitle = VNTheme.CreateText("Title", rt, title, 27, interactable ? titleColor : VNTheme.TextDisabled, TextAnchor.UpperLeft, true, true);
            VNTheme.StretchFull(tTitle.rectTransform, 26f, 128f, 230f, 18f);

            UnityEngine.UI.Text tBadge = VNTheme.CreateText("Badge", rt, badge, 20, interactable ? badgeColor : VNTheme.TextDisabled, TextAnchor.UpperRight, true, false);
            VNTheme.StretchFull(tBadge.rectTransform, 260f, 130f, 22f, 20f);

            UnityEngine.UI.Text tDesc = VNTheme.CreateText("Desc", rt, desc, 19, interactable ? VNTheme.TextSecondary : VNTheme.TextMuted, TextAnchor.UpperLeft, false, false);
            VNTheme.StretchFull(tDesc.rectTransform, 26f, 48f, 22f, 64f);

            UnityEngine.UI.Text tFoot = VNTheme.CreateText("Foot", rt, footer, 16, VNTheme.TextMuted, TextAnchor.LowerLeft, false, false);
            VNTheme.StretchFull(tFoot.rectTransform, 26f, 16f, 22f, 144f);
        }

        // =====================================================================
        // 6. ENDING SUMMARY SCREEN (Supports all 6 Final Endings + Bonus)
        // =====================================================================

        private void BuildEndingSummary(Transform parent)
        {
            UnityEngine.UI.Image dim = VNTheme.CreatePanel("EndingSummaryScreen", parent, new Color(0.015f, 0.025f, 0.065f, 0.85f), null, true);
            VNTheme.StretchFull(dim.rectTransform);
            endingRoot = dim.gameObject;

            UnityEngine.UI.Image card = VNTheme.CreatePanel("EndingCard", dim.transform, VNTheme.SurfaceDeep, VNTheme.BorderedGlassSprite, true);
            card.rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
            card.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
            card.rectTransform.sizeDelta = new Vector2(1160f, 660f);

            UnityEngine.UI.VerticalLayoutGroup vlg = card.gameObject.AddComponent<UnityEngine.UI.VerticalLayoutGroup>();
            vlg.padding = new RectOffset(56, 56, 44, 44);
            vlg.spacing = 18f;
            vlg.childAlignment = TextAnchor.UpperCenter;
            vlg.childControlWidth = true;
            vlg.childControlHeight = false;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            endingBadge = VNTheme.CreateText("Badge", card.transform, "★ GOOD ENDING ★", 24, VNTheme.AccentEmerald, TextAnchor.MiddleCenter, true, true);
            endingBadge.rectTransform.sizeDelta = new Vector2(0f, 34f);

            endingTitle = VNTheme.CreateText("Title", card.transform, "Good Ending", 48, Color.white, TextAnchor.MiddleCenter, true, true);
            endingTitle.rectTransform.sizeDelta = new Vector2(0f, 64f);

            UnityEngine.UI.Image rule = VNTheme.CreatePanel("Rule", card.transform, VNTheme.AccentAmber, null, false);
            rule.rectTransform.sizeDelta = new Vector2(300f, 4f);

            endingDesc = VNTheme.CreateText("Desc", card.transform, "", 23, VNTheme.TextSecondary, TextAnchor.MiddleCenter, false, false);
            endingDesc.rectTransform.sizeDelta = new Vector2(0f, 92f);

            // 3 Final Stats Cards
            UnityEngine.UI.Image statsBox = VNTheme.CreatePanel("StatsBox", card.transform, VNTheme.SurfaceCard, VNTheme.RoundedCardSprite, false);
            statsBox.rectTransform.sizeDelta = new Vector2(0f, 152f);

            UnityEngine.UI.HorizontalLayoutGroup sh = statsBox.gameObject.AddComponent<UnityEngine.UI.HorizontalLayoutGroup>();
            sh.padding = new RectOffset(28, 28, 20, 20);
            sh.spacing = 24f;
            sh.childControlWidth = true;
            sh.childControlHeight = true;
            sh.childForceExpandWidth = true;
            sh.childForceExpandHeight = true;

            CreateEndingStatCol(statsBox.transform, "UANG AKHIR", out endMoneyVal, out endMoneySub);
            CreateEndingStatCol(statsBox.transform, "PROGRES SKRIPSI", out endThesisVal, out endThesisSub);
            CreateEndingStatCol(statsBox.transform, "LOVE METER ALYA", out endLoveVal, out endLoveSub);

            AddSpacer(card.transform, 14f);

            RectTransform btnRow = VNTheme.CreateRect("BtnRow", card.transform);
            btnRow.sizeDelta = new Vector2(0f, 66f);
            UnityEngine.UI.HorizontalLayoutGroup bh = btnRow.gameObject.AddComponent<UnityEngine.UI.HorizontalLayoutGroup>();
            bh.spacing = 28f;
            bh.childAlignment = TextAnchor.MiddleCenter;
            bh.childControlWidth = false;
            bh.childControlHeight = true;

            UnityEngine.UI.Button replayBtn = VNTheme.CreateStyledButton(
                "ReplayBtn", btnRow, "Main Lagi", 25, VNTheme.AccentAmberDeep, VNTheme.AccentAmber, Color.white,
                () =>
                {
                    PlayClick();
                    endingRoot.SetActive(false);
                    UpdateModalBlock();
                    OnStartNewGame?.Invoke();
                },
                VNTheme.RoundedPillSprite
            );
            replayBtn.GetComponent<RectTransform>().sizeDelta = new Vector2(280f, 62f);

            UnityEngine.UI.Button homeBtn = VNTheme.CreateStyledButton(
                "HomeBtn", btnRow, "Kembali ke Main Menu", 25, VNTheme.SurfaceCard, VNTheme.SurfaceCardHover, VNTheme.TextPrimary,
                () =>
                {
                    PlayClick();
                    endingRoot.SetActive(false);
                    OnReturnToMainMenu?.Invoke();
                },
                VNTheme.RoundedPillSprite
            );
            homeBtn.GetComponent<RectTransform>().sizeDelta = new Vector2(360f, 62f);

            endingRoot.SetActive(false);
        }

        private void CreateEndingStatCol(Transform parent, string cap, out UnityEngine.UI.Text valTxt, out UnityEngine.UI.Text subTxt)
        {
            RectTransform col = VNTheme.CreateRect("Col_" + cap, parent);
            UnityEngine.UI.VerticalLayoutGroup vl = col.gameObject.AddComponent<UnityEngine.UI.VerticalLayoutGroup>();
            vl.spacing = 6f;
            vl.childControlWidth = true;
            vl.childControlHeight = false;
            vl.childForceExpandWidth = true;

            UnityEngine.UI.Text c = VNTheme.CreateText("Cap", col, cap, 16, VNTheme.TextMuted, TextAnchor.MiddleLeft, true, false);
            c.rectTransform.sizeDelta = new Vector2(0f, 24f);

            valTxt = VNTheme.CreateText("Val", col, "-", 34, Color.white, TextAnchor.MiddleLeft, true, true);
            valTxt.rectTransform.sizeDelta = new Vector2(0f, 44f);

            subTxt = VNTheme.CreateText("Sub", col, "", 17, VNTheme.TextSecondary, TextAnchor.MiddleLeft, false, false);
            subTxt.rectTransform.sizeDelta = new Vector2(0f, 28f);
        }

        public void ShowEndingSummary(EndingType type, string title, string description)
        {
            if (dialogueUI != null)
            {
                dialogueUI.SetDialogueVisible(false);
                dialogueUI.ClosePhoneImmediate();
            }
            SetHudVisible(false);

            switch (type)
            {
                case EndingType.GoodProposal:
                    endingBadge.text = "★ GOOD ENDING (BONUS MELAMAR ALYA) ★";
                    endingBadge.color = VNTheme.AccentRose;
                    break;
                case EndingType.Good:
                    endingBadge.text = "✓ GOOD ENDING TERCAPAI";
                    endingBadge.color = VNTheme.AccentEmerald;
                    break;
                case EndingType.SuccessAtACost:
                case EndingType.HumbleNewBeginning:
                case EndingType.GraduatedWithLoss:
                    endingBadge.text = "◆ ENDING TERCAPAI (LULUS DENGAN KONSEKUENSI)";
                    endingBadge.color = VNTheme.AccentAmber;
                    break;
                case EndingType.DropOut:
                    endingBadge.text = "✕ ENDING: DROP OUT";
                    endingBadge.color = VNTheme.AccentOrange;
                    break;
                default:
                    endingBadge.text = "✕ ENDING: THE WORST OUTCOME";
                    endingBadge.color = VNTheme.AccentDanger;
                    break;
            }

            endingTitle.text = title;
            endingDesc.text = description;

            bool moneyOk = liveState.money >= GameConfig.TargetMoney;
            endMoneyVal.text = GameState.FormatRupiah(liveState.money);
            endMoneyVal.color = moneyOk ? VNTheme.AccentEmerald : VNTheme.AccentDanger;
            endMoneySub.text = moneyOk ? "✓ Target Rp400.000 Tercapai" : "✕ Target Rp400.000 Belum";
            endMoneySub.color = moneyOk ? VNTheme.AccentEmerald : VNTheme.AccentDanger;

            bool thesisOk = liveState.thesis >= GameConfig.TargetThesis;
            endThesisVal.text = $"{liveState.thesis}%";
            endThesisVal.color = thesisOk ? VNTheme.AccentEmerald : VNTheme.AccentDanger;
            endThesisSub.text = thesisOk ? "✓ Skripsi 100% Selesai" : "✕ Skripsi Belum 100%";
            endThesisSub.color = thesisOk ? VNTheme.AccentEmerald : VNTheme.AccentDanger;

            endLoveVal.text = $"{liveState.love}%";
            endLoveVal.color = liveState.love >= GameConfig.TargetLoveGood ? VNTheme.AccentRose : VNTheme.AccentDanger;
            if (liveState.love >= GameConfig.TargetLoveProposal)
            {
                endLoveSub.text = "★ 100% — Bonus Melamar Terbuka!";
                endLoveSub.color = VNTheme.AccentRose;
            }
            else if (liveState.love >= GameConfig.TargetLoveGood)
            {
                endLoveSub.text = "✓ Target >= 50% Tercapai";
                endLoveSub.color = VNTheme.AccentEmerald;
            }
            else
            {
                endLoveSub.text = "✕ Hubungan Berakhir (0%)";
                endLoveSub.color = VNTheme.AccentDanger;
            }

            endingRoot.SetActive(true);
            UpdateModalBlock();
        }

        // =====================================================================
        // 7. MODALS: TARGET INFO, BACKLOG, SAVE/LOAD, SETTINGS, ABOUT
        // =====================================================================

        private RectTransform CreateModalShell(Transform parent, string name, string title, float width, float height, out GameObject rootObj, Action onClose)
        {
            UnityEngine.UI.Image dim = VNTheme.CreatePanel(name, parent, VNTheme.BackdropDim, null, true);
            VNTheme.StretchFull(dim.rectTransform);
            rootObj = dim.gameObject;

            UnityEngine.UI.Image card = VNTheme.CreatePanel("ModalCard", dim.transform, VNTheme.SurfaceDeep, VNTheme.BorderedGlassSprite, true);
            card.rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
            card.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
            card.rectTransform.sizeDelta = new Vector2(width, height);

            UnityEngine.UI.Text titleTxt = VNTheme.CreateText("ModalTitle", card.transform, title, 32, VNTheme.AccentGoldSoft, TextAnchor.MiddleLeft, true, true);
            titleTxt.rectTransform.anchorMin = new Vector2(0f, 1f);
            titleTxt.rectTransform.anchorMax = new Vector2(1f, 1f);
            titleTxt.rectTransform.pivot = new Vector2(0.5f, 1f);
            titleTxt.rectTransform.offsetMin = new Vector2(38f, -74f);
            titleTxt.rectTransform.offsetMax = new Vector2(-196f, -24f);

            UnityEngine.UI.Button closeBtn = VNTheme.CreateStyledButton(
                "CloseBtn", card.transform, "Tutup ✕", 20, VNTheme.SurfaceCard, VNTheme.AccentAmberDeep, Color.white,
                () => { PlayClick(); onClose?.Invoke(); },
                VNTheme.RoundedPillSprite
            );
            RectTransform crt = closeBtn.GetComponent<RectTransform>();
            crt.anchorMin = new Vector2(1f, 1f);
            crt.anchorMax = new Vector2(1f, 1f);
            crt.pivot = new Vector2(1f, 1f);
            crt.anchoredPosition = new Vector2(-34f, -26f);
            crt.sizeDelta = new Vector2(138f, 46f);

            UnityEngine.UI.Image rule = VNTheme.CreatePanel("Rule", card.transform, VNTheme.BorderSubtle, null, false);
            rule.rectTransform.anchorMin = new Vector2(0f, 1f);
            rule.rectTransform.anchorMax = new Vector2(1f, 1f);
            rule.rectTransform.pivot = new Vector2(0.5f, 1f);
            rule.rectTransform.anchoredPosition = new Vector2(0f, -86f);
            rule.rectTransform.sizeDelta = new Vector2(-72f, 2f);

            RectTransform body = VNTheme.CreateRect("Body", card.transform);
            VNTheme.StretchFull(body, 38f, 34f, 38f, 106f);

            rootObj.SetActive(false);
            return body;
        }

        private void BuildTargetModal(Transform parent)
        {
            RectTransform body = CreateModalShell(parent, "TargetModal", "PANDUAN STATUS & TARGET ENDING", 1040f, 640f, out targetModalRoot, () =>
            {
                targetModalRoot.SetActive(false);
                UpdateModalBlock();
            });

            targetLiveBody = VNTheme.CreateText("TargetText", body, "", 22, VNTheme.TextPrimary, TextAnchor.UpperLeft, false, false);
            targetLiveBody.lineSpacing = 1.35f;
            VNTheme.StretchFull(targetLiveBody.rectTransform);
        }

        public void OpenTargetModal()
        {
            if (liveState != null)
            {
                targetLiveBody.text =
                    $"<b>Status Saat Ini (Day {liveState.day} — {GameState.GetSlotName(liveState.currentSlot)}):</b>\n" +
                    $"• Uang: <b>{GameState.FormatRupiah(liveState.money)}</b>   (Target minimal Rp400.000 untuk kos & sidang)\n" +
                    $"• Progres Skripsi: <b>{liveState.thesis}%</b>   (Target 100% — +18% per sesi)\n" +
                    $"• Love Meter Alya: <b>{liveState.love}%</b>   (Cukup >= 50%, Bonus Melamar = 100%)\n\n" +
                    "<b>Aturan Penting (Balancing Final v1.1):</b>\n" +
                    "• Setiap hari (Day 1–6) memiliki 2 slot: Pagi–Siang dan Sore–Malam (aktivitas boleh diulang).\n" +
                    "• Kerja Kurir (+Rp75.000) & Kerja Barista (+Rp75.000) memiliki gaji yang sama.\n" +
                    "• Hangout Warnet khusus Slot 1 (-Rp30.000); Karaoke khusus Slot 2 (Rp0, namun Slot 1 besok hangus!).\n" +
                    "• Event Date bersama Alya hadir di Day 2 & Day 5 Slot 2 (-Rp30.000, +30% Love; menolak -20% Love).\n" +
                    "• Terdapat <b>6 Ending Final</b> di Day 7 berdasarkan kombinasi Uang, Skripsi, dan Love Meter.";
            }
            targetModalRoot.SetActive(true);
            UpdateModalBlock();
        }

        private void BuildBacklogModal(Transform parent)
        {
            RectTransform body = CreateModalShell(parent, "BacklogModal", "RIWAYAT DIALOG (BACKLOG)", 1120f, 720f, out backlogModalRoot, () =>
            {
                backlogModalRoot.SetActive(false);
                UpdateModalBlock();
            });

            backlogScroll = body.gameObject.AddComponent<UnityEngine.UI.ScrollRect>();
            backlogScroll.horizontal = false;
            backlogScroll.vertical = true;
            backlogScroll.scrollSensitivity = 36f;

            UnityEngine.UI.Image vp = VNTheme.CreatePanel("Viewport", body, new Color(1f, 1f, 1f, 0.01f), null, true);
            VNTheme.StretchFull(vp.rectTransform);
            vp.gameObject.AddComponent<UnityEngine.UI.RectMask2D>();
            backlogScroll.viewport = vp.rectTransform;

            backlogContent = VNTheme.CreateRect("Content", vp.transform);
            backlogContent.anchorMin = new Vector2(0f, 1f);
            backlogContent.anchorMax = new Vector2(1f, 1f);
            backlogContent.pivot = new Vector2(0.5f, 1f);
            backlogContent.sizeDelta = Vector2.zero;

            UnityEngine.UI.VerticalLayoutGroup vl = backlogContent.gameObject.AddComponent<UnityEngine.UI.VerticalLayoutGroup>();
            vl.spacing = 12f;
            vl.padding = new RectOffset(8, 8, 8, 16);
            vl.childControlWidth = true;
            vl.childControlHeight = true;
            vl.childForceExpandWidth = true;
            vl.childForceExpandHeight = false;

            UnityEngine.UI.ContentSizeFitter csf = backlogContent.gameObject.AddComponent<UnityEngine.UI.ContentSizeFitter>();
            csf.verticalFit = UnityEngine.UI.ContentSizeFitter.FitMode.PreferredSize;

            backlogScroll.content = backlogContent;
        }

        public void OpenBacklogModal()
        {
            for (int i = backlogContent.childCount - 1; i >= 0; i--)
            {
                Destroy(backlogContent.GetChild(i).gameObject);
            }

            IReadOnlyList<DialogueLogEntry> entries = dialogueUI != null ? dialogueUI.Backlog : null;
            if (entries == null || entries.Count == 0)
            {
                VNTheme.CreateText("Empty", backlogContent, "Belum ada riwayat dialog.", 22, VNTheme.TextMuted, TextAnchor.MiddleCenter, false, false);
            }
            else
            {
                for (int i = 0; i < entries.Count; i++)
                {
                    DialogueLogEntry e = entries[i];
                    UnityEngine.UI.Image item = VNTheme.CreatePanel($"Log_{i}", backlogContent, VNTheme.SurfaceCard, VNTheme.RoundedCardSprite, false);
                    UnityEngine.UI.VerticalLayoutGroup vl = item.gameObject.AddComponent<UnityEngine.UI.VerticalLayoutGroup>();
                    vl.padding = new RectOffset(20, 20, 12, 12);
                    vl.spacing = 4f;
                    vl.childControlWidth = true;
                    vl.childControlHeight = true;
                    vl.childForceExpandWidth = true;
                    vl.childForceExpandHeight = false;

                    UnityEngine.UI.Text spk = VNTheme.CreateText("Spk", item.transform, e.speaker, 19, e.speakerColor, TextAnchor.MiddleLeft, true, false);
                    spk.gameObject.AddComponent<UnityEngine.UI.LayoutElement>();
                    UnityEngine.UI.Text txt = VNTheme.CreateText("Txt", item.transform, e.text, 22, VNTheme.TextPrimary, TextAnchor.UpperLeft, false, false);
                    txt.gameObject.AddComponent<UnityEngine.UI.LayoutElement>();
                }
            }

            backlogModalRoot.SetActive(true);
            Canvas.ForceUpdateCanvases();
            backlogScroll.verticalNormalizedPosition = 0f;
            UpdateModalBlock();
        }

        private void BuildSaveLoadModal(Transform parent)
        {
            RectTransform body = CreateModalShell(parent, "SaveLoadModal", "SIMPAN / MUAT PERMAINAN", 1160f, 680f, out saveLoadModalRoot, () =>
            {
                saveLoadModalRoot.SetActive(false);
                UpdateModalBlock();
            });

            saveLoadTitle = saveLoadModalRoot.transform.Find("ModalCard/ModalTitle").GetComponent<UnityEngine.UI.Text>();

            saveLoadGrid = VNTheme.CreateRect("SaveGrid", body);
            VNTheme.StretchFull(saveLoadGrid);
            UnityEngine.UI.GridLayoutGroup grid = saveLoadGrid.gameObject.AddComponent<UnityEngine.UI.GridLayoutGroup>();
            grid.cellSize = new Vector2(526f, 158f);
            grid.spacing = new Vector2(24f, 20f);
            grid.constraint = UnityEngine.UI.GridLayoutGroup.Constraint.FixedColumnCount;
            grid.constraintCount = 2;
        }

        public void OpenSaveLoadModal(bool saveMode)
        {
            isSaveMode = saveMode;
            saveLoadTitle.text = saveMode ? "SIMPAN PERMAINAN (SAVE)" : "MUAT PERMAINAN (LOAD)";
            RefreshSaveLoadGrid();
            saveLoadModalRoot.SetActive(true);
            UpdateModalBlock();
        }

        private void RefreshSaveLoadGrid()
        {
            for (int i = saveLoadGrid.childCount - 1; i >= 0; i--)
            {
                Destroy(saveLoadGrid.GetChild(i).gameObject);
            }

            for (int slot = 1; slot <= VNSaveManager.MaxSlots; slot++)
            {
                int slotIdx = slot;
                GameState saved = VNSaveManager.LoadSlot(slotIdx);
                bool hasData = saved != null;
                bool canClick = isSaveMode || hasData;

                UnityEngine.UI.Button btn = VNTheme.CreateStyledButton(
                    $"Slot_{slotIdx}",
                    saveLoadGrid,
                    "",
                    22,
                    canClick ? VNTheme.SurfaceCard : VNTheme.SurfaceDisabled,
                    canClick ? VNTheme.SurfaceCardHover : VNTheme.SurfaceDisabled,
                    Color.white,
                    () =>
                    {
                        PlayClick();
                        if (isSaveMode)
                        {
                            VNSaveManager.SaveSlot(slotIdx, liveState);
                            ShowToast($"Tersimpan di Slot {slotIdx}!", VNTheme.AccentEmerald);
                            RefreshSaveLoadGrid();
                        }
                        else if (hasData)
                        {
                            saveLoadModalRoot.SetActive(false);
                            ShowMainMenu(false);
                            inGameplay = true;
                            UpdateModalBlock();
                            OnLoadGameState?.Invoke(saved);
                        }
                    },
                    VNTheme.BorderedGlassSprite
                );
                btn.interactable = canClick;

                RectTransform rt = btn.GetComponent<RectTransform>();
                UnityEngine.UI.Text head = VNTheme.CreateText("Head", rt, $"SLOT {slotIdx}", 22, hasData ? VNTheme.AccentAmber : VNTheme.TextMuted, TextAnchor.UpperLeft, true, false);
                VNTheme.StretchFull(head.rectTransform, 22f, 108f, 220f, 16f);

                UnityEngine.UI.Text timeTxt = VNTheme.CreateText("Time", rt, hasData ? saved.saveTimestamp : "Kosong", 17, VNTheme.TextMuted, TextAnchor.UpperRight, false, false);
                VNTheme.StretchFull(timeTxt.rectTransform, 140f, 110f, 22f, 18f);

                UnityEngine.UI.Text desc = VNTheme.CreateText(
                    "Desc",
                    rt,
                    hasData ? saved.summaryText : (isSaveMode ? "Klik untuk menyimpan progres di slot ini." : "Belum ada data tersimpan."),
                    19,
                    hasData ? VNTheme.TextPrimary : VNTheme.TextDisabled,
                    TextAnchor.MiddleLeft,
                    false,
                    false
                );
                VNTheme.StretchFull(desc.rectTransform, 22f, 18f, 22f, 52f);
            }
        }

        private void BuildSettingsModal(Transform parent)
        {
            RectTransform body = CreateModalShell(parent, "SettingsModal", "PENGATURAN (SETTINGS)", 880f, 600f, out settingsModalRoot, () =>
            {
                VNSaveManager.SaveSettings(settings);
                settingsModalRoot.SetActive(false);
                UpdateModalBlock();
            });

            UnityEngine.UI.VerticalLayoutGroup vl = body.gameObject.AddComponent<UnityEngine.UI.VerticalLayoutGroup>();
            vl.spacing = 24f;
            vl.childControlWidth = true;
            vl.childControlHeight = false;
            vl.childForceExpandWidth = true;

            bgmSlider = CreateSliderRow(body, "Volume Musik (BGM)", 0f, 1f, settings.bgmVolume, out bgmPctTxt, v =>
            {
                settings.bgmVolume = v;
                bgmPctTxt.text = $"{Mathf.RoundToInt(v * 100)}%";
                audioManager?.ApplySettings(settings);
            });

            sfxSlider = CreateSliderRow(body, "Volume Efek Suara (SFX)", 0f, 1f, settings.sfxVolume, out sfxPctTxt, v =>
            {
                settings.sfxVolume = v;
                sfxPctTxt.text = $"{Mathf.RoundToInt(v * 100)}%";
                audioManager?.ApplySettings(settings);
            });

            speedSlider = CreateSliderRow(body, "Kecepatan Teks Dialog", 20f, 100f, settings.charsPerSecond, out speedValTxt, v =>
            {
                settings.charsPerSecond = v;
                speedValTxt.text = $"{Mathf.RoundToInt(v)} ch/s";
            });

            autoSlider = CreateSliderRow(body, "Jeda Mode Auto", 0.6f, 4.0f, settings.autoDelaySeconds, out autoValTxt, v =>
            {
                settings.autoDelaySeconds = v;
                autoValTxt.text = $"{v:0.1} dtk";
            });

            AddSpacer(body, 14f);

            UnityEngine.UI.Button retBtn = VNTheme.CreateStyledButton(
                "ReturnTitleBtn",
                body,
                "Kembali ke Main Menu",
                23,
                new Color(0.32f, 0.12f, 0.16f, 0.92f),
                new Color(0.55f, 0.16f, 0.22f, 0.96f),
                Color.white,
                () =>
                {
                    PlayClick();
                    VNSaveManager.SaveSettings(settings);
                    settingsModalRoot.SetActive(false);
                    OnReturnToMainMenu?.Invoke();
                },
                VNTheme.RoundedPillSprite
            );
            retBtn.GetComponent<RectTransform>().sizeDelta = new Vector2(0f, 58f);
            returnMenuBtnObj = retBtn.gameObject;
        }

        private UnityEngine.UI.Slider CreateSliderRow(
            Transform parent,
            string label,
            float min,
            float max,
            float initial,
            out UnityEngine.UI.Text valueText,
            Action<float> onChanged)
        {
            RectTransform row = VNTheme.CreateRect("Row_" + label, parent);
            row.sizeDelta = new Vector2(0f, 68f);

            UnityEngine.UI.Text lbl = VNTheme.CreateText("Lbl", row, label, 22, VNTheme.TextPrimary, TextAnchor.UpperLeft, true, false);
            VNTheme.StretchFull(lbl.rectTransform, 0f, 36f, 140f, 0f);

            valueText = VNTheme.CreateText("Val", row, "", 21, VNTheme.AccentGoldSoft, TextAnchor.UpperRight, true, false);
            VNTheme.StretchFull(valueText.rectTransform, 200f, 36f, 0f, 0f);

            RectTransform sliderRt = VNTheme.CreateRect("Slider", row);
            sliderRt.anchorMin = new Vector2(0f, 0f);
            sliderRt.anchorMax = new Vector2(1f, 0f);
            sliderRt.pivot = new Vector2(0.5f, 0f);
            sliderRt.anchoredPosition = new Vector2(0f, 6f);
            sliderRt.sizeDelta = new Vector2(0f, 24f);

            UnityEngine.UI.Slider slider = sliderRt.gameObject.AddComponent<UnityEngine.UI.Slider>();
            slider.minValue = min;
            slider.maxValue = max;

            UnityEngine.UI.Image bg = VNTheme.CreatePanel("Bg", sliderRt, new Color(0.16f, 0.22f, 0.34f, 1f), VNTheme.RoundedPillSprite, false);
            bg.rectTransform.anchorMin = new Vector2(0f, 0.25f);
            bg.rectTransform.anchorMax = new Vector2(1f, 0.75f);
            bg.rectTransform.offsetMin = Vector2.zero;
            bg.rectTransform.offsetMax = Vector2.zero;

            RectTransform fillArea = VNTheme.CreateRect("FillArea", sliderRt);
            VNTheme.StretchFull(fillArea, 0f, 6f, 0f, 6f);
            UnityEngine.UI.Image fill = VNTheme.CreatePanel("Fill", fillArea, VNTheme.AccentAmber, VNTheme.RoundedPillSprite, false);
            VNTheme.StretchFull(fill.rectTransform);
            slider.fillRect = fill.rectTransform;

            RectTransform handleArea = VNTheme.CreateRect("HandleArea", sliderRt);
            VNTheme.StretchFull(handleArea, 10f, 0f, 10f, 0f);
            UnityEngine.UI.Image handle = VNTheme.CreatePanel("Handle", handleArea, Color.white, VNTheme.RoundedPillSprite, true);
            handle.rectTransform.sizeDelta = new Vector2(24f, 24f);
            slider.handleRect = handle.rectTransform;
            slider.targetGraphic = handle;

            slider.onValueChanged.AddListener(v => onChanged?.Invoke(v));
            slider.value = initial;
            onChanged?.Invoke(initial);
            return slider;
        }

        public void OpenSettingsModal()
        {
            if (returnMenuBtnObj != null) returnMenuBtnObj.SetActive(inGameplay);
            settingsModalRoot.SetActive(true);
            UpdateModalBlock();
        }

        private void BuildAboutModal(Transform parent)
        {
            RectTransform body = CreateModalShell(parent, "AboutModal", "TENTANG BOJONGSOANG STORY", 920f, 520f, out aboutModalRoot, () =>
            {
                aboutModalRoot.SetActive(false);
                UpdateModalBlock();
            });

            UnityEngine.UI.Text aboutTxt = VNTheme.CreateText(
                "AboutTxt",
                body,
                "<b>BOJONGSOANG STORY</b>  (v1.1 — Unity 2D Visual Novel Edition)\n" +
                "MBC Laboratory Workshop 2026 – Game Tech\n\n" +
                "Genre: 2D Visual Novel • Slice of Life • Drama • Romance • Horror\n\n" +
                "Kisah Kevin Nugraha, mahasiswa Informatika semester 14 di kawasan Bojongsoang yang berjuang menuntaskan skripsinya, bekerja paruh waktu sebagai Kurir atau Barista, serta menjaga hubungannya dengan Alya Kinanti dalam tujuh hari yang menentukan.\n\n" +
                "<i>Every choice shapes Kevin's story.</i>",
                22,
                VNTheme.TextSecondary,
                TextAnchor.UpperLeft,
                false,
                false
            );
            aboutTxt.lineSpacing = 1.32f;
            VNTheme.StretchFull(aboutTxt.rectTransform);
        }

        public void OpenAboutModal()
        {
            aboutModalRoot.SetActive(true);
            UpdateModalBlock();
        }
    }
}
