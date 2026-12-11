using System.Collections.Generic;
using UnityEngine;

namespace BojongsoangStory
{
    public struct SpriteSpec
    {
        public string resourcePath;
        public float displayHeight;
        public int trimBottomPixels;

        public SpriteSpec(string path, float height = 900f, int trimBottom = 0)
        {
            resourcePath = path;
            displayHeight = height;
            trimBottomPixels = trimBottom;
        }
    }

    public static class VNAssetRegistry
    {
        private static readonly Dictionary<string, string> BackgroundPaths = new Dictionary<string, string>
        {
            { "main_menu",          "Images/BG/main_menu" },
            { "kamar_siang",        "Images/BG/kamar_mc_siang" },
            { "kamar_malam",        "Images/BG/kamar_mc_malam" },
            { "belajar_siang",      "Images/BG/ruang_belajar_siang" },
            { "belajar_malam",      "Images/BG/ruang_belajar_malam" },
            { "lorong_siang",       "Images/BG/lorong_kos_siang" },
            { "lorong_malam",       "Images/BG/lorong_kos_malam" },
            { "kos_radit",          "Images/BG/kos_radit" },
            { "kampus",             "Images/BG/kampus_bimbingan" },
            { "kafe_ruang",         "Images/BG/kafe_ruang" },
            { "kafe_barista",       "Images/BG/Cafe Barista" },
            { "jalan_kurir",        "Images/BG/jalan_kurir" },
            { "warnet",             "Images/BG/warnet_jonathan" },
            { "dating",             "Images/BG/tempat_dating" },
            { "toko_bunga_depan",   "Images/BG/toko_bunga_depan" },
            { "toko_bunga_dalam",   "Images/BG/toko_bunga_dalam" },
            { "jalan_malam_horror", "Images/BG/Jalan Horror" }
        };

        private static readonly Dictionary<string, string> SplashFallbackBgs = new Dictionary<string, string>
        {
            { "splash_good_ending",       "dating" },
            { "splash_melamar",           "main_menu" },
            { "splash_success_cost",      "kampus" },
            { "splash_humble_beginning",  "toko_bunga_depan" },
            { "splash_lulus_kehilangan",  "kamar_malam" },
            { "splash_drop_out",          "lorong_malam" },
            { "splash_the_worst_outcome", "kamar_malam" }
        };

        private static readonly Dictionary<string, string> HudIconPaths = new Dictionary<string, string>
        {
            { "uang",        "Images/HUD/icon_uang" },
            { "love_empty",  "Images/HUD/Love empty" },
            { "love_cancel", "Images/HUD/Love 1 cancel date" },
            { "love_start",  "Images/HUD/Love start" },
            { "love_half",   "Images/HUD/Love half" },
            { "love_1date",  "Images/HUD/Love 1 date" },
            { "love_full",   "Images/HUD/Love full" }
        };

