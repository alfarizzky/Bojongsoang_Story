using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Video;

namespace BojongsoangStory
{
    public class VNScreensUI : MonoBehaviour
    {
        private VNAudioManager audioManager;
        private GameSettingsData settings;
        private GameState liveState;
        private VNDialogueUI dialogueUI;

        // Clean Single-Button Notebook HUD (Top-Right)
        private GameObject hudRoot;
        private UnityEngine.UI.Text hudMiniDayTag;

        // Buku Catatan / Objective Modal (Live Status + Targets — Love Meter = Heart Icon Only!)
        private GameObject notesModalRoot;
        private UnityEngine.UI.Text notesDaySlotBadge;
        private UnityEngine.UI.Text notesMoneyVal;
        private UnityEngine.UI.Text notesMoneyTarget;
        private UnityEngine.UI.Text notesThesisVal;
        private UnityEngine.UI.Image notesThesisFill;
        private UnityEngine.UI.Image notesLoveHeartIcon;
        private UnityEngine.UI.Text notesLoveVal;
        private UnityEngine.UI.Text notesLoveStatus;

        // Toast
        private CanvasGroup toastGroup;
        private RectTransform toastRect;
        private UnityEngine.UI.Image toastAccent;
        private UnityEngine.UI.Text toastText;
        private Coroutine toastRoutine;

        // Day Transition Calendar Card Banner
        private CanvasGroup bannerGroup;
        private UnityEngine.UI.Text bannerTitle;
        private UnityEngine.UI.Text bannerSub;

        // Main Menu (Custom Assets + Video Loop + Floating Silhouette)
        private GameObject mainMenuRoot;
        private RectTransform menuCharaRect;
        private VideoPlayer menuVideoPlayer;
        private RenderTexture menuVideoTexture;
        private UnityEngine.UI.RawImage menuVideoRaw;
        private float menuFloatPhase;

        // Activity Selector (Polaroid Location Cards)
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
        private UnityEngine.UI.Image endLoveIcon;
        private UnityEngine.UI.Text endLoveVal;
        private UnityEngine.UI.Text endLoveSub;

        // Other Modals
        private GameObject backlogModalRoot;
        private RectTransform backlogContent;
        private UnityEngine.UI.ScrollRect backlogScroll;

        private GameObject saveLoadModalRoot;
        private UnityEngine.UI.Text saveLoadTitle;
        private RectTransform saveLoadGrid;
        private bool isSaveMode;

        // Custom Save Name Input Prompt
        private GameObject saveNamePromptRoot;
        private UnityEngine.UI.Text saveNamePromptTitle;
        private UnityEngine.UI.Text saveNamePromptSub;
        private UnityEngine.UI.InputField saveNameInput;
        private int pendingSaveSlot = -1;

        private GameObject settingsModalRoot;
        private UnityEngine.UI.Text bgmPctTxt;
        private UnityEngine.UI.Text sfxPctTxt;
        private UnityEngine.UI.Text speedValTxt;
        private UnityEngine.UI.Text autoValTxt;
        private GameObject restartSceneBtnObj;
        private GameObject returnMenuBtnObj;

        private GameObject aboutModalRoot;

        public Action OnStartNewGame;
        public Action<GameState> OnLoadGameState;
        public Action OnRestartScene;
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

            BuildCleanNotebookHud(parentCanvas);
            BuildToast(parentCanvas);
            BuildActivitySelector(parentCanvas);
            BuildDayBanner(parentCanvas);
            BuildEndingSummary(parentCanvas);
            BuildMainMenu(parentCanvas);

            BuildNotesObjectiveModal(parentCanvas);
            BuildBacklogModal(parentCanvas);
            BuildSaveLoadModal(parentCanvas);
            BuildSaveNamePromptModal(parentCanvas);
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
            // Gentle floating animation on Main Menu character silhouette
            if (mainMenuRoot != null && mainMenuRoot.activeSelf && menuCharaRect != null)
            {
                menuFloatPhase += Time.unscaledDeltaTime * 1.45f;
                float yOff = Mathf.Sin(menuFloatPhase) * 16f;
                float rot = Mathf.Sin(menuFloatPhase * 0.65f) * 2.2f;
                menuCharaRect.anchoredPosition = new Vector2(440f, -10f + yOff);
                menuCharaRect.localRotation = Quaternion.Euler(0f, 0f, rot);
            }

            // Allow Enter / Escape inside the Custom Save Name dialog
            if (saveNamePromptRoot != null && saveNamePromptRoot.activeSelf)
            {
                if (IsPromptSubmitPressed())
                {
                    ConfirmSaveWithCustomName();
                }
                else if (IsPromptCancelPressed())
                {
                    CloseSaveNamePrompt();
                }
            }
        }

        private bool IsPromptSubmitPressed()
        {
#if ENABLE_INPUT_SYSTEM
            var kb = UnityEngine.InputSystem.Keyboard.current;
            if (kb != null && (kb.enterKey.wasPressedThisFrame || kb.numpadEnterKey.wasPressedThisFrame))
                return true;
#endif
#if ENABLE_LEGACY_INPUT_MANAGER
            if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
                return true;
#endif
            return false;
        }

        private bool IsPromptCancelPressed()
        {
#if ENABLE_INPUT_SYSTEM
            var kb = UnityEngine.InputSystem.Keyboard.current;
            if (kb != null && kb.escapeKey.wasPressedThisFrame)
                return true;
#endif
#if ENABLE_LEGACY_INPUT_MANAGER
            if (Input.GetKeyDown(KeyCode.Escape))
                return true;
#endif
            return false;
        }

        private void OnDestroy()
        {
            if (menuVideoTexture != null)
            {
                menuVideoTexture.Release();
                Destroy(menuVideoTexture);
            }
        }

        private void PlayClick()
        {
            if (audioManager != null) audioManager.PlaySfx("click");
        }

        private void UpdateModalBlock()
        {
            bool anyModal =
                (notesModalRoot != null && notesModalRoot.activeSelf) ||
                (backlogModalRoot != null && backlogModalRoot.activeSelf) ||
                (saveLoadModalRoot != null && saveLoadModalRoot.activeSelf) ||
                (saveNamePromptRoot != null && saveNamePromptRoot.activeSelf) ||
                (settingsModalRoot != null && settingsModalRoot.activeSelf) ||
                (aboutModalRoot != null && aboutModalRoot.activeSelf) ||
                (activityRoot != null && activityRoot.activeSelf) ||
                (endingRoot != null && endingRoot.activeSelf) ||
                (mainMenuRoot != null && mainMenuRoot.activeSelf);

            if (dialogueUI != null) dialogueUI.SetModalBlocking(anyModal);
        }

        // =====================================================================
        // 1. MAIN MENU (Custom Assets: Video Loop + Title + Silhouette + 4 Pill Buttons)
        // =====================================================================

