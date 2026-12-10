using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BojongsoangStory
{
    public class VNDialogueUI : MonoBehaviour
    {
        private CanvasGroup dialogueGroup;
        private RectTransform dialogueBox;
        private UnityEngine.UI.Image topAccentBar;
        private UnityEngine.UI.Image nameplateBg;
        private UnityEngine.UI.Image nameplateDot;
        private UnityEngine.UI.Text nameplateText;
        private UnityEngine.UI.Text dialogueText;
        private UnityEngine.UI.Text continueArrow;

        // Quick Toolbar Buttons
        private UnityEngine.UI.Text autoBtnLabel;
        private UnityEngine.UI.Text skipBtnLabel;

        // Fullscreen Click Catcher behind DialogueBox
        private UnityEngine.UI.Button advanceCatcher;

        // Choice Overlay
        private RectTransform choiceOverlay;
        private UnityEngine.UI.Text choicePromptText;
        private RectTransform choiceListContainer;

        // Smartphone Chat Overlay (Aesthetic WhatsApp/LINE VN Phone)
        private CanvasGroup phoneGroup;
        private RectTransform phoneFrame;
        private UnityEngine.UI.Text phoneContactName;
        private UnityEngine.UI.Image phoneAvatarCircle;
        private UnityEngine.UI.Text phoneAvatarLetter;
        private UnityEngine.UI.ScrollRect phoneScroll;
        private RectTransform phoneMessageContent;
        private bool phoneOpen;
        private CharacterId activeChatContact;

        // Playback State
        private bool isTyping;
        private bool advanceRequested;
        private bool uiHiddenByPlayer;
        private bool modalBlocking;
        private bool autoMode;
        private bool skipMode;
        private float arrowPhase;

        private VNAudioManager audioManager;
        private GameSettingsData settings;
        private readonly List<DialogueLogEntry> backlog = new List<DialogueLogEntry>();

        public IReadOnlyList<DialogueLogEntry> Backlog => backlog;
        public bool IsTyping => isTyping;

        // Callbacks wired by Bootstrap / ScreensUI
        public Action OnOpenLog;
        public Action OnOpenSave;
        public Action OnOpenLoad;
        public Action OnOpenSettings;

        public void Initialize(Transform parentCanvas, VNAudioManager audio, GameSettingsData gameSettings)
        {
            audioManager = audio;
            settings = gameSettings;

            BuildAdvanceCatcher(parentCanvas);
            BuildPhoneChatOverlay(parentCanvas);
            BuildDialogueBox(parentCanvas);
            BuildChoiceOverlay(parentCanvas);

            SetDialogueVisible(false);
            ClosePhoneImmediate();
        }

        public void SetModalBlocking(bool blocked)
        {
            modalBlocking = blocked;
        }

        public void ClearBacklog()
        {
            backlog.Clear();
        }

        public void ResetModes()
        {
            autoMode = false;
            skipMode = false;
            uiHiddenByPlayer = false;
            RefreshModeLabels();
        }

        private void BuildAdvanceCatcher(Transform parent)
        {
            UnityEngine.UI.Image catchImg = VNTheme.CreatePanel("DialogueClickCatcher", parent, new Color(0f, 0f, 0f, 0f), null, true);
            VNTheme.StretchFull(catchImg.rectTransform);
            advanceCatcher = catchImg.gameObject.AddComponent<UnityEngine.UI.Button>();
            advanceCatcher.transition = UnityEngine.UI.Selectable.Transition.None;
            advanceCatcher.onClick.AddListener(HandleAdvanceInput);
            catchImg.gameObject.SetActive(false);
        }

        private void BuildDialogueBox(Transform parent)
        {
            RectTransform root = VNTheme.CreateRect("DialogueRoot", parent);
            VNTheme.StretchFull(root);
            dialogueGroup = root.gameObject.AddComponent<CanvasGroup>();

            // Soft drop shadow behind dialogue box
            UnityEngine.UI.Image shadow = VNTheme.CreatePanel("DialogueShadow", root, new Color(0f, 0f, 0f, 0.45f), VNTheme.RoundedCardSprite, false);
            shadow.rectTransform.anchorMin = new Vector2(0.5f, 0f);
            shadow.rectTransform.anchorMax = new Vector2(0.5f, 0f);
            shadow.rectTransform.pivot = new Vector2(0.5f, 0f);
            shadow.rectTransform.anchoredPosition = new Vector2(0f, 22f);
            shadow.rectTransform.sizeDelta = new Vector2(1692f, 266f);

            // Main frosted glass dialogue panel
            UnityEngine.UI.Image boxImg = VNTheme.CreatePanel("DialogueBox", root, VNTheme.SurfaceGlass, VNTheme.BorderedGlassSprite, true);
            dialogueBox = boxImg.rectTransform;
            dialogueBox.anchorMin = new Vector2(0.5f, 0f);
            dialogueBox.anchorMax = new Vector2(0.5f, 0f);
            dialogueBox.pivot = new Vector2(0.5f, 0f);
            dialogueBox.anchoredPosition = new Vector2(0f, 30f);
            dialogueBox.sizeDelta = new Vector2(1680f, 258f);

            UnityEngine.UI.Button boxClick = boxImg.gameObject.AddComponent<UnityEngine.UI.Button>();
            boxClick.transition = UnityEngine.UI.Selectable.Transition.None;
            boxClick.onClick.AddListener(HandleAdvanceInput);

            // Warm luminous top accent line
            topAccentBar = VNTheme.CreatePanel("TopAccentBar", dialogueBox, VNTheme.AccentAmber, null, false);
            topAccentBar.rectTransform.anchorMin = new Vector2(0f, 1f);
            topAccentBar.rectTransform.anchorMax = new Vector2(1f, 1f);
            topAccentBar.rectTransform.pivot = new Vector2(0.5f, 1f);
            topAccentBar.rectTransform.anchoredPosition = new Vector2(0f, 0f);
            topAccentBar.rectTransform.sizeDelta = new Vector2(-44f, 3f);

            // Floating Pill Nameplate perched above top-left of dialogue box
            nameplateBg = VNTheme.CreatePanel("Nameplate", dialogueBox, VNTheme.SurfaceDeep, VNTheme.RoundedPillSprite, false);
            nameplateBg.rectTransform.anchorMin = new Vector2(0f, 1f);
            nameplateBg.rectTransform.anchorMax = new Vector2(0f, 1f);
            nameplateBg.rectTransform.pivot = new Vector2(0f, 0.5f);
            nameplateBg.rectTransform.anchoredPosition = new Vector2(44f, 4f);
            nameplateBg.rectTransform.sizeDelta = new Vector2(360f, 58f);

            UnityEngine.UI.Outline npOutline = nameplateBg.gameObject.AddComponent<UnityEngine.UI.Outline>();
            npOutline.effectColor = VNTheme.BorderGlow;
            npOutline.effectDistance = new Vector2(1.5f, -1.5f);

            // Accent status dot inside nameplate
            nameplateDot = VNTheme.CreatePanel("SpeakerDot", nameplateBg.transform, VNTheme.AccentAmber, VNTheme.SoftCircleSprite, false);
            nameplateDot.type = UnityEngine.UI.Image.Type.Simple;
            nameplateDot.rectTransform.anchorMin = new Vector2(0f, 0.5f);
            nameplateDot.rectTransform.anchorMax = new Vector2(0f, 0.5f);
            nameplateDot.rectTransform.anchoredPosition = new Vector2(28f, 0f);
            nameplateDot.rectTransform.sizeDelta = new Vector2(16f, 16f);

            nameplateText = VNTheme.CreateText("NameText", nameplateBg.transform, "Kevin", 28, VNTheme.TextPrimary, TextAnchor.MiddleLeft, true, true);
            VNTheme.StretchFull(nameplateText.rectTransform, 48f, 4f, 20f, 4f);

            // Dialogue body text (4.5:1+ contrast, generous padding)
            dialogueText = VNTheme.CreateText("DialogueText", dialogueBox, "", 31, VNTheme.TextPrimary, TextAnchor.UpperLeft, false, true);
            dialogueText.lineSpacing = 1.24f;
            VNTheme.StretchFull(dialogueText.rectTransform, 54f, 64f, 70f, 44f);

            // Bouncing continue triangle indicator
            continueArrow = VNTheme.CreateText("ContinueArrow", dialogueBox, "▼", 24, VNTheme.AccentAmber, TextAnchor.MiddleCenter, true, true);
            continueArrow.rectTransform.anchorMin = new Vector2(1f, 0f);
            continueArrow.rectTransform.anchorMax = new Vector2(1f, 0f);
            continueArrow.rectTransform.pivot = new Vector2(1f, 0f);
            continueArrow.rectTransform.anchoredPosition = new Vector2(-36f, 64f);
            continueArrow.rectTransform.sizeDelta = new Vector2(36f, 36f);
            continueArrow.gameObject.SetActive(false);

            // Classic Japanese VN Quick Toolbar along bottom-right
            RectTransform bar = VNTheme.CreateRect("QuickToolbar", dialogueBox);
            bar.anchorMin = new Vector2(1f, 0f);
            bar.anchorMax = new Vector2(1f, 0f);
            bar.pivot = new Vector2(1f, 0f);
            bar.anchoredPosition = new Vector2(-36f, 14f);
            bar.sizeDelta = new Vector2(680f, 38f);

            UnityEngine.UI.HorizontalLayoutGroup hlg = bar.gameObject.AddComponent<UnityEngine.UI.HorizontalLayoutGroup>();
            hlg.spacing = 10f;
            hlg.childAlignment = TextAnchor.MiddleRight;
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = true;
            hlg.childForceExpandHeight = true;

            autoBtnLabel = CreateQuickButton(bar, "AUTO", ToggleAuto);
            skipBtnLabel = CreateQuickButton(bar, "SKIP", ToggleSkip);
            CreateQuickButton(bar, "LOG", () => { PlayClick(); OnOpenLog?.Invoke(); });
            CreateQuickButton(bar, "SAVE", () => { PlayClick(); OnOpenSave?.Invoke(); });
            CreateQuickButton(bar, "LOAD", () => { PlayClick(); OnOpenLoad?.Invoke(); });
            CreateQuickButton(bar, "MENU", () => { PlayClick(); OnOpenSettings?.Invoke(); });
            CreateQuickButton(bar, "HIDE", ToggleHideUI);

            // Keyboard shortcut hint bottom-left
            UnityEngine.UI.Text hint = VNTheme.CreateText("HintText", dialogueBox, "Klik / Spasi: Lanjut   •   Klik Kanan: Sembunyikan UI", 16, VNTheme.TextMuted, TextAnchor.MiddleLeft, false, false);
            hint.rectTransform.anchorMin = new Vector2(0f, 0f);
            hint.rectTransform.anchorMax = new Vector2(0f, 0f);
            hint.rectTransform.pivot = new Vector2(0f, 0f);
            hint.rectTransform.anchoredPosition = new Vector2(54f, 18f);
            hint.rectTransform.sizeDelta = new Vector2(640f, 28f);
        }

        private UnityEngine.UI.Text CreateQuickButton(Transform parent, string label, Action onClick)
        {
            UnityEngine.UI.Button btn = VNTheme.CreateStyledButton(
                "Btn_" + label,
                parent,
                label,
                16,
                new Color(0.11f, 0.16f, 0.27f, 0.85f),
                new Color(0.22f, 0.30f, 0.46f, 0.96f),
                VNTheme.TextSecondary,
                onClick,
                VNTheme.RoundedPillSprite,
                TextAnchor.MiddleCenter,
                true
            );
            return btn.GetComponentInChildren<UnityEngine.UI.Text>();
        }

        private void BuildPhoneChatOverlay(Transform parent)
        {
            RectTransform phoneRoot = VNTheme.CreateRect("PhoneChatRoot", parent);
            VNTheme.StretchFull(phoneRoot);
            phoneGroup = phoneRoot.gameObject.AddComponent<CanvasGroup>();
            phoneGroup.alpha = 0f;
            phoneGroup.blocksRaycasts = false;

            // Sleek Smartphone Bezel anchored to right side above dialogue box
            UnityEngine.UI.Image phoneImg = VNTheme.CreatePanel("PhoneFrame", phoneRoot, VNTheme.ChatPhoneBg, VNTheme.BorderedGlassSprite, false);
            phoneFrame = phoneImg.rectTransform;
            phoneFrame.anchorMin = new Vector2(1f, 0.5f);
            phoneFrame.anchorMax = new Vector2(1f, 0.5f);
            phoneFrame.pivot = new Vector2(1f, 0.5f);
            phoneFrame.anchoredPosition = new Vector2(-58f, 108f);
            phoneFrame.sizeDelta = new Vector2(490f, 600f);

            UnityEngine.UI.Shadow phoneShadow = phoneFrame.gameObject.AddComponent<UnityEngine.UI.Shadow>();
            phoneShadow.effectColor = new Color(0f, 0f, 0f, 0.55f);
            phoneShadow.effectDistance = new Vector2(0f, -8f);

            // Top Contact Header
            UnityEngine.UI.Image header = VNTheme.CreatePanel("PhoneHeader", phoneFrame, new Color(0.09f, 0.13f, 0.24f, 0.98f), VNTheme.RoundedCardSprite, false);
            header.rectTransform.anchorMin = new Vector2(0f, 1f);
            header.rectTransform.anchorMax = new Vector2(1f, 1f);
            header.rectTransform.pivot = new Vector2(0.5f, 1f);
            header.rectTransform.anchoredPosition = new Vector2(0f, -10f);
            header.rectTransform.sizeDelta = new Vector2(-20f, 76f);

            phoneAvatarCircle = VNTheme.CreatePanel("AvatarCircle", header.transform, VNTheme.AccentRose, VNTheme.RoundedPillSprite, false);
            phoneAvatarCircle.rectTransform.anchorMin = new Vector2(0f, 0.5f);
            phoneAvatarCircle.rectTransform.anchorMax = new Vector2(0f, 0.5f);
            phoneAvatarCircle.rectTransform.anchoredPosition = new Vector2(42f, 0f);
            phoneAvatarCircle.rectTransform.sizeDelta = new Vector2(48f, 48f);

            phoneAvatarLetter = VNTheme.CreateText("AvatarLetter", phoneAvatarCircle.transform, "A", 24, Color.white, TextAnchor.MiddleCenter, true, false);
            VNTheme.StretchFull(phoneAvatarLetter.rectTransform);

            phoneContactName = VNTheme.CreateText("ContactName", header.transform, "Alya Kinanti", 23, VNTheme.TextPrimary, TextAnchor.MiddleLeft, true, false);
            phoneContactName.rectTransform.anchorMin = new Vector2(0f, 0.5f);
            phoneContactName.rectTransform.anchorMax = new Vector2(1f, 1f);
            phoneContactName.rectTransform.offsetMin = new Vector2(82f, -4f);
            phoneContactName.rectTransform.offsetMax = new Vector2(-16f, -6f);

            UnityEngine.UI.Text onlineSub = VNTheme.CreateText("OnlineSub", header.transform, "● Online  •  Bojongsoang Chat", 15, VNTheme.AccentEmerald, TextAnchor.MiddleLeft, false, false);
            onlineSub.rectTransform.anchorMin = new Vector2(0f, 0f);
            onlineSub.rectTransform.anchorMax = new Vector2(1f, 0.5f);
            onlineSub.rectTransform.offsetMin = new Vector2(82f, 6f);
            onlineSub.rectTransform.offsetMax = new Vector2(-16f, 2f);

            // ScrollRect for Chat Messages
            RectTransform scrollArea = VNTheme.CreateRect("ChatScroll", phoneFrame);
            scrollArea.anchorMin = Vector2.zero;
            scrollArea.anchorMax = Vector2.one;
            scrollArea.offsetMin = new Vector2(16f, 18f);
            scrollArea.offsetMax = new Vector2(-16f, -96f);

            phoneScroll = scrollArea.gameObject.AddComponent<UnityEngine.UI.ScrollRect>();
            phoneScroll.horizontal = false;
            phoneScroll.vertical = true;
            phoneScroll.movementType = UnityEngine.UI.ScrollRect.MovementType.Clamped;

            UnityEngine.UI.Image vpImg = VNTheme.CreatePanel("Viewport", scrollArea, new Color(1f, 1f, 1f, 0.01f), null, false);
            VNTheme.StretchFull(vpImg.rectTransform);
            vpImg.gameObject.AddComponent<UnityEngine.UI.RectMask2D>();
            phoneScroll.viewport = vpImg.rectTransform;

            phoneMessageContent = VNTheme.CreateRect("Content", vpImg.transform);
            phoneMessageContent.anchorMin = new Vector2(0f, 1f);
            phoneMessageContent.anchorMax = new Vector2(1f, 1f);
            phoneMessageContent.pivot = new Vector2(0.5f, 1f);
            phoneMessageContent.anchoredPosition = Vector2.zero;
            phoneMessageContent.sizeDelta = new Vector2(0f, 0f);

            UnityEngine.UI.VerticalLayoutGroup vlg = phoneMessageContent.gameObject.AddComponent<UnityEngine.UI.VerticalLayoutGroup>();
            vlg.spacing = 12f;
            vlg.padding = new RectOffset(6, 6, 8, 12);
            vlg.childAlignment = TextAnchor.UpperCenter;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            UnityEngine.UI.ContentSizeFitter csf = phoneMessageContent.gameObject.AddComponent<UnityEngine.UI.ContentSizeFitter>();
            csf.verticalFit = UnityEngine.UI.ContentSizeFitter.FitMode.PreferredSize;

            phoneScroll.content = phoneMessageContent;
        }

        private void BuildChoiceOverlay(Transform parent)
        {
            UnityEngine.UI.Image bg = VNTheme.CreatePanel("ChoiceOverlay", parent, new Color(0.015f, 0.025f, 0.06f, 0.62f), null, true);
            choiceOverlay = bg.rectTransform;
            VNTheme.StretchFull(choiceOverlay);

            RectTransform panel = VNTheme.CreateRect("ChoicePanel", choiceOverlay);
            panel.anchorMin = new Vector2(0.5f, 0.56f);
            panel.anchorMax = new Vector2(0.5f, 0.56f);
            panel.pivot = new Vector2(0.5f, 0.5f);
            panel.sizeDelta = new Vector2(1080f, 440f);

            UnityEngine.UI.VerticalLayoutGroup vlg = panel.gameObject.AddComponent<UnityEngine.UI.VerticalLayoutGroup>();
            vlg.spacing = 18f;
            vlg.childAlignment = TextAnchor.MiddleCenter;
            vlg.childControlWidth = true;
            vlg.childControlHeight = false;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            // Prompt Pill
            UnityEngine.UI.Image promptCard = VNTheme.CreatePanel("PromptCard", panel, VNTheme.SurfaceDeep, VNTheme.RoundedPillSprite, false);
            promptCard.rectTransform.sizeDelta = new Vector2(1080f, 64f);
            choicePromptText = VNTheme.CreateText("PromptText", promptCard.transform, "", 25, VNTheme.AccentGoldSoft, TextAnchor.MiddleCenter, true, true);
            VNTheme.StretchFull(choicePromptText.rectTransform, 28f, 6f, 28f, 6f);

            choiceListContainer = VNTheme.CreateRect("ChoiceList", panel);
            choiceListContainer.sizeDelta = new Vector2(1080f, 340f);
            UnityEngine.UI.VerticalLayoutGroup listVlg = choiceListContainer.gameObject.AddComponent<UnityEngine.UI.VerticalLayoutGroup>();
            listVlg.spacing = 16f;
            listVlg.childAlignment = TextAnchor.UpperCenter;
            listVlg.childControlWidth = true;
            listVlg.childControlHeight = false;
            listVlg.childForceExpandWidth = true;
            listVlg.childForceExpandHeight = false;

            choiceOverlay.gameObject.SetActive(false);
        }

        private void Update()
        {
            if (continueArrow != null && continueArrow.gameObject.activeSelf)
            {
                arrowPhase += Time.unscaledDeltaTime * 5.2f;
                float y = 64f + Mathf.Sin(arrowPhase) * 5f;
                continueArrow.rectTransform.anchoredPosition = new Vector2(-36f, y);
            }

            if (modalBlocking || dialogueGroup == null || dialogueGroup.alpha < 0.05f) return;

            bool spaceOrEnter = IsConfirmKeyPressed();
            bool rightClick = IsRightMousePressed();

            if (rightClick)
            {
                ToggleHideUI();
                return;
            }

            if (spaceOrEnter)
            {
                if (uiHiddenByPlayer)
                {
                    ToggleHideUI();
                }
                else if (!choiceOverlay.gameObject.activeSelf)
                {
                    HandleAdvanceInput();
                }
            }
        }

        private bool IsConfirmKeyPressed()
        {
#if ENABLE_INPUT_SYSTEM
            var kb = UnityEngine.InputSystem.Keyboard.current;
            if (kb != null && (kb.spaceKey.wasPressedThisFrame || kb.enterKey.wasPressedThisFrame || kb.numpadEnterKey.wasPressedThisFrame))
                return true;
#endif
#if ENABLE_LEGACY_INPUT_MANAGER
            if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
                return true;
#endif
            return false;
        }

        private bool IsRightMousePressed()
        {
#if ENABLE_INPUT_SYSTEM
            var mouse = UnityEngine.InputSystem.Mouse.current;
            if (mouse != null && mouse.rightButton.wasPressedThisFrame)
                return true;
#endif
#if ENABLE_LEGACY_INPUT_MANAGER
            if (Input.GetMouseButtonDown(1))
                return true;
#endif
            return false;
        }

        private void HandleAdvanceInput()
        {
            if (modalBlocking || choiceOverlay.gameObject.activeSelf) return;
            if (uiHiddenByPlayer)
            {
                ToggleHideUI();
                return;
            }
            advanceRequested = true;
        }

        private void ToggleAuto()
        {
            PlayClick();
            autoMode = !autoMode;
            if (autoMode) skipMode = false;
            RefreshModeLabels();
        }

        private void ToggleSkip()
        {
            PlayClick();
            skipMode = !skipMode;
            if (skipMode) autoMode = false;
            RefreshModeLabels();
        }

        private void ToggleHideUI()
        {
            uiHiddenByPlayer = !uiHiddenByPlayer;
            if (dialogueGroup != null)
            {
                dialogueGroup.alpha = uiHiddenByPlayer ? 0f : 1f;
                dialogueGroup.blocksRaycasts = !uiHiddenByPlayer;
            }
            if (phoneOpen && phoneGroup != null)
            {
                phoneGroup.alpha = uiHiddenByPlayer ? 0f : 1f;
            }
        }

        private void RefreshModeLabels()
        {
            if (autoBtnLabel != null)
                autoBtnLabel.color = autoMode ? VNTheme.AccentAmber : VNTheme.TextSecondary;
            if (skipBtnLabel != null)
                skipBtnLabel.color = skipMode ? VNTheme.AccentRose : VNTheme.TextSecondary;
        }

        private void PlayClick()
        {
            if (audioManager != null) audioManager.PlaySfx("click");
        }

        public void SetDialogueVisible(bool visible)
        {
            if (dialogueGroup != null)
            {
                dialogueGroup.alpha = (visible && !uiHiddenByPlayer) ? 1f : 0f;
                dialogueGroup.blocksRaycasts = visible && !uiHiddenByPlayer;
            }
            if (advanceCatcher != null)
            {
                advanceCatcher.gameObject.SetActive(visible);
            }
        }

        // =====================================================================
        // SMARTPHONE CHAT OVERLAY API
        // =====================================================================

        public void OpenPhoneChat(CharacterId contact)
        {
            if (phoneOpen && activeChatContact == contact) return;

            ClearPhoneMessages();
            activeChatContact = contact;
            phoneOpen = true;

            Color c = VNAssetRegistry.GetCharacterColor(contact);
            string title = VNAssetRegistry.GetChatContactTitle(contact);
            phoneContactName.text = title;
            phoneAvatarCircle.color = c;
            phoneAvatarLetter.text = string.IsNullOrEmpty(title) ? "?" : title.Substring(0, 1).ToUpperInvariant();

            if (phoneGroup != null && !uiHiddenByPlayer)
            {
                phoneGroup.alpha = 1f;
            }
        }

        public void AddPhoneBubble(CharacterId sender, string message)
        {
            if (!phoneOpen)
            {
                OpenPhoneChat(sender == CharacterId.Kevin ? CharacterId.Alya : sender);
            }

            bool isOutgoing = sender == CharacterId.Kevin;
            RectTransform row = VNTheme.CreateRect("ChatRow", phoneMessageContent);
            UnityEngine.UI.HorizontalLayoutGroup rowHlg = row.gameObject.AddComponent<UnityEngine.UI.HorizontalLayoutGroup>();
            rowHlg.childAlignment = isOutgoing ? TextAnchor.UpperRight : TextAnchor.UpperLeft;
            rowHlg.childControlWidth = true;
            rowHlg.childControlHeight = true;
            rowHlg.childForceExpandWidth = false;
            rowHlg.childForceExpandHeight = false;
            rowHlg.padding = isOutgoing ? new RectOffset(56, 4, 0, 0) : new RectOffset(4, 56, 0, 0);

            UnityEngine.UI.Image bubble = VNTheme.CreatePanel(
                isOutgoing ? "BubbleOut" : "BubbleIn",
                row,
                isOutgoing ? VNTheme.ChatBubbleOut : VNTheme.ChatBubbleIn,
                VNTheme.RoundedCardSprite,
                false
            );

            UnityEngine.UI.VerticalLayoutGroup bVlg = bubble.gameObject.AddComponent<UnityEngine.UI.VerticalLayoutGroup>();
            bVlg.padding = new RectOffset(16, 16, 10, 10);
            bVlg.spacing = 4f;
            bVlg.childControlWidth = true;
            bVlg.childControlHeight = true;
            bVlg.childForceExpandWidth = true;
            bVlg.childForceExpandHeight = false;

            UnityEngine.UI.LayoutElement bubbleLe = bubble.gameObject.AddComponent<UnityEngine.UI.LayoutElement>();
            bubbleLe.preferredWidth = 365f;

            if (!isOutgoing)
            {
                UnityEngine.UI.Text senderLabel = VNTheme.CreateText("Sender", bubble.transform, VNAssetRegistry.GetDisplayName(sender), 15, VNAssetRegistry.GetCharacterColor(sender), TextAnchor.MiddleLeft, true, false);
                senderLabel.gameObject.AddComponent<UnityEngine.UI.LayoutElement>();
            }

            UnityEngine.UI.Text msgTxt = VNTheme.CreateText("Message", bubble.transform, message, 20, VNTheme.TextPrimary, TextAnchor.UpperLeft, false, false);
            msgTxt.lineSpacing = 1.15f;
            msgTxt.gameObject.AddComponent<UnityEngine.UI.LayoutElement>();

            Canvas.ForceUpdateCanvases();
            if (phoneScroll != null)
            {
                phoneScroll.verticalNormalizedPosition = 0f;
            }
        }

        public void ClosePhoneImmediate()
        {
            phoneOpen = false;
            if (phoneGroup != null) phoneGroup.alpha = 0f;
            ClearPhoneMessages();
        }

        private void ClearPhoneMessages()
        {
            if (phoneMessageContent == null) return;
            for (int i = phoneMessageContent.childCount - 1; i >= 0; i--)
            {
                Destroy(phoneMessageContent.GetChild(i).gameObject);
            }
        }

        // =====================================================================
        // COROUTINE SAY & CHOICE API
        // =====================================================================

        public IEnumerator Say(CharacterId speaker, string text, bool isChat = false)
        {
            SetDialogueVisible(true);

            string displayName = VNAssetRegistry.GetDisplayName(speaker, isChat);
            Color speakerColor = VNAssetRegistry.GetCharacterColor(speaker);

            // Log entry for Backlog screen
            backlog.Add(new DialogueLogEntry
            {
                speaker = string.IsNullOrEmpty(displayName) ? "Narasi" : displayName,
                speakerColor = string.IsNullOrEmpty(displayName) ? VNTheme.TextMuted : speakerColor,
                text = text,
                isChat = isChat
            });
            if (backlog.Count > 160) backlog.RemoveAt(0);

            if (isChat)
            {
                if (speaker != CharacterId.Kevin) OpenPhoneChat(speaker);
                AddPhoneBubble(speaker, text);
            }

            bool hasSpeaker = !string.IsNullOrEmpty(displayName);
            nameplateBg.gameObject.SetActive(hasSpeaker);
            if (hasSpeaker)
            {
                nameplateText.text = displayName;
                nameplateText.color = speakerColor;
                nameplateDot.color = speakerColor;
                topAccentBar.color = speakerColor;

                float width = Mathf.Clamp(displayName.Length * 16f + 100f, 220f, 480f);
                nameplateBg.rectTransform.sizeDelta = new Vector2(width, 56f);
            }
            else
            {
                topAccentBar.color = VNTheme.AccentAmber;
            }

            dialogueText.fontStyle = hasSpeaker ? FontStyle.Normal : FontStyle.Italic;
            dialogueText.color = hasSpeaker ? VNTheme.TextPrimary : new Color(0.90f, 0.93f, 0.98f, 1f);
            dialogueText.text = "";
            continueArrow.gameObject.SetActive(false);

            advanceRequested = false;
            isTyping = true;

            // Typewriter reveal
            float cps = Mathf.Clamp(settings != null ? settings.charsPerSecond : 48f, 18f, 120f);
            if (skipMode)
            {
                dialogueText.text = text;
            }
            else
            {
                float shown = 0f;
                int total = text.Length;
                while (shown < total)
                {
                    if (advanceRequested)
                    {
                        advanceRequested = false;
                        dialogueText.text = text;
                        break;
                    }

                    if (!modalBlocking)
                    {
                        shown += Time.unscaledDeltaTime * cps;
                        int count = Mathf.Clamp(Mathf.FloorToInt(shown), 0, total);
                        dialogueText.text = text.Substring(0, count);
                    }
                    yield return null;
                }
                dialogueText.text = text;
            }

            isTyping = false;
            continueArrow.gameObject.SetActive(true);

            // Wait for user advance (or auto/skip timers)
            if (skipMode)
            {
                yield return new WaitForSecondsRealtime(0.11f);
                yield break;
            }

            float autoTimer = 0f;
            float autoDelay = settings != null ? settings.autoDelaySeconds : 1.6f;

            while (!advanceRequested)
            {
                if (skipMode) break;
                if (autoMode && !modalBlocking && !uiHiddenByPlayer)
                {
                    autoTimer += Time.unscaledDeltaTime;
                    if (autoTimer >= autoDelay) break;
                }
                yield return null;
            }

            advanceRequested = false;
            continueArrow.gameObject.SetActive(false);
        }

        public IEnumerator ShowChoices(string prompt, List<ChoiceOption> options, Action<int> onResult)
        {
            skipMode = false;
            RefreshModeLabels();

            SetDialogueVisible(false);
            choicePromptText.text = prompt;

            for (int i = choiceListContainer.childCount - 1; i >= 0; i--)
            {
                Destroy(choiceListContainer.GetChild(i).gameObject);
            }

            int picked = -1;

            for (int i = 0; i < options.Count; i++)
            {
                int index = i;
                ChoiceOption opt = options[i];

                UnityEngine.UI.Button btn = VNTheme.CreateStyledButton(
                    $"Choice_{i}",
                    choiceListContainer,
                    "",
                    26,
                    opt.interactable ? VNTheme.SurfaceCard : VNTheme.SurfaceDisabled,
                    opt.interactable ? VNTheme.SurfaceCardHover : VNTheme.SurfaceDisabled,
                    VNTheme.TextPrimary,
                    () =>
                    {
                        PlayClick();
                        picked = index;
                    },
                    VNTheme.BorderedGlassSprite
                );
                btn.interactable = opt.interactable;

                RectTransform btnRt = btn.GetComponent<RectTransform>();
                btnRt.sizeDelta = new Vector2(1040f, string.IsNullOrEmpty(opt.detail) ? 76f : 96f);

                // Left colored accent stripe
                UnityEngine.UI.Image stripe = VNTheme.CreatePanel("Stripe", btnRt, opt.interactable ? opt.accentColor : VNTheme.TextDisabled, null, false);
                stripe.rectTransform.anchorMin = new Vector2(0f, 0f);
                stripe.rectTransform.anchorMax = new Vector2(0f, 1f);
                stripe.rectTransform.pivot = new Vector2(0f, 0.5f);
                stripe.rectTransform.anchoredPosition = new Vector2(0f, 0f);
                stripe.rectTransform.sizeDelta = new Vector2(10f, -16f);

                UnityEngine.UI.Text titleTxt = VNTheme.CreateText(
                    "Title",
                    btnRt,
                    opt.label,
                    26,
                    opt.interactable ? VNTheme.TextPrimary : VNTheme.TextDisabled,
                    string.IsNullOrEmpty(opt.detail) ? TextAnchor.MiddleLeft : TextAnchor.UpperLeft,
                    true,
                    true
                );
                VNTheme.StretchFull(titleTxt.rectTransform, 32f, 10f, 24f, 14f);

                if (!string.IsNullOrEmpty(opt.detail))
                {
                    UnityEngine.UI.Text detailTxt = VNTheme.CreateText(
                        "Detail",
                        btnRt,
                        opt.detail,
                        19,
                        opt.interactable ? VNTheme.TextSecondary : VNTheme.TextDisabled,
                        TextAnchor.LowerLeft,
                        false,
                        false
                    );
                    VNTheme.StretchFull(detailTxt.rectTransform, 32f, 12f, 24f, 10f);
                }
            }

            choiceOverlay.gameObject.SetActive(true);
            while (picked < 0)
            {
                yield return null;
            }

            choiceOverlay.gameObject.SetActive(false);
            onResult?.Invoke(picked);
        }
    }
}