        private static readonly Dictionary<string, SpriteSpec> SpriteSpecs = new Dictionary<string, SpriteSpec>
        {
            // Kevin — Casual Hoodie (Outdoor, Warnet, Horror Jalan)
            { "kevin",                new SpriteSpec("Images/Sprites/Kevin", 900f) },
            { "kevin_senyum",         new SpriteSpec("Images/Sprites/Kevin senyum", 900f) },
            { "kevin_kesel",          new SpriteSpec("Images/Sprites/Kevin kesel", 900f) },

            // Kevin — Kos / Sleepwear (Kamar, Ruang Belajar, Lorong, Karaoke)
            { "kevin_kos",            new SpriteSpec("Images/Sprites/Kevin kos biasa", 900f) },
            { "kevin_kos_senyum",     new SpriteSpec("Images/Sprites/Kevin kos senyum", 900f) },
            { "kevin_kos_kesel",      new SpriteSpec("Images/Sprites/Kevin kos kesel", 900f) },
            { "kevin_kos_kaget",      new SpriteSpec("Images/Sprites/Kevin kos kaget", 900f) },

            // Kevin — Skripsi / Kampus (Kemeja Telkom University & Dasi Merah)
            { "kevin_skripsi",        new SpriteSpec("Images/Sprites/Kevin skripsi", 900f) },
            { "kevin_skripsi_fokus",  new SpriteSpec("Images/Sprites/Kevin skripsi fokus", 900f) },

            // Kevin — Date 1 (Blazer Abu & Kaos Hitam)
            { "kevin_date",           new SpriteSpec("Images/Sprites/Kevin date", 900f) },
            { "kevin_date_senyum",    new SpriteSpec("Images/Sprites/Kevin date senyum", 900f) },
            { "kevin_date_teasing",   new SpriteSpec("Images/Sprites/Kevin date teasing", 900f) },

            // Kevin — Date 2 Toko Bunga (Cardigan Abu & Syal Hitam)
            { "kevin_bunga",          new SpriteSpec("Images/Sprites/Kevin date bunga", 900f) },
            { "kevin_bunga_senyum",   new SpriteSpec("Images/Sprites/Kevin date bunga senyum", 900f) },
            { "kevin_bunga_nyengir",  new SpriteSpec("Images/Sprites/Kevin date bunga nyengir", 900f) },

            // Kevin — Kerja Paruh Waktu
            { "kevin_barista",        new SpriteSpec("Images/Sprites/Kevin Barista", 900f) },
            { "kevin_kurir",          new SpriteSpec("Images/Sprites/Kevin kurir", 900f) },

            // Alya — Date 1 (Coat Abu & Syal Biru)
            { "alya",                 new SpriteSpec("Images/Sprites/Alya date 2", 940f) },
            { "alya_senyum",          new SpriteSpec("Images/Sprites/Alya date 2 senyum", 940f) },
            { "alya_tawa",            new SpriteSpec("Images/Sprites/Alya date 2 tawa", 940f) },

            // Alya — Outfit Kerja / Date 2 Toko Bunga (Turtleneck Hitam & Lanyard ID)
            { "alya_kerja",           new SpriteSpec("Images/Sprites/Alya date bunga biasa", 940f) },
            { "alya_kerja_senyum",    new SpriteSpec("Images/Sprites/Alya date bunga senyum", 940f) },
            { "alya_kerja_shock",     new SpriteSpec("Images/Sprites/Alya date bunga shock", 940f) },

            // Prop — Buket Bunga untuk Alya (Day 5 Date 2)
            { "bunga_alya",           new SpriteSpec("Images/Sprites/bunga untuk alya", 560f) },

            // Dosen Pembimbing — trim 48px transparent bottom margin so torso sits flush
            { "dosen",                new SpriteSpec("Images/Sprites/Dospem", 920f, 48) },
            { "dosen_kesel",          new SpriteSpec("Images/Sprites/Dospem kesel", 920f, 48) },
            { "dosen_teriak",         new SpriteSpec("Images/Sprites/Dospem teriak", 920f, 48) },

            // Jonathan
            { "jonathan",             new SpriteSpec("Images/Sprites/Jonatan", 900f) },
            { "jonathan_senyum",      new SpriteSpec("Images/Sprites/Jonatan senyum", 900f) },
            { "jonathan_ketawa",      new SpriteSpec("Images/Sprites/Jonatan ketawa", 900f) },
            { "jonathan_serius",      new SpriteSpec("Images/Sprites/Jonatan serius", 900f) },

            // Radit
            { "radit",                new SpriteSpec("Images/Sprites/Radit", 900f) },
            { "radit_nyengir",        new SpriteSpec("Images/Sprites/Radit nyengir", 900f) },
            { "radit_ketawa",         new SpriteSpec("Images/Sprites/Radit ketawa", 900f) },

            // Kuntilanak (Horror Day 4)
            { "kuntilanak",           new SpriteSpec("Images/Sprites/kuntilanak", 930f) }
        };

        private static readonly Dictionary<string, Sprite> BgCache = new Dictionary<string, Sprite>();
        private static readonly Dictionary<string, Sprite> SpriteCache = new Dictionary<string, Sprite>();
        private static readonly Dictionary<string, Sprite> HudCache = new Dictionary<string, Sprite>();

        public static Sprite LoadBackground(string key)
        {
            if (string.IsNullOrEmpty(key) || key == "black") return null;
            if (BgCache.TryGetValue(key, out Sprite cached) && cached != null) return cached;

            if (!BackgroundPaths.TryGetValue(key, out string path))
            {
                Debug.LogWarning($"[VNAssetRegistry] Background key tidak ditemukan: {key}");
                return null;
            }

            Sprite spr = LoadSpriteRobust(path, 0, false);
            if (spr != null) BgCache[key] = spr;
            return spr;
        }

        /// <summary>
        /// Loads Day 7 Splash Art from Resources/Images/Splash/<splashKey>.
        /// Falls back seamlessly to a thematic background if the artist has not dropped the file in yet.
        /// </summary>
        public static Sprite LoadSplashArt(string splashKey)
        {
            if (string.IsNullOrEmpty(splashKey)) return null;
            if (BgCache.TryGetValue(splashKey, out Sprite cached) && cached != null) return cached;

            Sprite direct = LoadSpriteRobust("Images/Splash/" + splashKey, 0, true);
            if (direct != null)
            {
                BgCache[splashKey] = direct;
                return direct;
            }

            if (SplashFallbackBgs.TryGetValue(splashKey, out string fallbackKey))
            {
                return LoadBackground(fallbackKey);
            }
            return null;
        }

        public static Sprite LoadHudIcon(string key)
        {
            if (string.IsNullOrEmpty(key)) return null;
            if (HudCache.TryGetValue(key, out Sprite cached) && cached != null) return cached;

            if (!HudIconPaths.TryGetValue(key, out string path)) return null;
            Sprite spr = LoadSpriteRobust(path, 0, false);
            if (spr != null) HudCache[key] = spr;
            return spr;
        }