        private void BuildMainMenu(Transform parent)
        {
            RectTransform root = VNTheme.CreateRect("MainMenuScreen", parent);
            VNTheme.StretchFull(root);
            mainMenuRoot = root.gameObject;

            // Static backdrop underlay (instant frame 0 before video starts)
            UnityEngine.UI.Image fallbackBg = VNTheme.CreatePanel("MenuFallbackBG", root, Color.white, null, true);
            VNTheme.StretchFull(fallbackBg.rectTransform);
            Sprite menuSpr = VNAssetRegistry.LoadBackground("main_menu");
            if (menuSpr != null)
            {
                fallbackBg.sprite = menuSpr;
                UnityEngine.UI.AspectRatioFitter arf = fallbackBg.gameObject.AddComponent<UnityEngine.UI.AspectRatioFitter>();
                arf.aspectMode = UnityEngine.UI.AspectRatioFitter.AspectMode.EnvelopeParent;
                arf.aspectRatio = menuSpr.rect.width / Mathf.Max(1f, menuSpr.rect.height);
            }

            // Looping Video Background (Resources/Video/animasi_main_menu.mp4)
            VideoClip menuClip = Resources.Load<VideoClip>("Video/animasi_main_menu");
            if (menuClip != null)
            {
                RectTransform vidRt = VNTheme.CreateRect("MenuVideoLayer", root);
                VNTheme.StretchFull(vidRt);
                menuVideoRaw = vidRt.gameObject.AddComponent<UnityEngine.UI.RawImage>();
                menuVideoRaw.raycastTarget = false;
                menuVideoRaw.color = new Color(1f, 1f, 1f, 0f);

                menuVideoTexture = new RenderTexture(1920, 1080, 0, RenderTextureFormat.ARGB32);
                menuVideoRaw.texture = menuVideoTexture;

                menuVideoPlayer = vidRt.gameObject.AddComponent<VideoPlayer>();
                menuVideoPlayer.playOnAwake = false;
                menuVideoPlayer.isLooping = true;
                menuVideoPlayer.clip = menuClip;
                menuVideoPlayer.renderMode = VideoRenderMode.RenderTexture;
                menuVideoPlayer.targetTexture = menuVideoTexture;
                menuVideoPlayer.audioOutputMode = VideoAudioOutputMode.None;
                menuVideoPlayer.aspectRatio = VideoAspectRatio.FitOutside;
                menuVideoPlayer.prepareCompleted += vp =>
                {
                    if (menuVideoRaw != null) menuVideoRaw.color = Color.white;
                    vp.Play();
                };
            }

            // Soft Ink Black atmospheric gradient (no heavy boxy sidebar!)
            UnityEngine.UI.Image softTint = VNTheme.CreatePanel("MenuSoftScrim", root, new Color(0.0f, 0.082f, 0.078f, 0.36f), null, false);
            VNTheme.StretchFull(softTint.rectTransform);

            // Floating Character Silhouette on right (Asset_chara_for_Interface.png)
            Sprite charaSpr = VNAssetRegistry.LoadMainMenuAsset("chara");
            if (charaSpr != null)
            {
                RectTransform charaRt = VNTheme.CreateRect("MenuSilhouette", root);
                charaRt.anchorMin = new Vector2(0.5f, 0.5f);
                charaRt.anchorMax = new Vector2(0.5f, 0.5f);
                charaRt.pivot = new Vector2(0.5f, 0.5f);
                charaRt.anchoredPosition = new Vector2(440f, -10f);
                charaRt.sizeDelta = new Vector2(760f, 900f);

                UnityEngine.UI.Image charaImg = charaRt.gameObject.AddComponent<UnityEngine.UI.Image>();
                charaImg.sprite = charaSpr;
                charaImg.preserveAspect = true;
                charaImg.raycastTarget = false;
                menuCharaRect = charaRt;
            }

            // Left Composition Column (Open & Clean over animated BG)
            RectTransform leftCol = VNTheme.CreateRect("MenuLeftColumn", root);
            leftCol.anchorMin = new Vector2(0f, 0.5f);
            leftCol.anchorMax = new Vector2(0f, 0.5f);
            leftCol.pivot = new Vector2(0f, 0.5f);
            leftCol.anchoredPosition = new Vector2(96f, 10f);
            leftCol.sizeDelta = new Vector2(780f, 880f);

            UnityEngine.UI.VerticalLayoutGroup vl = leftCol.gameObject.AddComponent<UnityEngine.UI.VerticalLayoutGroup>();
            vl.spacing = 16f;
            vl.childAlignment = TextAnchor.MiddleLeft;
            vl.childControlWidth = false;
            vl.childControlHeight = false;
            vl.childForceExpandWidth = false;
            vl.childForceExpandHeight = false;

            // Brand Subtitle Pill
            UnityEngine.UI.Image brandPill = VNTheme.CreatePanel("BrandPill", leftCol, VNTheme.InkSoft, VNTheme.RoundedPillSprite, false);
            brandPill.rectTransform.sizeDelta = new Vector2(460f, 38f);
            UnityEngine.UI.Text brandTxt = VNTheme.CreateText("Txt", brandPill.transform, "MBC LABORATORY WORKSHOP 2026 • GAME TECH", 15, VNTheme.DrySage, TextAnchor.MiddleCenter, true, false);
            VNTheme.StretchFull(brandTxt.rectTransform, 14f, 4f, 14f, 4f);

            // Hand-Brushed Game Title Logo (Title Game.png)
            Sprite titleSpr = VNAssetRegistry.LoadMainMenuAsset("title");
            if (titleSpr != null)
            {
                RectTransform titleRt = VNTheme.CreateRect("TitleLogo", leftCol);
                titleRt.sizeDelta = new Vector2(760f, 168f);
                UnityEngine.UI.Image titleImg = titleRt.gameObject.AddComponent<UnityEngine.UI.Image>();
                titleImg.sprite = titleSpr;
                titleImg.preserveAspect = true;
                titleImg.raycastTarget = false;
                VNTheme.AddHardShadow(titleRt.gameObject, 4f, -5f);
            }
            else
            {
                UnityEngine.UI.Text fallbackTitle = VNTheme.CreateText("FallbackTitle", leftCol, "Bojongsoang Story", 68, VNTheme.DrySage, TextAnchor.MiddleLeft, true, true);
                fallbackTitle.rectTransform.sizeDelta = new Vector2(760f, 92f);
            }

            // Cozy Tagline Pill
            UnityEngine.UI.Image tagPill = VNTheme.CreatePanel("TaglinePill", leftCol, VNTheme.IndigoBloom, VNTheme.OutlinedPillSprite, false);
            tagPill.rectTransform.sizeDelta = new Vector2(480f, 42f);
            UnityEngine.UI.Text tagTxt = VNTheme.CreateText("Txt", tagPill.transform, "7 Hari  •  Skripsi  •  Kerja  •  Cinta", 19, VNTheme.PetalFrost, TextAnchor.MiddleCenter, true, false);
            VNTheme.StretchFull(tagTxt.rectTransform, 16f, 4f, 16f, 4f);

            AddSpacer(leftCol, 14f);

            // Custom Cropped Main Menu Buttons (Play, Load Game, Options, Quit)
            Vector2 btnSize = new Vector2(360f, 114f);

            AddCustomMenuButton(leftCol, "PlayBtn", "btn_play", "PLAY", btnSize, () =>
            {
                PlayClick();
                inGameplay = true;
                ShowMainMenu(false);
                OnStartNewGame?.Invoke();
            });

            AddCustomMenuButton(leftCol, "LoadBtn", "btn_load", "LOAD GAME", btnSize, () =>
            {
                PlayClick();
                OpenSaveLoadModal(false);
            });

            AddCustomMenuButton(leftCol, "OptionsBtn", "btn_options", "OPTIONS", btnSize, () =>
            {
                PlayClick();
                OpenSettingsModal();
            });

            AddCustomMenuButton(leftCol, "QuitBtn", "btn_quit", "QUIT", btnSize, () =>
            {
                PlayClick();
#if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
#else
                Application.Quit();
#endif
            });

            AddSpacer(leftCol, 6f);

            // Compact About & Version row
            RectTransform footRow = VNTheme.CreateRect("FooterRow", leftCol);
            footRow.sizeDelta = new Vector2(460f, 42f);
            UnityEngine.UI.HorizontalLayoutGroup fh = footRow.gameObject.AddComponent<UnityEngine.UI.HorizontalLayoutGroup>();
            fh.spacing = 16f;
            fh.childAlignment = TextAnchor.MiddleLeft;
            fh.childControlWidth = false;
            fh.childControlHeight = true;

            UnityEngine.UI.Button aboutBtn = VNTheme.CreateStyledButton(
                "AboutBtn", footRow, "Tentang Game", 17, VNTheme.InkSoft, VNTheme.IndigoBloom, VNTheme.PetalFrost,
                () => { PlayClick(); OpenAboutModal(); },
                VNTheme.RoundedPillSprite, TextAnchor.MiddleCenter, true, false
            );
            aboutBtn.GetComponent<RectTransform>().sizeDelta = new Vector2(180f, 38f);

            UnityEngine.UI.Text verTxt = VNTheme.CreateText("Ver", footRow, $"v{GameConfig.Version} • Unity Edition", 16, VNTheme.PetalFrost, TextAnchor.MiddleLeft, false, true);
            verTxt.rectTransform.sizeDelta = new Vector2(220f, 38f);
        }

        private void AddCustomMenuButton(Transform parent, string name, string assetKey, string fallbackLabel, Vector2 size, Action onClick)
        {
            Sprite spr = VNAssetRegistry.LoadMainMenuAsset(assetKey);
            if (spr != null)
            {
                VNTheme.CreateImageSpriteButton(name, parent, spr, size, onClick);
            }
            else
            {
                UnityEngine.UI.Button b = VNTheme.CreateStyledButton(name, parent, fallbackLabel, 28, VNTheme.PetalFrost, VNTheme.PetalHover, VNTheme.IndigoBloom, onClick, VNTheme.OutlinedPillSprite);
                b.GetComponent<RectTransform>().sizeDelta = new Vector2(size.x, 76f);
            }
        }

        private void AddSpacer(Transform parent, float h)
        {
            RectTransform sp = VNTheme.CreateRect("Spacer", parent);
            sp.sizeDelta = new Vector2(10f, h);
            UnityEngine.UI.LayoutElement le = sp.gameObject.AddComponent<UnityEngine.UI.LayoutElement>();
            le.preferredHeight = h;
        }

