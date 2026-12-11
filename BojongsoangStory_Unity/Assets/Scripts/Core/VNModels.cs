using System;
using System.Globalization;
using UnityEngine;

namespace BojongsoangStory
{
    public static class GameConfig
    {
        public const string GameTitle = "BOJONGSOANG STORY";
        public const string Version = "1.1";

        // Status Awal Day 1 (GDD v1.1 & Note Mekanisme Status Final)
        public const int StartMoney = 200000;
        public const int StartThesis = 10;
        public const int StartLove = 40;

        // Balancing Final v1.1
        public const int RewardKurir = 75000;
        public const int RewardBarista = 75000;
        public const int RewardThesis = 18;

        public const int CostWarnet = 30000;
        public const int CostDate = 30000;

        public const int RewardDateLove = 30;
        public const int PenaltyDateLove = -20;

        // Target Akhir Day 6 / Penentuan Day 7
        public const int TargetMoney = 400000;
        public const int TargetThesis = 100;
        public const int TargetLoveGood = 50;
        public const int TargetLoveProposal = 100;
    }

    public enum CharacterId
    {
        Narrator,
        Kevin,
        Alya,
        Jonathan,
        Radit,
        Dosen,
        Ghost,
        Customer,
        System
    }

    public enum StageSlot
    {
        Left,
        Center,
        Right
    }

    public enum SpriteFxMode
    {
        Normal,
        GhostFar,
        GhostFloat
    }

    public enum StageCinematicMode
    {
        None,
        Celebration,
        Romance,
        Thriller
    }

    public enum ActivityType
    {
        Skripsi,
        Barista,
        Kurir,
        Warnet,
        Karaoke
    }

    public enum EndingType
    {
        GoodProposal,
        Good,
        SuccessAtACost,
        HumbleNewBeginning,
        GraduatedWithLoss,
        DropOut,
        WorstOutcome
    }

    [Serializable]
    public class GameState
    {
        public int day = 1;
        public int currentSlot = 1; // 1 = Pagi-Siang, 2 = Sore-Malam

        public int money = GameConfig.StartMoney;
        public int thesis = GameConfig.StartThesis;
        public int love = GameConfig.StartLove;

        public bool skipNextMorning = false;
        public bool date1Accepted = false;
        public bool date2Accepted = false;
        public bool dateScheduledToday = false;
        public string lastSlot2Activity = "";

        public int thesisCount = 0;
        public int kurirCount = 0;
        public int baristaCount = 0;
        public int warnetCount = 0;
        public int karaokeCount = 0;
        public bool day4HorrorDone = false;

        // Checkpoint untuk Save/Load: "prologue", "day_start", "slot1", "slot2", "day7"
        public string checkpointId = "prologue";
        public string saveName = "";
        public string saveTimestamp = "";
        public string summaryText = "";

        public void Reset()
        {
            day = 1;
            currentSlot = 1;
            money = GameConfig.StartMoney;
            thesis = GameConfig.StartThesis;
            love = GameConfig.StartLove;

            skipNextMorning = false;
            date1Accepted = false;
            date2Accepted = false;
            dateScheduledToday = false;
            lastSlot2Activity = "";

            thesisCount = 0;
            kurirCount = 0;
            baristaCount = 0;
            warnetCount = 0;
            karaokeCount = 0;
            day4HorrorDone = false;

            checkpointId = "prologue";
            saveName = "";
            saveTimestamp = "";
            summaryText = "";
        }

        public GameState Clone()
        {
            string json = JsonUtility.ToJson(this);
            return JsonUtility.FromJson<GameState>(json);
        }

        public void AddMoney(int delta)
        {
            money = Mathf.Max(0, money + delta);
        }

        public int AddThesis(int delta)
        {
            int prev = thesis;
            thesis = Mathf.Clamp(thesis + delta, 0, 100);
            return thesis - prev;
        }

        public void AddLove(int delta)
        {
            love = Mathf.Clamp(love + delta, 0, 100);
        }