        public static Sprite GetLoveHudIcon(int loveValue)
        {
            if (loveValue <= 0)  return LoadHudIcon("love_empty");
            if (loveValue < 30)  return LoadHudIcon("love_cancel");
            if (loveValue < 45)  return LoadHudIcon("love_start");
            if (loveValue < 60)  return LoadHudIcon("love_half");
            if (loveValue < 90)  return LoadHudIcon("love_1date");
            return LoadHudIcon("love_full");
        }

        public static bool TryGetCharacterSprite(string key, out Sprite sprite, out float displayHeight)
        {
            displayHeight = 900f;
            sprite = null;

            if (string.IsNullOrEmpty(key)) return false;
            if (!SpriteSpecs.TryGetValue(key, out SpriteSpec spec))
            {
                Debug.LogWarning($"[VNAssetRegistry] Sprite key tidak ditemukan: {key}");
                return false;
            }

            displayHeight = spec.displayHeight;
            if (SpriteCache.TryGetValue(key, out Sprite cached) && cached != null)
            {
                sprite = cached;
                return true;
            }

            sprite = LoadSpriteRobust(spec.resourcePath, spec.trimBottomPixels, false);
            if (sprite != null)
            {
                SpriteCache[key] = sprite;
                return true;
            }
            return false;
        }

        private static Sprite LoadSpriteRobust(string resourcePath, int trimBottomPixels, bool silentIfMissing)
        {
            if (trimBottomPixels > 0)
            {
                Texture2D texTrim = Resources.Load<Texture2D>(resourcePath);
                if (texTrim != null)
                {
                    int trim = Mathf.Clamp(trimBottomPixels, 0, texTrim.height - 16);
                    return Sprite.Create(
                        texTrim,
                        new Rect(0, trim, texTrim.width, texTrim.height - trim),
                        new Vector2(0.5f, 0f),
                        100f
                    );
                }
            }

            Sprite direct = Resources.Load<Sprite>(resourcePath);
            if (direct != null) return direct;

            Texture2D tex = Resources.Load<Texture2D>(resourcePath);
            if (tex != null)
            {
                return Sprite.Create(
                    tex,
                    new Rect(0, 0, tex.width, tex.height),
                    new Vector2(0.5f, 0f),
                    100f
                );
            }

            if (!silentIfMissing)
            {
                Debug.LogWarning($"[VNAssetRegistry] Asset tidak ditemukan di Resources/{resourcePath}");
            }
            return null;
        }

        public static string GetDisplayName(CharacterId id, bool isChat = false)
        {
            string baseName;
            switch (id)
            {
                case CharacterId.Kevin:    baseName = "Kevin"; break;
                case CharacterId.Alya:     baseName = "Alya"; break;
                case CharacterId.Jonathan: baseName = "Jonathan"; break;
                case CharacterId.Radit:    baseName = "Radit"; break;
                case CharacterId.Dosen:    baseName = "Dosen Pembimbing"; break;
                case CharacterId.Ghost:    baseName = "???"; break;
                case CharacterId.Customer: baseName = "Pelanggan"; break;
                case CharacterId.System:   baseName = "Notifikasi"; break;
                default: return "";
            }
            return isChat ? $"{baseName} (Chat)" : baseName;
        }

        public static string GetChatContactTitle(CharacterId id)
        {
            switch (id)
            {
                case CharacterId.Alya:     return "Alya Kinanti";
                case CharacterId.Dosen:    return "Dosen Pembimbing";
                case CharacterId.Jonathan: return "Jonathan Kristian";
                case CharacterId.Radit:    return "Radit (Kosan)";
                default:                   return "Pesan Masuk";
            }
        }

        public static Color GetCharacterColor(CharacterId id)
        {
            switch (id)
            {
                case CharacterId.Kevin:    return new Color(0.38f, 0.65f, 0.98f, 1f);
                case CharacterId.Alya:     return new Color(0.98f, 0.44f, 0.52f, 1f);
                case CharacterId.Jonathan: return new Color(0.65f, 0.55f, 0.98f, 1f);
                case CharacterId.Radit:    return new Color(0.20f, 0.83f, 0.60f, 1f);
                case CharacterId.Dosen:    return new Color(0.98f, 0.75f, 0.14f, 1f);
                case CharacterId.Ghost:    return new Color(0.94f, 0.27f, 0.27f, 1f);
                case CharacterId.Customer: return new Color(0.80f, 0.84f, 0.88f, 1f);
                case CharacterId.System:   return new Color(0.22f, 0.74f, 0.97f, 1f);
                default:                   return new Color(0.95f, 0.96f, 0.98f, 1f);
            }
        }
    }
}