        public void ShowMainMenu(bool show)
        {
            if (mainMenuRoot != null) mainMenuRoot.SetActive(show);
            if (menuVideoPlayer != null)
            {
                if (show) menuVideoPlayer.Prepare();
                else menuVideoPlayer.Stop();
            }

            if (show)
            {
                inGameplay = false;
                SetHudVisible(false);
                if (endingRoot != null) endingRoot.SetActive(false);
                if (activityRoot != null) activityRoot.SetActive(false);
                if (notesModalRoot != null) notesModalRoot.SetActive(false);
                if (saveNamePromptRoot != null) saveNamePromptRoot.SetActive(false);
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
        // 2. ULTRA-CLEAN HUD: SINGLE FLOATING NOTEBOOK BUTTON (TOP-RIGHT)
        // =====================================================================

        private void BuildCleanNotebookHud(Transform parent)
        {
            RectTransform hudContainer = VNTheme.CreateRect("CleanNotebookHUD", parent);
            hudContainer.anchorMin = new Vector2(1f, 1f);
            hudContainer.anchorMax = new Vector2(1f, 1f);
            hudContainer.pivot = new Vector2(1f, 1f);
            hudContainer.anchoredPosition = new Vector2(-32f, -26f);
            hudContainer.sizeDelta = new Vector2(104f, 124f);
            hudRoot = hudContainer.gameObject;

            // Main tactile square-rounded Notebook Icon Button
            UnityEngine.UI.Button noteBtn = VNTheme.CreateStyledButton(
                "NotebookHudButton",
                hudContainer,
                "",
                20,
                VNTheme.PetalFrost,
                VNTheme.PetalHover,
                VNTheme.InkBlack,
                () => { PlayClick(); OpenNotesModal(); },
                VNTheme.OutlinedCardSprite,
                TextAnchor.MiddleCenter,
                true,
                true
            );
            RectTransform btnRt = noteBtn.GetComponent<RectTransform>();
            btnRt.anchorMin = new Vector2(0.5f, 1f);
            btnRt.anchorMax = new Vector2(0.5f, 1f);
            btnRt.pivot = new Vector2(0.5f, 1f);
            btnRt.anchoredPosition = Vector2.zero;
            btnRt.sizeDelta = new Vector2(88f, 88f);

            UnityEngine.UI.Image iconImg = VNTheme.CreatePanel("PaperIcon", btnRt, Color.white, null, false);
            iconImg.sprite = VNTheme.NotebookIconSprite;
            iconImg.preserveAspect = true;
            VNTheme.StretchFull(iconImg.rectTransform, 11f, 11f, 11f, 11f);

            // Tiny compact DAY tag pill tucked cleanly beneath the notebook icon
            UnityEngine.UI.Image dayTag = VNTheme.CreatePanel("MiniDayTag", hudContainer, VNTheme.IndigoBloom, VNTheme.OutlinedPillSprite, false);
            dayTag.rectTransform.anchorMin = new Vector2(0.5f, 0f);
            dayTag.rectTransform.anchorMax = new Vector2(0.5f, 0f);
            dayTag.rectTransform.pivot = new Vector2(0.5f, 0f);
            dayTag.rectTransform.anchoredPosition = new Vector2(0f, 0f);
            dayTag.rectTransform.sizeDelta = new Vector2(96f, 30f);

            hudMiniDayTag = VNTheme.CreateText("Txt", dayTag.transform, "DAY 1", 15, VNTheme.PetalFrost, TextAnchor.MiddleCenter, true, false);
            VNTheme.StretchFull(hudMiniDayTag.rectTransform, 6f, 2f, 6f, 2f);
        }

        public void SetHudVisible(bool visible)
        {
            if (hudRoot != null) hudRoot.SetActive(visible);
            if (visible) RefreshHudImmediate();
        }

        public void RefreshHudImmediate()
        {
            if (liveState == null) return;
            if (hudMiniDayTag != null) hudMiniDayTag.text = $"DAY {liveState.day}";
            if (notesModalRoot != null && notesModalRoot.activeSelf) RefreshNotesModalContents();
        }

        // =====================================================================
        // 3. BUKU CATATAN KEVIN (STATUS, LOVE HEART ICON ONLY, & OBJEKTIF)
        // =====================================================================

        private void BuildNotesObjectiveModal(Transform parent)
        {
            RectTransform body = CreateModalShell(parent, "NotesObjectiveModal", "BUKU CATATAN — STATUS & OBJEKTIF", 1040f, 700f, out notesModalRoot, () =>
            {
                notesModalRoot.SetActive(false);
                UpdateModalBlock();
            });

            UnityEngine.UI.VerticalLayoutGroup vl = body.gameObject.AddComponent<UnityEngine.UI.VerticalLayoutGroup>();
            vl.spacing = 18f;
            vl.childControlWidth = true;
            vl.childControlHeight = false;
            vl.childForceExpandWidth = true;

            // Day & Time-Slot Header Strip
            UnityEngine.UI.Image dayStrip = VNTheme.CreatePanel("DaySlotStrip", body, VNTheme.IndigoBloom, VNTheme.OutlinedPillSprite, false);
            dayStrip.rectTransform.sizeDelta = new Vector2(0f, 52f);
            notesDaySlotBadge = VNTheme.CreateText("Txt", dayStrip.transform, "DAY 1 / 7  •  Slot 1 • Pagi–Siang", 22, VNTheme.PetalFrost, TextAnchor.MiddleCenter, true, false);
            VNTheme.StretchFull(notesDaySlotBadge.rectTransform, 20f, 4f, 20f, 4f);

            // 3 Visual Status Cards Row (Uang | Progres Skripsi | Love Meter Heart Icon Only!)
            RectTransform statRow = VNTheme.CreateRect("StatCardsRow", body);
            statRow.sizeDelta = new Vector2(0f, 210f);
            UnityEngine.UI.HorizontalLayoutGroup sh = statRow.gameObject.AddComponent<UnityEngine.UI.HorizontalLayoutGroup>();
            sh.spacing = 18f;
            sh.childControlWidth = true;
            sh.childControlHeight = true;
            sh.childForceExpandWidth = true;
            sh.childForceExpandHeight = true;

            // Card A: Uang (dengan icon_uang.png)
            UnityEngine.UI.Image moneyCard = VNTheme.CreatePanel("MoneyCard", statRow, VNTheme.PetalFrost, VNTheme.OutlinedCardSprite, false);
            VNTheme.AddHardShadow(moneyCard.gameObject, 4f, -5f);
            UnityEngine.UI.Text mCap = VNTheme.CreateText("Cap", moneyCard.transform, "KEUANGAN", 16, VNTheme.IndigoBloom, TextAnchor.UpperCenter, true, false);
            VNTheme.StretchFull(mCap.rectTransform, 14f, 168f, 14f, 14f);

            UnityEngine.UI.Image mIcon = VNTheme.CreatePanel("MoneyIcon", moneyCard.transform, Color.white, null, false);
            mIcon.preserveAspect = true;
            mIcon.rectTransform.anchorMin = new Vector2(0.5f, 0.58f);
            mIcon.rectTransform.anchorMax = new Vector2(0.5f, 0.58f);
            mIcon.rectTransform.sizeDelta = new Vector2(106f, 48f);
            Sprite mSpr = VNAssetRegistry.LoadHudIcon("uang");
            if (mSpr != null) mIcon.sprite = mSpr;

            notesMoneyVal = VNTheme.CreateText("Val", moneyCard.transform, "Rp200.000", 30, VNTheme.InkBlack, TextAnchor.MiddleCenter, true, false);
            VNTheme.StretchFull(notesMoneyVal.rectTransform, 12f, 44f, 12f, 118f);

            notesMoneyTarget = VNTheme.CreateText("Sub", moneyCard.transform, "Target >= Rp400.000", 16, VNTheme.TextMutedLight, TextAnchor.LowerCenter, true, false);
            VNTheme.StretchFull(notesMoneyTarget.rectTransform, 12f, 14f, 12f, 168f);

            // Card B: Progres Skripsi
            UnityEngine.UI.Image thesisCard = VNTheme.CreatePanel("ThesisCard", statRow, VNTheme.PetalFrost, VNTheme.OutlinedCardSprite, false);
            VNTheme.AddHardShadow(thesisCard.gameObject, 4f, -5f);
            UnityEngine.UI.Text tCap = VNTheme.CreateText("Cap", thesisCard.transform, "PROGRES SKRIPSI", 16, VNTheme.IndigoBloom, TextAnchor.UpperCenter, true, false);
            VNTheme.StretchFull(tCap.rectTransform, 14f, 168f, 14f, 14f);

            notesThesisVal = VNTheme.CreateText("Val", thesisCard.transform, "10%", 42, VNTheme.IndigoBloom, TextAnchor.MiddleCenter, true, false);
            VNTheme.StretchFull(notesThesisVal.rectTransform, 12f, 82f, 12f, 44f);

            UnityEngine.UI.Image tTrack = VNTheme.CreatePanel("Track", thesisCard.transform, new Color(0.86f, 0.78f, 0.84f, 1f), VNTheme.OutlinedPillSprite, false);
            tTrack.rectTransform.anchorMin = new Vector2(0.10f, 0.25f);
            tTrack.rectTransform.anchorMax = new Vector2(0.90f, 0.37f);
            tTrack.rectTransform.offsetMin = Vector2.zero;
            tTrack.rectTransform.offsetMax = Vector2.zero;
            notesThesisFill = VNTheme.CreatePanel("Fill", tTrack.transform, VNTheme.IndigoBloom, VNTheme.RoundedPillSprite, false);
            notesThesisFill.rectTransform.anchorMin = Vector2.zero;
            notesThesisFill.rectTransform.anchorMax = new Vector2(0.1f, 1f);
            notesThesisFill.rectTransform.offsetMin = new Vector2(3f, 3f);
            notesThesisFill.rectTransform.offsetMax = new Vector2(-3f, -3f);

            UnityEngine.UI.Text tSub = VNTheme.CreateText("Sub", thesisCard.transform, "Target: 100% (+18%/sesi)", 16, VNTheme.TextMutedLight, TextAnchor.LowerCenter, true, false);
            VNTheme.StretchFull(tSub.rectTransform, 12f, 14f, 12f, 168f);

            // Card C: Love Meter Alya (100% DIGANTI LOVE HEART ICON — TANPA PROGRESS BAR!)
            UnityEngine.UI.Image loveCard = VNTheme.CreatePanel("LoveCard", statRow, VNTheme.PetalFrost, VNTheme.OutlinedCardSprite, false);
            VNTheme.AddHardShadow(loveCard.gameObject, 4f, -5f);
            UnityEngine.UI.Text lCap = VNTheme.CreateText("Cap", loveCard.transform, "HUBUNGAN ALYA", 16, VNTheme.AccentRose, TextAnchor.UpperCenter, true, false);
            VNTheme.StretchFull(lCap.rectTransform, 14f, 168f, 14f, 14f);

            notesLoveHeartIcon = VNTheme.CreatePanel("LoveHeartIcon", loveCard.transform, Color.white, null, false);
            notesLoveHeartIcon.preserveAspect = true;
            notesLoveHeartIcon.rectTransform.anchorMin = new Vector2(0.5f, 0.56f);
            notesLoveHeartIcon.rectTransform.anchorMax = new Vector2(0.5f, 0.56f);
            notesLoveHeartIcon.rectTransform.sizeDelta = new Vector2(96f, 96f);

            notesLoveVal = VNTheme.CreateText("Val", loveCard.transform, "40%", 24, VNTheme.InkBlack, TextAnchor.LowerCenter, true, false);
            VNTheme.StretchFull(notesLoveVal.rectTransform, 12f, 38f, 12f, 140f);

            notesLoveStatus = VNTheme.CreateText("Status", loveCard.transform, "Perlu Perhatian", 15, VNTheme.AccentRose, TextAnchor.LowerCenter, true, false);
            VNTheme.StretchFull(notesLoveStatus.rectTransform, 12f, 12f, 12f, 170f);

            // Cozy Dry Sage Notebook Checklist Box
            UnityEngine.UI.Image memoBox = VNTheme.CreatePanel("MemoChecklist", body, VNTheme.SageCard, VNTheme.OutlinedCardSprite, false);
            memoBox.rectTransform.sizeDelta = new Vector2(0f, 250f);

            UnityEngine.UI.Text rulesTxt = VNTheme.CreateText(
                "RulesTxt",
                memoBox.transform,
                "<b>CATATAN TARGET DAY 7 & ATURAN PERMAINAN:</b>\n" +
                "• <b>Good Ending:</b> Uang >= Rp400.000, Skripsi 100%, dan Love Alya >= 50% (Love 100% membuka bonus melamar!).\n" +
                "• <b>2 Slot Waktu/Hari (Day 1–6):</b> Pagi–Siang & Sore–Malam. Jika Skripsi sudah <b>100%</b>, aktivitas Skripsi otomatis terkunci.\n" +
                "• <b>Kerja Paruh Waktu:</b> Kurir & Barista sama-sama memberi <b>+Rp75.000</b>.\n" +
                "• <b>Hangout:</b> Warnet khusus Slot 1 (<b>-Rp30.000</b>); Karaoke khusus Slot 2 (<b>Rp0</b>, namun Slot 1 besok hangus!).\n" +
                "• <b>Date Alya (Day 2 & Day 5 Slot 2):</b> Terima (-Rp30.000, +30% Love) atau Tolak (-20% Love).",
                19,
                VNTheme.InkBlack,
                TextAnchor.UpperLeft,
                false,
                false
            );
            rulesTxt.lineSpacing = 1.32f;
            VNTheme.StretchFull(rulesTxt.rectTransform, 26f, 16f, 26f, 18f);
        }

        public void OpenNotesModal()
        {
            RefreshNotesModalContents();
            notesModalRoot.SetActive(true);
            UpdateModalBlock();
        }

        private void RefreshNotesModalContents()
        {
            if (liveState == null || notesDaySlotBadge == null) return;

            notesDaySlotBadge.text = $"DAY {liveState.day} / 7  •  {GameState.GetSlotName(liveState.currentSlot)}  —  {GameState.GetDaySubtitle(liveState.day)}";

            bool moneyOk = liveState.money >= GameConfig.TargetMoney;
            notesMoneyVal.text = GameState.FormatRupiah(liveState.money);
            notesMoneyVal.color = moneyOk ? VNTheme.SageDeep : VNTheme.InkBlack;
            notesMoneyTarget.text = moneyOk ? "✓ Target Rp400.000 Tercapai!" : "Target >= Rp400.000";
            notesMoneyTarget.color = moneyOk ? VNTheme.SageDeep : VNTheme.TextMutedLight;

            bool thesisOk = liveState.thesis >= GameConfig.TargetThesis;
            notesThesisVal.text = $"{liveState.thesis}%";
            notesThesisVal.color = thesisOk ? VNTheme.SageDeep : VNTheme.IndigoBloom;
            notesThesisFill.color = thesisOk ? VNTheme.SageDeep : VNTheme.IndigoBloom;
            notesThesisFill.rectTransform.anchorMax = new Vector2(Mathf.Clamp01(liveState.thesis / 100f), 1f);

            Sprite heartSpr = VNAssetRegistry.GetLoveHudIcon(liveState.love);
            if (heartSpr != null) notesLoveHeartIcon.sprite = heartSpr;
            notesLoveVal.text = $"{liveState.love}%";
            notesLoveStatus.text = VNAssetRegistry.GetLoveStatusLabel(liveState.love);
            notesLoveStatus.color = liveState.love >= GameConfig.TargetLoveGood ? VNTheme.AccentRose : VNTheme.AccentDanger;
        }

        // =====================================================================
        // 4. TOAST NOTIFICATION (Tactile Ink/Petal Pill)
        // =====================================================================

        private void BuildToast(Transform parent)
        {
            UnityEngine.UI.Image bg = VNTheme.CreatePanel("StatusToast", parent, VNTheme.InkBlack, VNTheme.OutlinedPillSprite, false);
            toastRect = bg.rectTransform;
            toastRect.anchorMin = new Vector2(0.5f, 1f);
            toastRect.anchorMax = new Vector2(0.5f, 1f);
            toastRect.pivot = new Vector2(0.5f, 1f);
            toastRect.anchoredPosition = new Vector2(0f, -28f);
            toastRect.sizeDelta = new Vector2(760f, 60f);
            VNTheme.AddHardShadow(bg.gameObject, 4f, -5f);

            toastGroup = bg.gameObject.AddComponent<CanvasGroup>();
            toastGroup.alpha = 0f;
            toastGroup.blocksRaycasts = false;

            toastAccent = VNTheme.CreatePanel("Dot", toastRect, VNTheme.Violet, VNTheme.SoftCircleSprite, false);
            toastAccent.type = UnityEngine.UI.Image.Type.Simple;
            toastAccent.rectTransform.anchorMin = new Vector2(0f, 0.5f);
            toastAccent.rectTransform.anchorMax = new Vector2(0f, 0.5f);
            toastAccent.rectTransform.anchoredPosition = new Vector2(30f, 0f);
            toastAccent.rectTransform.sizeDelta = new Vector2(18f, 18f);

            toastText = VNTheme.CreateText("ToastText", toastRect, "", 22, VNTheme.PetalFrost, TextAnchor.MiddleLeft, true, false);
            VNTheme.StretchFull(toastText.rectTransform, 52f, 6f, 26f, 6f);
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

            float w = Mathf.Clamp(message.Length * 13f + 108f, 500f, 1080f);
            toastRect.sizeDelta = new Vector2(w, 60f);

            float t = 0f;
            while (t < 0.25f)
            {
                t += Time.unscaledDeltaTime;
                float p = Mathf.SmoothStep(0f, 1f, t / 0.25f);
                toastGroup.alpha = p;
                toastRect.anchoredPosition = new Vector2(0f, Mathf.Lerp(-8f, -28f, p));
                yield return null;
            }

            yield return new WaitForSecondsRealtime(2.35f);

            t = 0f;
            while (t < 0.28f)
            {
                t += Time.unscaledDeltaTime;
                float p = Mathf.Clamp01(t / 0.28f);
                toastGroup.alpha = 1f - p;
                toastRect.anchoredPosition = new Vector2(0f, Mathf.Lerp(-28f, -10f, p));
                yield return null;
            }
            toastGroup.alpha = 0f;
            toastRoutine = null;
        }

        // =====================================================================
        // 5. DAY TRANSITION CALENDAR NOTEBOOK BANNER
        // =====================================================================

        private void BuildDayBanner(Transform parent)
        {
            UnityEngine.UI.Image bg = VNTheme.CreatePanel("DayBanner", parent, new Color(0.0f, 0.065f, 0.062f, 0.94f), null, true);
            VNTheme.StretchFull(bg.rectTransform);
            bannerGroup = bg.gameObject.AddComponent<CanvasGroup>();
            bannerGroup.alpha = 0f;
            bannerGroup.blocksRaycasts = false;
            bg.gameObject.SetActive(false);

            // Notebook Calendar Page Card
            UnityEngine.UI.Image card = VNTheme.CreatePanel("CalendarCard", bg.transform, VNTheme.PetalFrost, VNTheme.OutlinedCardSprite, false);
            card.rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
            card.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
            card.rectTransform.sizeDelta = new Vector2(780f, 360f);
            VNTheme.AddHardShadow(card.gameObject, 10f, -12f);

            // Top Indigo Bloom calendar header band
            UnityEngine.UI.Image topBand = VNTheme.CreatePanel("TopBand", card.transform, VNTheme.IndigoBloom, null, false);
            topBand.rectTransform.anchorMin = new Vector2(0f, 1f);
            topBand.rectTransform.anchorMax = new Vector2(1f, 1f);
            topBand.rectTransform.pivot = new Vector2(0.5f, 1f);
            topBand.rectTransform.anchoredPosition = new Vector2(0f, -4f);
            topBand.rectTransform.sizeDelta = new Vector2(-10f, 64f);

            UnityEngine.UI.Text brand = VNTheme.CreateText("Brand", topBand.transform, "B O J O N G S O A N G   S T O R Y", 20, VNTheme.PetalFrost, TextAnchor.MiddleCenter, true, false);
            VNTheme.StretchFull(brand.rectTransform);

            bannerTitle = VNTheme.CreateText("Title", card.transform, "DAY 1", 82, VNTheme.InkBlack, TextAnchor.MiddleCenter, true, false);
            VNTheme.StretchFull(bannerTitle.rectTransform, 24f, 128f, 24f, 84f);

            UnityEngine.UI.Image rule = VNTheme.CreatePanel("Rule", card.transform, VNTheme.DrySage, null, false);
            rule.rectTransform.anchorMin = new Vector2(0.5f, 0.34f);
            rule.rectTransform.anchorMax = new Vector2(0.5f, 0.34f);
            rule.rectTransform.sizeDelta = new Vector2(280f, 6f);

            bannerSub = VNTheme.CreateText("Sub", card.transform, "Awal Perjuangan", 30, VNTheme.IndigoBloom, TextAnchor.MiddleCenter, true, false);
            VNTheme.StretchFull(bannerSub.rectTransform, 32f, 24f, 32f, 242f);
        }

        public IEnumerator ShowDayBanner(string title, string subtitle, float holdSeconds = 1.7f)
        {
            bannerTitle.text = title;
            bannerSub.text = subtitle;
            bannerGroup.gameObject.SetActive(true);
            bannerGroup.blocksRaycasts = true;

            float t = 0f;
            while (t < 0.42f)
            {
                t += Time.unscaledDeltaTime;
                bannerGroup.alpha = Mathf.SmoothStep(0f, 1f, t / 0.42f);
                yield return null;
            }
            bannerGroup.alpha = 1f;

            yield return new WaitForSecondsRealtime(holdSeconds);

            t = 0f;
            while (t < 0.42f)
            {
                t += Time.unscaledDeltaTime;
                bannerGroup.alpha = 1f - Mathf.SmoothStep(0f, 1f, t / 0.42f);
                yield return null;
            }
            bannerGroup.alpha = 0f;
            bannerGroup.blocksRaycasts = false;
            bannerGroup.gameObject.SetActive(false);
        }

        // =====================================================================
        // 6. ACTIVITY SELECTOR — POLAROID LOCATION THUMBNAIL CARDS!
        // =====================================================================

        private void BuildActivitySelector(Transform parent)
        {
            UnityEngine.UI.Image dim = VNTheme.CreatePanel("ActivitySelector", parent, VNTheme.BackdropDim, null, true);
            VNTheme.StretchFull(dim.rectTransform);
            activityRoot = dim.gameObject;

            UnityEngine.UI.Image cardFrame = VNTheme.CreatePanel("ActivityFrame", dim.transform, VNTheme.PetalPaper, VNTheme.OutlinedCardSprite, true);
            cardFrame.rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
            cardFrame.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
            cardFrame.rectTransform.sizeDelta = new Vector2(1540f, 860f);
            VNTheme.AddHardShadow(cardFrame.gameObject, 10f, -12f);

            UnityEngine.UI.VerticalLayoutGroup vlg = cardFrame.gameObject.AddComponent<UnityEngine.UI.VerticalLayoutGroup>();
            vlg.padding = new RectOffset(44, 44, 32, 32);
            vlg.spacing = 14f;
            vlg.childControlWidth = true;
            vlg.childControlHeight = false;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            activityHeader = VNTheme.CreateText("Header", cardFrame.transform, "PILIH AKTIVITAS", 34, VNTheme.IndigoBloom, TextAnchor.MiddleLeft, true, false);
            activityHeader.rectTransform.sizeDelta = new Vector2(0f, 44f);

            UnityEngine.UI.Text sub = VNTheme.CreateText("Sub", cardFrame.transform, "Pilih tujuan Kevin hari ini — aktivitas yang sama boleh dipilih di kedua slot.", 20, VNTheme.TextMutedLight, TextAnchor.MiddleLeft, false, false);
            sub.rectTransform.sizeDelta = new Vector2(0f, 28f);

            UnityEngine.UI.Image div = VNTheme.CreatePanel("Div", cardFrame.transform, VNTheme.DrySage, null, false);
            div.rectTransform.sizeDelta = new Vector2(0f, 4f);

            activityGrid = VNTheme.CreateRect("Grid", cardFrame.transform);
            activityGrid.sizeDelta = new Vector2(1452f, 676f);

            UnityEngine.UI.GridLayoutGroup grid = activityGrid.gameObject.AddComponent<UnityEngine.UI.GridLayoutGroup>();
            grid.cellSize = new Vector2(710f, 208f);
            grid.spacing = new Vector2(26f, 20f);
            grid.constraint = UnityEngine.UI.GridLayoutGroup.Constraint.FixedColumnCount;
            grid.constraintCount = 2;

            activityRoot.SetActive(false);
        }

        public IEnumerator ShowActivitySelector(int dayNum, int slotNum, Action<ActivityType> onPicked)
        {
            if (dialogueUI != null) dialogueUI.SetDialogueVisible(false);
            activityHeader.text = $"AGENDA BOJONGSOANG — DAY {dayNum} ({GameState.GetSlotName(slotNum)})";

            for (int i = activityGrid.childCount - 1; i >= 0; i--)
            {
                Destroy(activityGrid.GetChild(i).gameObject);
            }

            ActivityType? selected = null;

            bool thesisMax = liveState.IsThesisCompleted();
            AddLocationActivityCard(
                "Progres Skripsi",
                thesisMax ? "100% SELESAI • TERKUNCI" : "+18% Skripsi",
                thesisMax
                    ? "Skripsi sudah mencapai 100% dan tuntas! Aktivitas ini tidak dapat dipilih lagi."
                    : "Kerjakan revisi di kos atau bimbingan dosen di kampus.",
                thesisMax ? "Status: Siap Sidang • Pilih aktivitas lain" : "Biaya: Rp0  •  Slot 1 & 2",
                "kampus",
                thesisMax ? VNTheme.SageDeep : VNTheme.IndigoBloom,
                !thesisMax,
                () => selected = ActivityType.Skripsi
            );

            AddLocationActivityCard(
                "Kerja – Barista",
                "+Rp75.000",
                "Ambil shift meracik kopi di kafe sekitar Bojongsoang.",
                "Lokasi: Kafe Bojongsoang",
                "kafe_barista",
                VNTheme.SageDeep,
                true,
                () => selected = ActivityType.Barista
            );

            AddLocationActivityCard(
                "Kerja – Kurir",
                "+Rp75.000",
                "Antar pesanan makanan & paket keliling area kampus.",
                "Lokasi: Jalanan Bojongsoang",
                "jalan_kurir",
                VNTheme.SageDeep,
                true,
                () => selected = ActivityType.Kurir
            );

            bool warnetOk = slotNum == 1 && liveState.CanAffordWarnet();
            string warnetDesc = slotNum != 1
                ? "Terkunci — Hanya tersedia pada Slot 1 (Pagi–Siang)."
                : (warnetOk
                    ? "Mabar game bareng Jonathan buat melepas penat."
                    : (liveState.dateScheduledToday && liveState.CanAfford(GameConfig.CostWarnet)
                        ? "Sisakan Rp30.000 untuk Date bersama Alya hari ini!"
                        : "Saldo tidak mencukupi (butuh Rp30.000)."));

            AddLocationActivityCard(
                "Hangout – Warnet",
                "-Rp30.000 • Slot 1",
                warnetDesc,
                "Lokasi: Warnet Bareng Jonathan",
                "warnet",
                VNTheme.AccentDanger,
                warnetOk,
                () => selected = ActivityType.Warnet
            );

            bool karaokeOk = slotNum == 2;
            AddLocationActivityCard(
                "Hangout – Karaoke",
                "Rp0 • Tidur Larut",
                karaokeOk
                    ? "Nyanyi santai di kos Radit. Peringatan: Slot 1 besok hangus!"
                    : "Terkunci — Hanya tersedia pada Slot 2 (Sore–Malam).",
                "Tidak mengubah Uang / Skripsi / Love",
                "kos_radit",
                VNTheme.IndigoBloom,
                karaokeOk,
                () => selected = ActivityType.Karaoke
            );

            // 6th Slot: Cozy Dry Sage Sticky-Note Status Card (with Heart Icon & Money Icon!)
            UnityEngine.UI.Image memoCard = VNTheme.CreatePanel("QuickMemoCard", activityGrid, VNTheme.SageCard, VNTheme.OutlinedCardSprite, false);
            VNTheme.AddHardShadow(memoCard.gameObject, 4f, -5f);

            UnityEngine.UI.Text mTitle = VNTheme.CreateText("T", memoCard.transform, "CATATAN STATUS KEVIN", 21, VNTheme.InkBlack, TextAnchor.UpperLeft, true, false);
            VNTheme.StretchFull(mTitle.rectTransform, 24f, 158f, 24f, 16f);

            UnityEngine.UI.Image mMoneyIcon = VNTheme.CreatePanel("MI", memoCard.transform, Color.white, null, false);
            mMoneyIcon.preserveAspect = true;
            mMoneyIcon.rectTransform.anchorMin = new Vector2(0f, 0.56f);
            mMoneyIcon.rectTransform.anchorMax = new Vector2(0f, 0.56f);
            mMoneyIcon.rectTransform.pivot = new Vector2(0f, 0.5f);
            mMoneyIcon.rectTransform.anchoredPosition = new Vector2(24f, 0f);
            mMoneyIcon.rectTransform.sizeDelta = new Vector2(60f, 28f);
            Sprite mSpr = VNAssetRegistry.LoadHudIcon("uang");
            if (mSpr != null) mMoneyIcon.sprite = mSpr;

            UnityEngine.UI.Text mStats = VNTheme.CreateText(
                "S",
                memoCard.transform,
                $"<b>{GameState.FormatRupiah(liveState.money)}</b>  (Target Rp400k)\nSkripsi: <b>{liveState.thesis}%</b>  (Target 100%)",
                20,
                VNTheme.InkBlack,
                TextAnchor.MiddleLeft,
                false,
                false
            );
            VNTheme.StretchFull(mStats.rectTransform, 96f, 64f, 160f, 54f);

            // Expressive Heart Icon on the right side of the memo card (NO progress bar!)
            UnityEngine.UI.Image mHeart = VNTheme.CreatePanel("HI", memoCard.transform, Color.white, null, false);
            mHeart.preserveAspect = true;
            mHeart.rectTransform.anchorMin = new Vector2(1f, 0.55f);
            mHeart.rectTransform.anchorMax = new Vector2(1f, 0.55f);
            mHeart.rectTransform.pivot = new Vector2(1f, 0.5f);
            mHeart.rectTransform.anchoredPosition = new Vector2(-34f, 0f);
            mHeart.rectTransform.sizeDelta = new Vector2(82f, 82f);
            Sprite hSpr = VNAssetRegistry.GetLoveHudIcon(liveState.love);
            if (hSpr != null) mHeart.sprite = hSpr;

            UnityEngine.UI.Text mFoot = VNTheme.CreateText("F", memoCard.transform, $"Love Alya: {liveState.love}%  •  Sisakan Rp30k untuk Date Day 2 & 5", 16, VNTheme.TextMutedLight, TextAnchor.LowerLeft, true, false);
            VNTheme.StretchFull(mFoot.rectTransform, 24f, 16f, 24f, 160f);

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

        private void AddLocationActivityCard(
            string title,
            string badge,
            string desc,
            string footer,
            string bgThumbKey,
            Color badgeBgColor,
            bool interactable,
            Action onClick)
        {
            UnityEngine.UI.Button btn = VNTheme.CreateStyledButton(
                "Card_" + title,
                activityGrid,
                "",
                24,
                interactable ? VNTheme.PetalFrost : VNTheme.SurfaceDisabled,
                interactable ? VNTheme.PetalHover : VNTheme.SurfaceDisabled,
                VNTheme.InkBlack,
                () => { PlayClick(); onClick?.Invoke(); },
                VNTheme.OutlinedCardSprite,
                TextAnchor.MiddleCenter,
                true,
                true
            );
            btn.interactable = interactable;

            RectTransform rt = btn.GetComponent<RectTransform>();

            // Polaroid Location Thumbnail framed in Ink Black on the left!
            UnityEngine.UI.Image thumbFrame = VNTheme.CreatePanel("ThumbFrame", rt, VNTheme.InkBlack, VNTheme.RoundedCardSprite, false);
            thumbFrame.rectTransform.anchorMin = new Vector2(0f, 0.5f);
            thumbFrame.rectTransform.anchorMax = new Vector2(0f, 0.5f);
            thumbFrame.rectTransform.pivot = new Vector2(0f, 0.5f);
            thumbFrame.rectTransform.anchoredPosition = new Vector2(18f, 0f);
            thumbFrame.rectTransform.sizeDelta = new Vector2(214f, 166f);

            UnityEngine.UI.Image thumbMask = VNTheme.CreatePanel("Mask", thumbFrame.transform, Color.white, null, false);
            VNTheme.StretchFull(thumbMask.rectTransform, 4f, 4f, 4f, 4f);
            thumbMask.gameObject.AddComponent<UnityEngine.UI.RectMask2D>();

            UnityEngine.UI.Image thumbImg = VNTheme.CreatePanel("Photo", thumbMask.transform, interactable ? Color.white : new Color(0.55f, 0.55f, 0.58f, 0.85f), null, false);
            VNTheme.StretchFull(thumbImg.rectTransform);
            Sprite bgSpr = VNAssetRegistry.LoadBackground(bgThumbKey);
            if (bgSpr != null)
            {
                thumbImg.sprite = bgSpr;
                UnityEngine.UI.AspectRatioFitter arf = thumbImg.gameObject.AddComponent<UnityEngine.UI.AspectRatioFitter>();
                arf.aspectMode = UnityEngine.UI.AspectRatioFitter.AspectMode.EnvelopeParent;
                arf.aspectRatio = bgSpr.rect.width / Mathf.Max(1f, bgSpr.rect.height);
            }

            // Right text content area
            UnityEngine.UI.Text tTitle = VNTheme.CreateText("Title", rt, title, 25, interactable ? VNTheme.IndigoBloom : VNTheme.TextDisabled, TextAnchor.UpperLeft, true, false);
            VNTheme.StretchFull(tTitle.rectTransform, 250f, 146f, 20f, 18f);

            // Reward / Cost Pill Badge
            UnityEngine.UI.Image badgePill = VNTheme.CreatePanel("BadgePill", rt, interactable ? badgeBgColor : VNTheme.TextDisabled, VNTheme.RoundedPillSprite, false);
            badgePill.rectTransform.anchorMin = new Vector2(0f, 1f);
            badgePill.rectTransform.anchorMax = new Vector2(0f, 1f);
            badgePill.rectTransform.pivot = new Vector2(0f, 1f);
            badgePill.rectTransform.anchoredPosition = new Vector2(250f, -54f);
            badgePill.rectTransform.sizeDelta = new Vector2(216f, 32f);
            UnityEngine.UI.Text tBadge = VNTheme.CreateText("BadgeTxt", badgePill.transform, badge, 16, VNTheme.PetalFrost, TextAnchor.MiddleCenter, true, false);
            VNTheme.StretchFull(tBadge.rectTransform, 10f, 2f, 10f, 2f);

            UnityEngine.UI.Text tDesc = VNTheme.CreateText("Desc", rt, desc, 18, interactable ? VNTheme.InkBlack : VNTheme.TextMutedLight, TextAnchor.UpperLeft, false, false);
            VNTheme.StretchFull(tDesc.rectTransform, 250f, 44f, 20f, 96f);

            UnityEngine.UI.Text tFoot = VNTheme.CreateText("Foot", rt, footer, 15, VNTheme.TextMutedLight, TextAnchor.LowerLeft, true, false);
            VNTheme.StretchFull(tFoot.rectTransform, 250f, 16f, 20f, 164f);
        }

        // =====================================================================
        // 7. ENDING SUMMARY SCREEN (With Love Heart Icon!)
        // =====================================================================

        private void BuildEndingSummary(Transform parent)
        {
            UnityEngine.UI.Image dim = VNTheme.CreatePanel("EndingSummaryScreen", parent, VNTheme.BackdropDim, null, true);
            VNTheme.StretchFull(dim.rectTransform);
            endingRoot = dim.gameObject;

            UnityEngine.UI.Image card = VNTheme.CreatePanel("EndingCard", dim.transform, VNTheme.PetalPaper, VNTheme.OutlinedCardSprite, true);
            card.rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
            card.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
            card.rectTransform.sizeDelta = new Vector2(1160f, 680f);
            VNTheme.AddHardShadow(card.gameObject, 10f, -12f);

            UnityEngine.UI.VerticalLayoutGroup vlg = card.gameObject.AddComponent<UnityEngine.UI.VerticalLayoutGroup>();
            vlg.padding = new RectOffset(56, 56, 40, 40);
            vlg.spacing = 16f;
            vlg.childAlignment = TextAnchor.UpperCenter;
            vlg.childControlWidth = true;
            vlg.childControlHeight = false;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            endingBadge = VNTheme.CreateText("Badge", card.transform, "★ GOOD ENDING ★", 23, VNTheme.IndigoBloom, TextAnchor.MiddleCenter, true, false);
            endingBadge.rectTransform.sizeDelta = new Vector2(0f, 34f);

            endingTitle = VNTheme.CreateText("Title", card.transform, "Good Ending", 44, VNTheme.InkBlack, TextAnchor.MiddleCenter, true, false);
            endingTitle.rectTransform.sizeDelta = new Vector2(0f, 60f);

            UnityEngine.UI.Image rule = VNTheme.CreatePanel("Rule", card.transform, VNTheme.DrySage, null, false);
            rule.rectTransform.sizeDelta = new Vector2(300f, 5f);

            endingDesc = VNTheme.CreateText("Desc", card.transform, "", 22, VNTheme.TextMutedLight, TextAnchor.MiddleCenter, false, false);
            endingDesc.rectTransform.sizeDelta = new Vector2(0f, 82f);

            // 3 Final Stats Cards
            RectTransform statsRow = VNTheme.CreateRect("StatsRow", card.transform);
            statsRow.sizeDelta = new Vector2(0f, 178f);
            UnityEngine.UI.HorizontalLayoutGroup sh = statsRow.gameObject.AddComponent<UnityEngine.UI.HorizontalLayoutGroup>();
            sh.spacing = 20f;
            sh.childControlWidth = true;
            sh.childControlHeight = true;
            sh.childForceExpandWidth = true;
            sh.childForceExpandHeight = true;

            CreateEndingStatCol(statsRow, "UANG AKHIR", out endMoneyVal, out endMoneySub);
            CreateEndingStatCol(statsRow, "PROGRES SKRIPSI", out endThesisVal, out endThesisSub);

            // Love Column with Heart Icon
            UnityEngine.UI.Image loveCol = VNTheme.CreatePanel("Col_Love", statsRow, VNTheme.PetalFrost, VNTheme.OutlinedCardSprite, false);
            UnityEngine.UI.Text lc = VNTheme.CreateText("Cap", loveCol.transform, "HUBUNGAN ALYA", 16, VNTheme.AccentRose, TextAnchor.UpperCenter, true, false);
            VNTheme.StretchFull(lc.rectTransform, 10f, 140f, 10f, 12f);

            endLoveIcon = VNTheme.CreatePanel("Heart", loveCol.transform, Color.white, null, false);
            endLoveIcon.preserveAspect = true;
            endLoveIcon.rectTransform.anchorMin = new Vector2(0.5f, 0.56f);
            endLoveIcon.rectTransform.anchorMax = new Vector2(0.5f, 0.56f);
            endLoveIcon.rectTransform.sizeDelta = new Vector2(72f, 72f);

            endLoveVal = VNTheme.CreateText("Val", loveCol.transform, "100%", 22, VNTheme.InkBlack, TextAnchor.LowerCenter, true, false);
            VNTheme.StretchFull(endLoveVal.rectTransform, 10f, 36f, 10f, 114f);

            endLoveSub = VNTheme.CreateText("Sub", loveCol.transform, "", 15, VNTheme.AccentRose, TextAnchor.LowerCenter, true, false);
            VNTheme.StretchFull(endLoveSub.rectTransform, 10f, 10f, 10f, 144f);

            AddSpacer(card.transform, 14f);

            RectTransform btnRow = VNTheme.CreateRect("BtnRow", card.transform);
            btnRow.sizeDelta = new Vector2(0f, 66f);
            UnityEngine.UI.HorizontalLayoutGroup bh = btnRow.gameObject.AddComponent<UnityEngine.UI.HorizontalLayoutGroup>();
            bh.spacing = 28f;
            bh.childAlignment = TextAnchor.MiddleCenter;
            bh.childControlWidth = false;
            bh.childControlHeight = true;

            UnityEngine.UI.Button replayBtn = VNTheme.CreateStyledButton(
                "ReplayBtn", btnRow, "Main Lagi", 25, VNTheme.IndigoBloom, VNTheme.IndigoDeep, VNTheme.PetalFrost,
                () =>
                {
                    PlayClick();
                    endingRoot.SetActive(false);
                    UpdateModalBlock();
                    OnStartNewGame?.Invoke();
                },
                VNTheme.OutlinedPillSprite
            );
            replayBtn.GetComponent<RectTransform>().sizeDelta = new Vector2(280f, 62f);

            UnityEngine.UI.Button homeBtn = VNTheme.CreateStyledButton(
                "HomeBtn", btnRow, "Kembali ke Main Menu", 25, VNTheme.PetalFrost, VNTheme.PetalHover, VNTheme.IndigoBloom,
                () =>
                {
                    PlayClick();
                    endingRoot.SetActive(false);
                    OnReturnToMainMenu?.Invoke();
                },
                VNTheme.OutlinedPillSprite
            );
            homeBtn.GetComponent<RectTransform>().sizeDelta = new Vector2(360f, 62f);

            endingRoot.SetActive(false);
        }

        private void CreateEndingStatCol(Transform parent, string cap, out UnityEngine.UI.Text valTxt, out UnityEngine.UI.Text subTxt)
        {
            UnityEngine.UI.Image col = VNTheme.CreatePanel("Col_" + cap, parent, VNTheme.PetalFrost, VNTheme.OutlinedCardSprite, false);
            UnityEngine.UI.Text c = VNTheme.CreateText("Cap", col.transform, cap, 16, VNTheme.IndigoBloom, TextAnchor.UpperCenter, true, false);
            VNTheme.StretchFull(c.rectTransform, 12f, 138f, 12f, 14f);

            valTxt = VNTheme.CreateText("Val", col.transform, "-", 36, VNTheme.InkBlack, TextAnchor.MiddleCenter, true, false);
            VNTheme.StretchFull(valTxt.rectTransform, 12f, 44f, 12f, 42f);

            subTxt = VNTheme.CreateText("Sub", col.transform, "", 16, VNTheme.TextMutedLight, TextAnchor.LowerCenter, true, false);
            VNTheme.StretchFull(subTxt.rectTransform, 12f, 14f, 12f, 136f);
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
                    endingBadge.text = "★ GOOD ENDING (TRUE — BONUS MELAMAR) ★";
                    endingBadge.color = VNTheme.AccentRose;
                    break;
                case EndingType.Good:
                    endingBadge.text = "✓ GOOD ENDING TERCAPAI";
                    endingBadge.color = VNTheme.SageDeep;
                    break;
                case EndingType.SuccessAtACost:
                case EndingType.HumbleNewBeginning:
                case EndingType.GraduatedWithLoss:
                    endingBadge.text = "◆ ENDING TERCAPAI (LULUS DENGAN KONSEKUENSI)";
                    endingBadge.color = VNTheme.IndigoBloom;
                    break;
                case EndingType.DropOut:
                    endingBadge.text = "✕ ENDING: DROP OUT";
                    endingBadge.color = VNTheme.AccentDanger;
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
            endMoneyVal.color = moneyOk ? VNTheme.SageDeep : VNTheme.AccentDanger;
            endMoneySub.text = moneyOk ? "✓ Target Rp400.000 Tercapai" : "✕ Target Rp400.000 Belum";
            endMoneySub.color = moneyOk ? VNTheme.SageDeep : VNTheme.AccentDanger;

            bool thesisOk = liveState.thesis >= GameConfig.TargetThesis;
            endThesisVal.text = $"{liveState.thesis}%";
            endThesisVal.color = thesisOk ? VNTheme.SageDeep : VNTheme.AccentDanger;
            endThesisSub.text = thesisOk ? "✓ Skripsi 100% Selesai" : "✕ Skripsi Belum 100%";
            endThesisSub.color = thesisOk ? VNTheme.SageDeep : VNTheme.AccentDanger;

            Sprite heartSpr = VNAssetRegistry.GetLoveHudIcon(liveState.love);
            if (heartSpr != null) endLoveIcon.sprite = heartSpr;
            endLoveVal.text = $"{liveState.love}%";
            endLoveSub.text = VNAssetRegistry.GetLoveStatusLabel(liveState.love);
            endLoveSub.color = liveState.love >= GameConfig.TargetLoveGood ? VNTheme.AccentRose : VNTheme.AccentDanger;

            endingRoot.SetActive(true);
            UpdateModalBlock();
        }

        // =====================================================================
        // 8. SHARED MODAL SHELL + BACKLOG, SAVE/LOAD, SETTINGS, ABOUT
        // =====================================================================

        private RectTransform CreateModalShell(Transform parent, string name, string title, float width, float height, out GameObject rootObj, Action onClose)
        {
            UnityEngine.UI.Image dim = VNTheme.CreatePanel(name, parent, VNTheme.BackdropDim, null, true);
            VNTheme.StretchFull(dim.rectTransform);
            rootObj = dim.gameObject;

            UnityEngine.UI.Image card = VNTheme.CreatePanel("ModalCard", dim.transform, VNTheme.PetalPaper, VNTheme.OutlinedCardSprite, true);
            card.rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
            card.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
            card.rectTransform.sizeDelta = new Vector2(width, height);
            VNTheme.AddHardShadow(card.gameObject, 10f, -12f);

            UnityEngine.UI.Text titleTxt = VNTheme.CreateText("ModalTitle", card.transform, title, 30, VNTheme.IndigoBloom, TextAnchor.MiddleLeft, true, false);
            titleTxt.rectTransform.anchorMin = new Vector2(0f, 1f);
            titleTxt.rectTransform.anchorMax = new Vector2(1f, 1f);
            titleTxt.rectTransform.pivot = new Vector2(0.5f, 1f);
            titleTxt.rectTransform.offsetMin = new Vector2(38f, -76f);
            titleTxt.rectTransform.offsetMax = new Vector2(-196f, -24f);

            UnityEngine.UI.Button closeBtn = VNTheme.CreateStyledButton(
                "CloseBtn", card.transform, "Tutup ✕", 19, VNTheme.InkBlack, VNTheme.IndigoBloom, VNTheme.PetalFrost,
                () => { PlayClick(); onClose?.Invoke(); },
                VNTheme.RoundedPillSprite, TextAnchor.MiddleCenter, true, false
            );
            RectTransform crt = closeBtn.GetComponent<RectTransform>();
            crt.anchorMin = new Vector2(1f, 1f);
            crt.anchorMax = new Vector2(1f, 1f);
            crt.pivot = new Vector2(1f, 1f);
            crt.anchoredPosition = new Vector2(-34f, -26f);
            crt.sizeDelta = new Vector2(138f, 44f);

            UnityEngine.UI.Image rule = VNTheme.CreatePanel("Rule", card.transform, VNTheme.DrySage, null, false);
            rule.rectTransform.anchorMin = new Vector2(0f, 1f);
            rule.rectTransform.anchorMax = new Vector2(1f, 1f);
            rule.rectTransform.pivot = new Vector2(0.5f, 1f);
            rule.rectTransform.anchoredPosition = new Vector2(0f, -86f);
            rule.rectTransform.sizeDelta = new Vector2(-72f, 4f);

            RectTransform body = VNTheme.CreateRect("Body", card.transform);
            VNTheme.StretchFull(body, 38f, 34f, 38f, 106f);

            rootObj.SetActive(false);
            return body;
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
                Destroy(backlogContent.GetChild(i).gameObject);

            IReadOnlyList<DialogueLogEntry> entries = dialogueUI != null ? dialogueUI.Backlog : null;
            if (entries == null || entries.Count == 0)
            {
                VNTheme.CreateText("Empty", backlogContent, "Belum ada riwayat dialog.", 22, VNTheme.TextMutedLight, TextAnchor.MiddleCenter, false, false);
            }
            else
            {
                for (int i = 0; i < entries.Count; i++)
                {
                    DialogueLogEntry e = entries[i];
                    UnityEngine.UI.Image item = VNTheme.CreatePanel($"Log_{i}", backlogContent, VNTheme.PetalFrost, VNTheme.OutlinedCardSprite, false);
                    UnityEngine.UI.VerticalLayoutGroup vl = item.gameObject.AddComponent<UnityEngine.UI.VerticalLayoutGroup>();
                    vl.padding = new RectOffset(20, 20, 12, 12);
                    vl.spacing = 4f;
                    vl.childControlWidth = true;
                    vl.childControlHeight = true;
                    vl.childForceExpandWidth = true;
                    vl.childForceExpandHeight = false;

                    UnityEngine.UI.Text spk = VNTheme.CreateText("Spk", item.transform, e.speaker, 19, e.speakerColor, TextAnchor.MiddleLeft, true, false);
                    spk.gameObject.AddComponent<UnityEngine.UI.LayoutElement>();
                    UnityEngine.UI.Text txt = VNTheme.CreateText("Txt", item.transform, e.text, 22, VNTheme.InkBlack, TextAnchor.UpperLeft, false, false);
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

        private void BuildSaveNamePromptModal(Transform parent)
        {
            UnityEngine.UI.Image dim = VNTheme.CreatePanel("SaveNamePromptModal", parent, VNTheme.BackdropDim, null, true);
            VNTheme.StretchFull(dim.rectTransform);
            saveNamePromptRoot = dim.gameObject;

            UnityEngine.UI.Image card = VNTheme.CreatePanel("PromptCard", dim.transform, VNTheme.PetalPaper, VNTheme.OutlinedCardSprite, true);
            card.rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
            card.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
            card.rectTransform.sizeDelta = new Vector2(720f, 356f);
            VNTheme.AddHardShadow(card.gameObject, 10f, -12f);

            UnityEngine.UI.VerticalLayoutGroup vl = card.gameObject.AddComponent<UnityEngine.UI.VerticalLayoutGroup>();
            vl.padding = new RectOffset(40, 40, 32, 32);
            vl.spacing = 14f;
            vl.childControlWidth = true;
            vl.childControlHeight = false;
            vl.childForceExpandWidth = true;

            saveNamePromptTitle = VNTheme.CreateText("Title", card.transform, "BERI NAMA SAVE — SLOT 1", 28, VNTheme.IndigoBloom, TextAnchor.MiddleLeft, true, false);
            saveNamePromptTitle.rectTransform.sizeDelta = new Vector2(0f, 38f);

            saveNamePromptSub = VNTheme.CreateText("Sub", card.transform, "Masukkan nama save pilihanmu agar mudah ditemukan saat Load.", 18, VNTheme.TextMutedLight, TextAnchor.MiddleLeft, false, false);
            saveNamePromptSub.rectTransform.sizeDelta = new Vector2(0f, 28f);

            // Tactile InputField box in Petal Frost + Ink Black outline
            UnityEngine.UI.Image inputBg = VNTheme.CreatePanel("SaveNameInput", card.transform, VNTheme.TextWhite, VNTheme.OutlinedCardSprite, true);
            inputBg.rectTransform.sizeDelta = new Vector2(0f, 64f);
            inputBg.gameObject.AddComponent<UnityEngine.UI.RectMask2D>();

            UnityEngine.UI.Text placeholderTxt = VNTheme.CreateText("Placeholder", inputBg.transform, "Contoh: Sebelum Date Alya Day 2...", 22, VNTheme.TextDisabled, TextAnchor.MiddleLeft, false, false);
            placeholderTxt.fontStyle = FontStyle.Italic;
            VNTheme.StretchFull(placeholderTxt.rectTransform, 20f, 6f, 20f, 6f);

            UnityEngine.UI.Text inputTxt = VNTheme.CreateText("Text", inputBg.transform, "", 24, VNTheme.InkBlack, TextAnchor.MiddleLeft, true, false);
            inputTxt.supportRichText = false;
            inputTxt.horizontalOverflow = HorizontalWrapMode.Overflow;
            inputTxt.verticalOverflow = VerticalWrapMode.Truncate;
            VNTheme.StretchFull(inputTxt.rectTransform, 20f, 6f, 20f, 6f);

            saveNameInput = inputBg.gameObject.AddComponent<UnityEngine.UI.InputField>();
            saveNameInput.targetGraphic = inputBg;
            saveNameInput.textComponent = inputTxt;
            saveNameInput.placeholder = placeholderTxt;
            saveNameInput.lineType = UnityEngine.UI.InputField.LineType.SingleLine;
            saveNameInput.characterLimit = 36;
            saveNameInput.customCaretColor = true;
            saveNameInput.caretColor = VNTheme.IndigoBloom;
            saveNameInput.caretWidth = 3;
            saveNameInput.selectionColor = new Color(1.0f, 0.627f, 0.992f, 0.45f);

            AddSpacer(card.transform, 10f);

            RectTransform btnRow = VNTheme.CreateRect("BtnRow", card.transform);
            btnRow.sizeDelta = new Vector2(0f, 60f);
            UnityEngine.UI.HorizontalLayoutGroup bh = btnRow.gameObject.AddComponent<UnityEngine.UI.HorizontalLayoutGroup>();
            bh.spacing = 20f;
            bh.childAlignment = TextAnchor.MiddleRight;
            bh.childControlWidth = false;
            bh.childControlHeight = true;

            UnityEngine.UI.Button cancelBtn = VNTheme.CreateStyledButton(
                "CancelBtn", btnRow, "Batal", 21, VNTheme.PetalFrost, VNTheme.PetalHover, VNTheme.InkBlack,
                () => { PlayClick(); CloseSaveNamePrompt(); },
                VNTheme.OutlinedPillSprite
            );
            cancelBtn.GetComponent<RectTransform>().sizeDelta = new Vector2(160f, 56f);

            UnityEngine.UI.Button confirmBtn = VNTheme.CreateStyledButton(
                "ConfirmSaveBtn", btnRow, "Simpan Save", 21, VNTheme.IndigoBloom, VNTheme.IndigoDeep, VNTheme.PetalFrost,
                () => { PlayClick(); ConfirmSaveWithCustomName(); },
                VNTheme.OutlinedPillSprite
            );
            confirmBtn.GetComponent<RectTransform>().sizeDelta = new Vector2(220f, 56f);

            saveNamePromptRoot.SetActive(false);
        }

        private void OpenSaveNamePrompt(int slotIdx, GameState existingSave)
        {
            pendingSaveSlot = slotIdx;
            saveNamePromptTitle.text = $"BERI NAMA SAVE — SLOT {slotIdx}";
            if (liveState != null)
            {
                saveNamePromptSub.text = $"Day {liveState.day} ({GameState.GetSlotName(liveState.currentSlot)})  •  {GameState.FormatRupiah(liveState.money)}  •  Skripsi {liveState.thesis}%";
            }

            string suggested = existingSave != null && !string.IsNullOrWhiteSpace(existingSave.saveName)
                ? existingSave.saveName
                : (liveState != null ? $"Day {liveState.day} - {GameState.GetDaySubtitle(liveState.day)}" : $"Save Slot {slotIdx}");

            saveNameInput.text = suggested;
            saveNamePromptRoot.SetActive(true);
            UpdateModalBlock();
            saveNameInput.ActivateInputField();
            saveNameInput.Select();
        }

        private void CloseSaveNamePrompt()
        {
            pendingSaveSlot = -1;
            if (saveNamePromptRoot != null) saveNamePromptRoot.SetActive(false);
            UpdateModalBlock();
        }

        private void ConfirmSaveWithCustomName()
        {
            if (pendingSaveSlot < 1 || liveState == null) return;
            string customName = saveNameInput != null ? saveNameInput.text.Trim() : "";
            int slotToSave = pendingSaveSlot;
            VNSaveManager.SaveSlot(slotToSave, liveState, customName);
            string displayName = string.IsNullOrWhiteSpace(customName) ? $"Slot {slotToSave}" : customName;
            CloseSaveNamePrompt();
            ShowToast($"Tersimpan: \"{displayName}\" (Slot {slotToSave})", VNTheme.DrySage);
            RefreshSaveLoadGrid();
        }

        public void OpenSaveLoadModal(bool saveMode)
        {
            isSaveMode = saveMode;
            saveLoadTitle.text = saveMode ? "SIMPAN PERMAINAN (SAVE — PILIH SLOT)" : "MUAT PERMAINAN (LOAD)";
            RefreshSaveLoadGrid();
            saveLoadModalRoot.SetActive(true);
            UpdateModalBlock();
        }

        private void RefreshSaveLoadGrid()
        {
            for (int i = saveLoadGrid.childCount - 1; i >= 0; i--)
                Destroy(saveLoadGrid.GetChild(i).gameObject);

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
                    canClick ? VNTheme.PetalFrost : VNTheme.SurfaceDisabled,
                    canClick ? VNTheme.PetalHover : VNTheme.SurfaceDisabled,
                    VNTheme.InkBlack,
                    () =>
                    {
                        PlayClick();
                        if (isSaveMode)
                        {
                            OpenSaveNamePrompt(slotIdx, saved);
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
                    VNTheme.OutlinedCardSprite
                );
                btn.interactable = canClick;

                RectTransform rt = btn.GetComponent<RectTransform>();

                // Compact Slot Pill Badge
                UnityEngine.UI.Image slotPill = VNTheme.CreatePanel("SlotPill", rt, hasData ? VNTheme.IndigoBloom : VNTheme.TextMutedLight, VNTheme.RoundedPillSprite, false);
                slotPill.rectTransform.anchorMin = new Vector2(0f, 1f);
                slotPill.rectTransform.anchorMax = new Vector2(0f, 1f);
                slotPill.rectTransform.pivot = new Vector2(0f, 1f);
                slotPill.rectTransform.anchoredPosition = new Vector2(20f, -16f);
                slotPill.rectTransform.sizeDelta = new Vector2(92f, 30f);
                UnityEngine.UI.Text pillTxt = VNTheme.CreateText("Txt", slotPill.transform, $"SLOT {slotIdx}", 15, VNTheme.PetalFrost, TextAnchor.MiddleCenter, true, false);
                VNTheme.StretchFull(pillTxt.rectTransform, 6f, 2f, 6f, 2f);

                string titleLabel = hasData
                    ? (!string.IsNullOrWhiteSpace(saved.saveName) ? saved.saveName : $"Save Slot {slotIdx}")
                    : "Slot Kosong";

                UnityEngine.UI.Text head = VNTheme.CreateText("Head", rt, titleLabel, 21, hasData ? VNTheme.IndigoBloom : VNTheme.TextMutedLight, TextAnchor.UpperLeft, true, false);
                VNTheme.StretchFull(head.rectTransform, 122f, 108f, 172f, 17f);

                UnityEngine.UI.Text timeTxt = VNTheme.CreateText("Time", rt, hasData ? saved.saveTimestamp : "Kosong", 15, VNTheme.TextMutedLight, TextAnchor.UpperRight, false, false);
                VNTheme.StretchFull(timeTxt.rectTransform, 320f, 110f, 20f, 20f);

                UnityEngine.UI.Text desc = VNTheme.CreateText(
                    "Desc",
                    rt,
                    hasData ? saved.summaryText : (isSaveMode ? "Klik untuk memberi nama & menyimpan progres di slot ini." : "Belum ada data tersimpan."),
                    18,
                    hasData ? VNTheme.InkBlack : VNTheme.TextDisabled,
                    TextAnchor.MiddleLeft,
                    false,
                    false
                );
                VNTheme.StretchFull(desc.rectTransform, 20f, 16f, 20f, 54f);
            }
        }

        private void BuildSettingsModal(Transform parent)
        {
            RectTransform body = CreateModalShell(parent, "SettingsModal", "PENGATURAN (OPTIONS)", 880f, 640f, out settingsModalRoot, () =>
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

            CreateSliderRow(body, "Volume Musik (BGM)", 0f, 1f, settings.bgmVolume, out bgmPctTxt, v =>
            {
                settings.bgmVolume = v;
                bgmPctTxt.text = $"{Mathf.RoundToInt(v * 100)}%";
                audioManager?.ApplySettings(settings);
            });

            CreateSliderRow(body, "Volume Efek Suara (SFX)", 0f, 1f, settings.sfxVolume, out sfxPctTxt, v =>
            {
                settings.sfxVolume = v;
                sfxPctTxt.text = $"{Mathf.RoundToInt(v * 100)}%";
                audioManager?.ApplySettings(settings);
            });

            CreateSliderRow(body, "Kecepatan Teks Dialog", 20f, 100f, settings.charsPerSecond, out speedValTxt, v =>
            {
                settings.charsPerSecond = v;
                speedValTxt.text = $"{Mathf.RoundToInt(v)} ch/s";
            });

            CreateSliderRow(body, "Jeda Mode Auto", 0.6f, 4.0f, settings.autoDelaySeconds, out autoValTxt, v =>
            {
                settings.autoDelaySeconds = v;
                autoValTxt.text = $"{v:0.1} dtk";
            });

            AddSpacer(body, 10f);

            RectTransform actionRow = VNTheme.CreateRect("ActionRow", body);
            actionRow.sizeDelta = new Vector2(0f, 60f);
            UnityEngine.UI.HorizontalLayoutGroup ah = actionRow.gameObject.AddComponent<UnityEngine.UI.HorizontalLayoutGroup>();
            ah.spacing = 18f;
            ah.childControlWidth = true;
            ah.childControlHeight = true;
            ah.childForceExpandWidth = true;
            ah.childForceExpandHeight = true;

            UnityEngine.UI.Button restartBtn = VNTheme.CreateStyledButton(
                "RestartSceneBtn",
                actionRow,
                "↺ Ulangi Adegan / Slot Ini",
                21,
                VNTheme.SageCard,
                VNTheme.DrySage,
                VNTheme.InkBlack,
                () =>
                {
                    PlayClick();
                    VNSaveManager.SaveSettings(settings);
                    settingsModalRoot.SetActive(false);
                    UpdateModalBlock();
                    OnRestartScene?.Invoke();
                },
                VNTheme.OutlinedPillSprite
            );
            restartSceneBtnObj = restartBtn.gameObject;

            UnityEngine.UI.Button retBtn = VNTheme.CreateStyledButton(
                "ReturnTitleBtn",
                actionRow,
                "Kembali ke Main Menu",
                21,
                VNTheme.IndigoBloom,
                VNTheme.IndigoDeep,
                VNTheme.PetalFrost,
                () =>
                {
                    PlayClick();
                    VNSaveManager.SaveSettings(settings);
                    settingsModalRoot.SetActive(false);
                    OnReturnToMainMenu?.Invoke();
                },
                VNTheme.OutlinedPillSprite
            );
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

            UnityEngine.UI.Text lbl = VNTheme.CreateText("Lbl", row, label, 22, VNTheme.InkBlack, TextAnchor.UpperLeft, true, false);
            VNTheme.StretchFull(lbl.rectTransform, 0f, 36f, 140f, 0f);

            valueText = VNTheme.CreateText("Val", row, "", 21, VNTheme.IndigoBloom, TextAnchor.UpperRight, true, false);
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

            UnityEngine.UI.Image bg = VNTheme.CreatePanel("Bg", sliderRt, VNTheme.DrySage, VNTheme.RoundedPillSprite, false);
            bg.rectTransform.anchorMin = new Vector2(0f, 0.25f);
            bg.rectTransform.anchorMax = new Vector2(1f, 0.75f);
            bg.rectTransform.offsetMin = Vector2.zero;
            bg.rectTransform.offsetMax = Vector2.zero;

            RectTransform fillArea = VNTheme.CreateRect("FillArea", sliderRt);
            VNTheme.StretchFull(fillArea, 0f, 6f, 0f, 6f);
            UnityEngine.UI.Image fill = VNTheme.CreatePanel("Fill", fillArea, VNTheme.IndigoBloom, VNTheme.RoundedPillSprite, false);
            VNTheme.StretchFull(fill.rectTransform);
            slider.fillRect = fill.rectTransform;

            RectTransform handleArea = VNTheme.CreateRect("HandleArea", sliderRt);
            VNTheme.StretchFull(handleArea, 10f, 0f, 10f, 0f);
            UnityEngine.UI.Image handle = VNTheme.CreatePanel("Handle", handleArea, VNTheme.InkBlack, VNTheme.RoundedPillSprite, true);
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
            if (restartSceneBtnObj != null) restartSceneBtnObj.SetActive(inGameplay);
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
                VNTheme.InkBlack,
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
