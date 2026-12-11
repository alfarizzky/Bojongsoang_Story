using System;
using System.IO;
using UnityEngine;

namespace BojongsoangStory
{
    public static class VNSaveManager
    {
        public const int MaxSlots = 6;
        private const string SettingsPrefKey = "BojongsoangStory_Settings_v1";

        private static string SaveDir => Path.Combine(Application.persistentDataPath, "BojongsoangStory_Saves");

        private static string GetSlotPath(int slotIndex)
        {
            return Path.Combine(SaveDir, $"slot_{slotIndex}.json");
        }

        public static bool HasSave(int slotIndex)
        {
            return File.Exists(GetSlotPath(slotIndex));
        }

        public static bool HasAnySave()
        {
            for (int i = 1; i <= MaxSlots; i++)
            {
                if (HasSave(i)) return true;
            }
            return false;
        }

        public static void SaveSlot(int slotIndex, GameState state, string customName = "")
        {
            if (slotIndex < 1 || slotIndex > MaxSlots || state == null) return;

            try
            {
                if (!Directory.Exists(SaveDir))
                {
                    Directory.CreateDirectory(SaveDir);
                }

                GameState copy = state.Clone();
                copy.saveName = string.IsNullOrWhiteSpace(customName)
                    ? $"Save Slot {slotIndex} — Day {copy.day}"
                    : customName.Trim();
                copy.saveTimestamp = DateTime.Now.ToString("dd MMM yyyy • HH:mm");
                copy.summaryText = $"Day {copy.day} ({GameState.GetSlotName(copy.currentSlot)})  |  {GameState.FormatRupiah(copy.money)}  |  Skripsi {copy.thesis}%  |  Love {copy.love}%";

                string json = JsonUtility.ToJson(copy, true);
                File.WriteAllText(GetSlotPath(slotIndex), json);
            }
            catch (Exception ex)
            {
                Debug.LogError($"[VNSaveManager] Gagal menyimpan slot {slotIndex}: {ex.Message}");
            }
        }

        public static GameState LoadSlot(int slotIndex)
        {
            if (!HasSave(slotIndex)) return null;
            try
            {
                string json = File.ReadAllText(GetSlotPath(slotIndex));
                return JsonUtility.FromJson<GameState>(json);
            }
            catch (Exception ex)
            {
                Debug.LogError($"[VNSaveManager] Gagal memuat slot {slotIndex}: {ex.Message}");
                return null;
            }
        }

        public static void DeleteSlot(int slotIndex)
        {
            string path = GetSlotPath(slotIndex);
            if (File.Exists(path))
            {
                try { File.Delete(path); } catch { }
            }
        }

        public static GameSettingsData LoadSettings()
        {
            if (PlayerPrefs.HasKey(SettingsPrefKey))
            {
                try
                {
                    string json = PlayerPrefs.GetString(SettingsPrefKey);
                    GameSettingsData loaded = JsonUtility.FromJson<GameSettingsData>(json);
                    if (loaded != null) return loaded;
                }
                catch { }
            }
            return new GameSettingsData();
        }

        public static void SaveSettings(GameSettingsData settings)
        {
            if (settings == null) return;
            PlayerPrefs.SetString(SettingsPrefKey, JsonUtility.ToJson(settings));
            PlayerPrefs.Save();
        }
    }
}