        public bool IsThesisCompleted()
        {
            return thesis >= GameConfig.TargetThesis;
        }

        public bool CanAfford(int cost)
        {
            return money >= cost;
        }

        public bool CanAffordWarnet()
        {
            int needed = GameConfig.CostWarnet + (dateScheduledToday ? GameConfig.CostDate : 0);
            return money >= needed;
        }

        public EndingType EvaluateEnding()
        {
            bool moneyOk = money >= GameConfig.TargetMoney;
            bool thesisOk = thesis >= GameConfig.TargetThesis;
            bool loveOk = love >= GameConfig.TargetLoveGood;
            bool loveMax = love >= GameConfig.TargetLoveProposal;

            if (thesisOk && moneyOk && loveMax) return EndingType.GoodProposal;
            if (thesisOk && moneyOk && loveOk) return EndingType.Good;
            if (thesisOk && moneyOk && !loveOk) return EndingType.SuccessAtACost;
            if (thesisOk && !moneyOk && loveOk) return EndingType.HumbleNewBeginning;
            if (thesisOk && !moneyOk && !loveOk) return EndingType.GraduatedWithLoss;
            if (!thesisOk && !moneyOk && !loveOk) return EndingType.WorstOutcome;
            return EndingType.DropOut;
        }

        public static string FormatRupiah(int amount)
        {
            int safe = Mathf.Max(0, amount);
            return "Rp" + safe.ToString("N0", CultureInfo.InvariantCulture).Replace(",", ".");
        }

        public static string GetSlotName(int slotNum)
        {
            if (slotNum == 1) return "Slot 1 • Pagi–Siang";
            if (slotNum == 2) return "Slot 2 • Sore–Malam";
            return "Malam";
        }

        public static string GetDaySubtitle(int d)
        {
            switch (d)
            {
                case 1: return "Awal Perjuangan";
                case 2: return "Waktu untuk Kita";
                case 3: return "Tanggung Jawab yang Menumpuk";
                case 4: return "Malam yang Tidak Biasa";
                case 5: return "Bunga di Penghujung Pekan";
                case 6: return "Kesempatan Terakhir";
                case 7: return "Hari Penentuan (Time Skip)";
                default: return "Kisah di Bojongsoang";
            }
        }
    }

    [Serializable]
    public class GameSettingsData
    {
        public float bgmVolume = 0.65f;
        public float sfxVolume = 0.85f;
        public float charsPerSecond = 48f;
        public float autoDelaySeconds = 1.6f;
    }

    public class DialogueLogEntry
    {
        public string speaker;
        public Color speakerColor;
        public string text;
        public bool isChat;
    }

    public class StageSlotSnapshot
    {
        public StageSlot slot;
        public bool visible;
        public string spriteKey;
        public CharacterId ownerId;
        public SpriteFxMode fxMode;
    }

    public class StageSnapshot
    {
        public string bgKey = "black";
        public bool isSplash;
        public string propKey = "";
        public bool horrorMode;
        public StageCinematicMode cinematicMode = StageCinematicMode.None;
        public System.Collections.Generic.List<StageSlotSnapshot> slots = new System.Collections.Generic.List<StageSlotSnapshot>();
    }

    public class PhoneMessageSnapshot
    {
        public CharacterId sender;
        public string message;
    }

    public class DialogueStepSnapshot
    {
        public CharacterId speaker;
        public string text;
        public bool isChat;
        public bool phoneOpen;
        public CharacterId phoneContact;
        public System.Collections.Generic.List<PhoneMessageSnapshot> phoneMessages = new System.Collections.Generic.List<PhoneMessageSnapshot>();
        public StageSnapshot stage;
    }

    public class ChoiceOption
    {
        public string label;
        public string detail;
        public Color accentColor;
        public bool interactable = true;

        public ChoiceOption(string label, string detail = "", Color? accent = null, bool interactable = true)
        {
            this.label = label;
            this.detail = detail;
            this.accentColor = accent ?? new Color(0.96f, 0.62f, 0.04f, 1f);
            this.interactable = interactable;
        }
    }
}
