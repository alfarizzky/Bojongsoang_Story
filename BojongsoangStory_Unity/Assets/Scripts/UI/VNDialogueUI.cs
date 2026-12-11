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

        private UnityEngine.UI.Button backBtn;
        private UnityEngine.UI.Text autoBtnLabel;
        private UnityEngine.UI.Text skipBtnLabel;
        private UnityEngine.UI.Button advanceCatcher;
        private UnityEngine.UI.Image rewindBadgeBg;
        private UnityEngine.UI.Text rewindBadgeText;

        // Choice Overlay
        private RectTransform choiceOverlay;
        private UnityEngine.UI.Text choicePromptText;
        private RectTransform choiceListContainer;

        // Smartphone Chat Overlay (Styled with Ink Black / Indigo Bloom / Petal Frost / Dry Sage)
        private CanvasGroup phoneGroup;
        private RectTransform phoneFrame;
        private UnityEngine.UI.Text phoneContactName;
        private UnityEngine.UI.Image phoneAvatarCircle;
        private UnityEngine.UI.Text phoneAvatarLetter;
        private UnityEngine.UI.ScrollRect phoneScroll;
        private RectTransform phoneMessageContent;
        private bool phoneOpen;
        private CharacterId activeChatContact;

        private bool isTyping;
        private bool advanceRequested;
        private bool backRequested;
        private bool uiHiddenByPlayer;
        private bool modalBlocking;
        private bool autoMode;
        private bool skipMode;
        private float arrowPhase;

        private VNStageController stageController;
        private VNAudioManager audioManager;
        private GameSettingsData settings;
        private readonly List<DialogueLogEntry> backlog = new List<DialogueLogEntry>();
        private readonly List<DialogueStepSnapshot> historySteps = new List<DialogueStepSnapshot>();
        private readonly List<PhoneMessageSnapshot> livePhoneMessages = new List<PhoneMessageSnapshot>();
        private int liveStepIndex = -1;
        private int viewingStepIndex = -1;

        public IReadOnlyList<DialogueLogEntry> Backlog => backlog;
        public bool IsTyping => isTyping;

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

        public void BindStageController(VNStageController stage) { stageController = stage; }
        public void SetModalBlocking(bool blocked) { modalBlocking = blocked; }

        public void ClearBacklog()
        {
            backlog.Clear();
            historySteps.Clear();
            livePhoneMessages.Clear();
            liveStepIndex = -1;
            viewingStepIndex = -1;
            backRequested = false;
            if (rewindBadgeBg != null) rewindBadgeBg.gameObject.SetActive(false);
            if (backBtn != null) backBtn.interactable = false;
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

            // Tactile Petal Frost Paper Dialogue Box with crisp Ink Black outline & hard offset shadow
            UnityEngine.UI.Image boxImg = VNTheme.CreatePanel("DialogueBox", root, VNTheme.PetalDialogue, VNTheme.OutlinedCardSprite, true);
            dialogueBox = boxImg.rectTransform;
            dialogueBox.anchorMin = new Vector2(0.5f, 0f);
            dialogueBox.anchorMax = new Vector2(0.5f, 0f);
            dialogueBox.pivot = new Vector2(0.5f, 0f);
            dialogueBox.anchoredPosition = new Vector2(0f, 28f);
            dialogueBox.sizeDelta = new Vector2(1660f, 252f);
            VNTheme.AddHardShadow(boxImg.gameObject, 7f, -8f);

            UnityEngine.UI.Button boxClick = boxImg.gameObject.AddComponent<UnityEngine.UI.Button>();
            boxClick.transition = UnityEngine.UI.Selectable.Transition.None;
            boxClick.onClick.AddListener(HandleAdvanceInput);

            // Delicate top ribbon bar in Indigo Bloom / Character Accent
            topAccentBar = VNTheme.CreatePanel("TopRibbon", dialogueBox, VNTheme.IndigoBloom, null, false);
            topAccentBar.rectTransform.anchorMin = new Vector2(0f, 1f);
            topAccentBar.rectTransform.anchorMax = new Vector2(1f, 1f);
            topAccentBar.rectTransform.pivot = new Vector2(0.5f, 1f);
            topAccentBar.rectTransform.anchoredPosition = new Vector2(0f, -5f);
            topAccentBar.rectTransform.sizeDelta = new Vector2(-46f, 5f);

            // Subtle Dry Sage decorative corner bookmark strip at bottom-left
            UnityEngine.UI.Image sageStrip = VNTheme.CreatePanel("SageTrim", dialogueBox, VNTheme.DrySage, null, false);
            sageStrip.rectTransform.anchorMin = new Vector2(0f, 0f);
            sageStrip.rectTransform.anchorMax = new Vector2(0f, 0f);
            sageStrip.rectTransform.pivot = new Vector2(0f, 0f);
            sageStrip.rectTransform.anchoredPosition = new Vector2(24f, 16f);
            sageStrip.rectTransform.sizeDelta = new Vector2(10f, 34f);

            // Floating Tactile Indigo Bloom Pill Nameplate (slightly jaunty indie VN look)
            nameplateBg = VNTheme.CreatePanel("Nameplate", dialogueBox, VNTheme.IndigoBloom, VNTheme.OutlinedPillSprite, false);
            nameplateBg.rectTransform.anchorMin = new Vector2(0f, 1f);
            nameplateBg.rectTransform.anchorMax = new Vector2(0f, 1f);
            nameplateBg.rectTransform.pivot = new Vector2(0f, 0.5f);
            nameplateBg.rectTransform.anchoredPosition = new Vector2(44f, 4f);
            nameplateBg.rectTransform.sizeDelta = new Vector2(360f, 58f);
            VNTheme.AddHardShadow(nameplateBg.gameObject, 4f, -5f);

            nameplateDot = VNTheme.CreatePanel("SpeakerDot", nameplateBg.transform, VNTheme.Violet, VNTheme.SoftCircleSprite, false);
            nameplateDot.type = UnityEngine.UI.Image.Type.Simple;
            nameplateDot.rectTransform.anchorMin = new Vector2(0f, 0.5f);
            nameplateDot.rectTransform.anchorMax = new Vector2(0f, 0.5f);
            nameplateDot.rectTransform.anchoredPosition = new Vector2(28f, 0f);
            nameplateDot.rectTransform.sizeDelta = new Vector2(16f, 16f);

            nameplateText = VNTheme.CreateText("NameText", nameplateBg.transform, "Kevin", 27, VNTheme.PetalFrost, TextAnchor.MiddleLeft, true, false);
            VNTheme.StretchFull(nameplateText.rectTransform, 48f, 4f, 20f, 4f);

            // Dialogue body text — Crisp Ink Black on Petal Frost (>12:1 contrast!)
            dialogueText = VNTheme.CreateText("DialogueText", dialogueBox, "", 31, VNTheme.InkBlack, TextAnchor.UpperLeft, false, false);
            dialogueText.lineSpacing = 1.24f;
            VNTheme.StretchFull(dialogueText.rectTransform, 52f, 64f, 70f, 42f);

            // Bouncing continue indicator in Indigo Bloom
            continueArrow = VNTheme.CreateText("ContinueArrow", dialogueBox, "▼", 24, VNTheme.IndigoBloom, TextAnchor.MiddleCenter, true, false);
            continueArrow.rectTransform.anchorMin = new Vector2(1f, 0f);
            continueArrow.rectTransform.anchorMax = new Vector2(1f, 0f);
            continueArrow.rectTransform.pivot = new Vector2(1f, 0f);
            continueArrow.rectTransform.anchoredPosition = new Vector2(-36f, 64f);
            continueArrow.rectTransform.sizeDelta = new Vector2(36f, 36f);
            continueArrow.gameObject.SetActive(false);

            // Rewind / Replay Scene Status Pill (top-right edge of DialogueBox, visible when stepped back)
            rewindBadgeBg = VNTheme.CreatePanel("RewindBadge", dialogueBox, VNTheme.IndigoBloom, VNTheme.OutlinedPillSprite, false);
            rewindBadgeBg.rectTransform.anchorMin = new Vector2(1f, 1f);
            rewindBadgeBg.rectTransform.anchorMax = new Vector2(1f, 1f);
            rewindBadgeBg.rectTransform.pivot = new Vector2(1f, 0.5f);
            rewindBadgeBg.rectTransform.anchoredPosition = new Vector2(-42f, 4f);
            rewindBadgeBg.rectTransform.sizeDelta = new Vector2(310f, 42f);
            VNTheme.AddHardShadow(rewindBadgeBg.gameObject, 3f, -4f);
            rewindBadgeText = VNTheme.CreateText("Txt", rewindBadgeBg.transform, "◀ MENGULANG ADEGAN", 16, VNTheme.PetalFrost, TextAnchor.MiddleCenter, true, false);
            VNTheme.StretchFull(rewindBadgeText.rectTransform, 14f, 2f, 14f, 2f);
            rewindBadgeBg.gameObject.SetActive(false);

            // Compact Japanese VN Quick Toolbar (including BACK to rewind/replay scenes!)
            RectTransform bar = VNTheme.CreateRect("QuickToolbar", dialogueBox);
            bar.anchorMin = new Vector2(1f, 0f);
            bar.anchorMax = new Vector2(1f, 0f);
            bar.pivot = new Vector2(1f, 0f);
            bar.anchoredPosition = new Vector2(-34f, 14f);
            bar.sizeDelta = new Vector2(780f, 38f);

            UnityEngine.UI.HorizontalLayoutGroup hlg = bar.gameObject.AddComponent<UnityEngine.UI.HorizontalLayoutGroup>();
            hlg.spacing = 7f;
            hlg.childAlignment = TextAnchor.MiddleRight;
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = true;
            hlg.childForceExpandHeight = true;

            backBtn = CreateQuickButtonComponent(bar, "◀ BACK", RequestBack);
            backBtn.interactable = false;
            autoBtnLabel = CreateQuickButton(bar, "AUTO", ToggleAuto);
            skipBtnLabel = CreateQuickButton(bar, "SKIP", ToggleSkip);
            CreateQuickButton(bar, "LOG", () => { PlayClick(); OnOpenLog?.Invoke(); });
            CreateQuickButton(bar, "SAVE", () => { PlayClick(); OnOpenSave?.Invoke(); });
            CreateQuickButton(bar, "LOAD", () => { PlayClick(); OnOpenLoad?.Invoke(); });
            CreateQuickButton(bar, "MENU", () => { PlayClick(); OnOpenSettings?.Invoke(); });
            CreateQuickButton(bar, "HIDE", ToggleHideUI);

            // Shortcut hint bottom-left
            UnityEngine.UI.Text hint = VNTheme.CreateText("HintText", dialogueBox, "Klik / Spasi: Lanjut   •   Backspace / ←: Back   •   Klik Kanan: Hide UI", 16, VNTheme.TextMutedLight, TextAnchor.MiddleLeft, false, false);
            hint.rectTransform.anchorMin = new Vector2(0f, 0f);
            hint.rectTransform.anchorMax = new Vector2(0f, 0f);
            hint.rectTransform.pivot = new Vector2(0f, 0f);
            hint.rectTransform.anchoredPosition = new Vector2(46f, 18f);
            hint.rectTransform.sizeDelta = new Vector2(740f, 28f);
        }

        private UnityEngine.UI.Button CreateQuickButtonComponent(Transform parent, string label, Action onClick)
        {
            return VNTheme.CreateStyledButton(
                "Btn_" + label,
                parent,
                label,
                15,
                VNTheme.InkBlack,
                VNTheme.IndigoBloom,
                VNTheme.PetalFrost,
                onClick,
                VNTheme.RoundedPillSprite,
                TextAnchor.MiddleCenter,
                true,
                false
            );
        }

        private UnityEngine.UI.Text CreateQuickButton(Transform parent, string label, Action onClick)
        {
            UnityEngine.UI.Button btn = CreateQuickButtonComponent(parent, label, onClick);
            return btn.GetComponentInChildren<UnityEngine.UI.Text>();
        }

        private void BuildPhoneChatOverlay(Transform parent)
        {
            RectTransform phoneRoot = VNTheme.CreateRect("PhoneChatRoot", parent);
            VNTheme.StretchFull(phoneRoot);
            phoneGroup = phoneRoot.gameObject.AddComponent<CanvasGroup>();
            phoneGroup.alpha = 0f;
            phoneGroup.blocksRaycasts = false;

            UnityEngine.UI.Image phoneImg = VNTheme.CreatePanel("PhoneFrame", phoneRoot, VNTheme.ChatPhoneBg, VNTheme.OutlinedCardSprite, false);
            phoneFrame = phoneImg.rectTransform;
            phoneFrame.anchorMin = new Vector2(1f, 0.5f);
            phoneFrame.anchorMax = new Vector2(1f, 0.5f);
            phoneFrame.pivot = new Vector2(1f, 0.5f);
            phoneFrame.anchoredPosition = new Vector2(-56f, 102f);
            phoneFrame.sizeDelta = new Vector2(486f, 590f);
            VNTheme.AddHardShadow(phoneFrame.gameObject, 8f, -10f);

            // Indigo Bloom Contact Header
            UnityEngine.UI.Image header = VNTheme.CreatePanel("PhoneHeader", phoneFrame, VNTheme.IndigoBloom, VNTheme.RoundedCardSprite, false);
            header.rectTransform.anchorMin = new Vector2(0f, 1f);
            header.rectTransform.anchorMax = new Vector2(1f, 1f);
            header.rectTransform.pivot = new Vector2(0.5f, 1f);
            header.rectTransform.anchoredPosition = new Vector2(0f, -10f);
            header.rectTransform.sizeDelta = new Vector2(-20f, 76f);

            phoneAvatarCircle = VNTheme.CreatePanel("AvatarCircle", header.transform, VNTheme.PetalFrost, VNTheme.RoundedPillSprite, false);
            phoneAvatarCircle.rectTransform.anchorMin = new Vector2(0f, 0.5f);
            phoneAvatarCircle.rectTransform.anchorMax = new Vector2(0f, 0.5f);
            phoneAvatarCircle.rectTransform.anchoredPosition = new Vector2(42f, 0f);
            phoneAvatarCircle.rectTransform.sizeDelta = new Vector2(48f, 48f);

            phoneAvatarLetter = VNTheme.CreateText("AvatarLetter", phoneAvatarCircle.transform, "A", 24, VNTheme.IndigoBloom, TextAnchor.MiddleCenter, true, false);
            VNTheme.StretchFull(phoneAvatarLetter.rectTransform);

            phoneContactName = VNTheme.CreateText("ContactName", header.transform, "Alya Kinanti", 23, VNTheme.PetalFrost, TextAnchor.MiddleLeft, true, false);
            phoneContactName.rectTransform.anchorMin = new Vector2(0f, 0.5f);
            phoneContactName.rectTransform.anchorMax = new Vector2(1f, 1f);
            phoneContactName.rectTransform.offsetMin = new Vector2(82f, -4f);
            phoneContactName.rectTransform.offsetMax = new Vector2(-16f, -6f);

            UnityEngine.UI.Text onlineSub = VNTheme.CreateText("OnlineSub", header.transform, "● Online  •  Bojongsoang Chat", 15, VNTheme.DrySage, TextAnchor.MiddleLeft, false, false);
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
            phoneMessageContent.sizeDelta = Vector2.zero;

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
            UnityEngine.UI.Image bg = VNTheme.CreatePanel("ChoiceOverlay", parent, VNTheme.BackdropDim, null, true);
            choiceOverlay = bg.rectTransform;
            VNTheme.StretchFull(choiceOverlay);

            RectTransform panel = VNTheme.CreateRect("ChoicePanel", choiceOverlay);
            panel.anchorMin = new Vector2(0.5f, 0.56f);
            panel.anchorMax = new Vector2(0.5f, 0.56f);
            panel.pivot = new Vector2(0.5f, 0.5f);
            panel.sizeDelta = new Vector2(1040f, 440f);

            UnityEngine.UI.VerticalLayoutGroup vlg = panel.gameObject.AddComponent<UnityEngine.UI.VerticalLayoutGroup>();
            vlg.spacing = 18f;
            vlg.childAlignment = TextAnchor.MiddleCenter;
            vlg.childControlWidth = true;
            vlg.childControlHeight = false;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            // Prompt Pill in Ink Black + Dry Sage text
            UnityEngine.UI.Image promptCard = VNTheme.CreatePanel("PromptCard", panel, VNTheme.InkBlack, VNTheme.OutlinedPillSprite, false);
            promptCard.rectTransform.sizeDelta = new Vector2(1040f, 64f);
            choicePromptText = VNTheme.CreateText("PromptText", promptCard.transform, "", 24, VNTheme.PetalFrost, TextAnchor.MiddleCenter, true, false);
            VNTheme.StretchFull(choicePromptText.rectTransform, 28f, 6f, 28f, 6f);

            choiceListContainer = VNTheme.CreateRect("ChoiceList", panel);
            choiceListContainer.sizeDelta = new Vector2(1040f, 340f);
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

            if (IsRightMousePressed())
            {
                ToggleHideUI();
                return;
            }

            if (IsConfirmKeyPressed())
            {
                if (uiHiddenByPlayer) ToggleHideUI();
                else if (!choiceOverlay.gameObject.activeSelf) HandleAdvanceInput();
            }
            else if (IsBackKeyPressed())
            {
                if (!uiHiddenByPlayer && !choiceOverlay.gameObject.activeSelf) RequestBack();
            }
        }

        private bool IsBackKeyPressed()
        {
#if ENABLE_INPUT_SYSTEM
            var kb = UnityEngine.InputSystem.Keyboard.current;
            if (kb != null && (kb.backspaceKey.wasPressedThisFrame || kb.leftArrowKey.wasPressedThisFrame))
                return true;
#endif
#if ENABLE_LEGACY_INPUT_MANAGER
            if (Input.GetKeyDown(KeyCode.Backspace) || Input.GetKeyDown(KeyCode.LeftArrow))
                return true;
#endif
            return false;
        }

        public void RequestBack()
        {
            if (modalBlocking || choiceOverlay.gameObject.activeSelf) return;
            if (viewingStepIndex <= 0) return;
            PlayClick();
            autoMode = false;
            skipMode = false;
            RefreshModeLabels();
            backRequested = true;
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
                autoBtnLabel.color = autoMode ? VNTheme.Violet : VNTheme.PetalFrost;
            if (skipBtnLabel != null)
                skipBtnLabel.color = skipMode ? VNTheme.DrySage : VNTheme.PetalFrost;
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
            livePhoneMessages.Clear();
            activeChatContact = contact;
            phoneOpen = true;

            string title = VNAssetRegistry.GetChatContactTitle(contact);
            phoneContactName.text = title;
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
            bubbleLe.preferredWidth = 360f;

            if (!isOutgoing)
            {
                UnityEngine.UI.Text senderLabel = VNTheme.CreateText("Sender", bubble.transform, VNAssetRegistry.GetDisplayName(sender), 15, VNAssetRegistry.GetCharacterColor(sender), TextAnchor.MiddleLeft, true, false);
                senderLabel.gameObject.AddComponent<UnityEngine.UI.LayoutElement>();
            }

            UnityEngine.UI.Text msgTxt = VNTheme.CreateText("Message", bubble.transform, message, 20, VNTheme.InkBlack, TextAnchor.UpperLeft, false, false);
            msgTxt.lineSpacing = 1.15f;
            msgTxt.gameObject.AddComponent<UnityEngine.UI.LayoutElement>();

            if (phoneOpen && phoneGroup != null && !uiHiddenByPlayer)
            {
                phoneGroup.alpha = 1f;
            }
            Canvas.ForceUpdateCanvases();
            if (phoneScroll != null)
            {
                phoneScroll.verticalNormalizedPosition = 0f;
            }
        }

        private void ApplyPhoneVisualFromSnapshot(DialogueStepSnapshot snap)
        {
            if (snap == null || !snap.phoneOpen)
            {
                phoneOpen = false;
                if (phoneGroup != null) phoneGroup.alpha = 0f;
                ClearPhoneMessages();
                return;
            }

            ClearPhoneMessages();
            activeChatContact = snap.phoneContact;
            phoneOpen = true;

            string title = VNAssetRegistry.GetChatContactTitle(snap.phoneContact);
            phoneContactName.text = title;
            phoneAvatarLetter.text = string.IsNullOrEmpty(title) ? "?" : title.Substring(0, 1).ToUpperInvariant();

            if (snap.phoneMessages != null)
            {
                for (int i = 0; i < snap.phoneMessages.Count; i++)
                {
                    AddPhoneBubble(snap.phoneMessages[i].sender, snap.phoneMessages[i].message);
                }
            }

            if (phoneGroup != null && !uiHiddenByPlayer)
            {
                phoneGroup.alpha = 1f;
            }
        }

        public void ClosePhoneImmediate()
        {
            phoneOpen = false;
            livePhoneMessages.Clear();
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

            backlog.Add(new DialogueLogEntry
            {
                speaker = string.IsNullOrEmpty(displayName) ? "Narasi" : displayName,
                speakerColor = string.IsNullOrEmpty(displayName) ? VNTheme.TextMutedLight : speakerColor,
                text = text,
                isChat = isChat
            });
            if (backlog.Count > 160) backlog.RemoveAt(0);

            if (isChat)
            {
                if (speaker != CharacterId.Kevin) OpenPhoneChat(speaker);
                livePhoneMessages.Add(new PhoneMessageSnapshot { sender = speaker, message = text });
                AddPhoneBubble(speaker, text);
            }

            // Capture snapshot for seamless BACK / Scene Rewind
            DialogueStepSnapshot currentStep = new DialogueStepSnapshot
            {
                speaker = speaker,
                text = text,
                isChat = isChat,
                phoneOpen = phoneOpen,
                phoneContact = activeChatContact,
                stage = stageController != null ? stageController.CaptureSnapshot() : null
            };
            for (int i = 0; i < livePhoneMessages.Count; i++)
            {
                currentStep.phoneMessages.Add(livePhoneMessages[i]);
            }
            historySteps.Add(currentStep);
            if (historySteps.Count > 150) historySteps.RemoveAt(0);
            liveStepIndex = historySteps.Count - 1;
            viewingStepIndex = liveStepIndex;

            if (rewindBadgeBg != null) rewindBadgeBg.gameObject.SetActive(false);
            if (backBtn != null) backBtn.interactable = viewingStepIndex > 0;

            ApplySpeakerHeader(speaker, isChat);
            dialogueText.text = "";
            continueArrow.gameObject.SetActive(false);

            advanceRequested = false;
            backRequested = false;
            isTyping = true;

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
                    if (backRequested)
                    {
                        dialogueText.text = text;
                        break;
                    }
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

            if (skipMode && !backRequested)
            {
                yield return new WaitForSecondsRealtime(0.11f);
                yield break;
            }

            float autoTimer = 0f;
            float autoDelay = settings != null ? settings.autoDelaySeconds : 1.6f;

            while (true)
            {
                if (backRequested)
                {
                    backRequested = false;
                    if (viewingStepIndex > 0)
                    {
                        viewingStepIndex--;
                        ApplyHistoryStepVisual(historySteps[viewingStepIndex], true);
                        autoTimer = 0f;
                    }
                }

                if (advanceRequested)
                {
                    advanceRequested = false;
                    if (viewingStepIndex < liveStepIndex)
                    {
                        viewingStepIndex++;
                        bool stillRewound = viewingStepIndex < liveStepIndex;
                        ApplyHistoryStepVisual(historySteps[viewingStepIndex], stillRewound);
                        autoTimer = 0f;
                    }
                    else
                    {
                        break;
                    }
                }

                if (viewingStepIndex == liveStepIndex)
                {
                    if (skipMode) break;
                    if (autoMode && !modalBlocking && !uiHiddenByPlayer)
                    {
                        autoTimer += Time.unscaledDeltaTime;
                        if (autoTimer >= autoDelay) break;
                    }
                }
                yield return null;
            }

            advanceRequested = false;
            backRequested = false;
            if (rewindBadgeBg != null) rewindBadgeBg.gameObject.SetActive(false);
            continueArrow.gameObject.SetActive(false);
        }

        private void ApplySpeakerHeader(CharacterId speaker, bool isChat)
        {
            string displayName = VNAssetRegistry.GetDisplayName(speaker, isChat);
            Color speakerColor = VNAssetRegistry.GetCharacterColor(speaker);
            bool hasSpeaker = !string.IsNullOrEmpty(displayName);

            nameplateBg.gameObject.SetActive(hasSpeaker);
            if (hasSpeaker)
            {
                nameplateBg.color = speakerColor;
                nameplateText.text = displayName;
                nameplateText.color = VNTheme.PetalFrost;
                nameplateDot.color = VNTheme.Violet;
                topAccentBar.color = speakerColor;

                float width = Mathf.Clamp(displayName.Length * 16f + 104f, 220f, 480f);
                nameplateBg.rectTransform.sizeDelta = new Vector2(width, 56f);
            }
            else
            {
                topAccentBar.color = VNTheme.DrySage;
            }

            dialogueText.fontStyle = hasSpeaker ? FontStyle.Normal : FontStyle.Italic;
            dialogueText.color = hasSpeaker ? VNTheme.InkBlack : new Color(0.14f, 0.20f, 0.22f, 1f);
        }

        private void ApplyHistoryStepVisual(DialogueStepSnapshot step, bool isRewound)
        {
            if (step == null) return;

            if (stageController != null && step.stage != null)
            {
                stageController.RestoreSnapshotImmediate(step.stage);
                stageController.HighlightSpeaker(step.isChat ? CharacterId.Kevin : step.speaker);
            }

            ApplyPhoneVisualFromSnapshot(step);
            ApplySpeakerHeader(step.speaker, step.isChat);
            dialogueText.text = step.text;

            if (rewindBadgeBg != null)
            {
                rewindBadgeBg.gameObject.SetActive(isRewound);
                if (isRewound && rewindBadgeText != null)
                {
                    int stepsBack = liveStepIndex - viewingStepIndex;
                    rewindBadgeText.text = $"◀ MENGULANG ADEGAN (-{stepsBack})";
                }
            }
            if (backBtn != null)
            {
                backBtn.interactable = viewingStepIndex > 0;
            }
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
                    opt.interactable ? VNTheme.PetalFrost : VNTheme.SurfaceDisabled,
                    opt.interactable ? VNTheme.PetalHover : VNTheme.SurfaceDisabled,
                    VNTheme.InkBlack,
                    () =>
                    {
                        PlayClick();
                        picked = index;
                    },
                    VNTheme.OutlinedPillSprite
                );
                btn.interactable = opt.interactable;

                RectTransform btnRt = btn.GetComponent<RectTransform>();
                btnRt.sizeDelta = new Vector2(1000f, string.IsNullOrEmpty(opt.detail) ? 80f : 98f);

                UnityEngine.UI.Text titleTxt = VNTheme.CreateText(
                    "Title",
                    btnRt,
                    opt.label,
                    26,
                    opt.interactable ? VNTheme.IndigoBloom : VNTheme.TextDisabled,
                    string.IsNullOrEmpty(opt.detail) ? TextAnchor.MiddleCenter : TextAnchor.UpperCenter,
                    true,
                    false
                );
                VNTheme.StretchFull(titleTxt.rectTransform, 36f, 12f, 36f, 14f);

                if (!string.IsNullOrEmpty(opt.detail))
                {
                    UnityEngine.UI.Text detailTxt = VNTheme.CreateText(
                        "Detail",
                        btnRt,
                        opt.detail,
                        19,
                        opt.interactable ? VNTheme.TextMutedLight : VNTheme.TextDisabled,
                        TextAnchor.LowerCenter,
                        false,
                        false
                    );
                    VNTheme.StretchFull(detailTxt.rectTransform, 36f, 14f, 36f, 10f);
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
