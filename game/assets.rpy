## Bojongsoang Story — Assets, Characters, Transforms, HUD Icons, Splash Arts & Audio Definitions
## Synchronized with GDD v1.1, Master Notes, Script Day 1-7, HUD Icons, and all Character Sprites.

## =============================================================================
## SPLASH ART DYNAMIC LOADER (Auto-detects artist splash arts in images/splash/)
## =============================================================================

init python:
    def _splash_displayable(splash_name, fallback_bg_path):
        """
        Loads images/splash/<splash_name>.(png|jpg|jpeg) automatically when added by the artist.
        Falls back gracefully to fallback_bg_path if the splash art file has not been added yet.
        """
        for ext in (".png", ".jpg", ".jpeg", ".webp"):
            candidate = "images/splash/" + splash_name + ext
            if renpy.loadable(candidate):
                return Transform(candidate, size=(1920, 1080), fit="cover")
        return Transform(fallback_bg_path, size=(1920, 1080), fit="cover")

    def get_love_icon_path(love_val):
        """
        Maps Love Meter (0..100%) to the 6 bespoke HUD heart icons in gui/icon hud/:
          0%        -> Love empty.png
          1% - 29%  -> Love 1 cancel date.png  (20%)
          30% - 44% -> Love start.png          (40%)
          45% - 59% -> Love half.png           (50%)
          60% - 89% -> Love 1 date.png         (70%)
          90% - 100%-> Love full.png           (100%)
        """
        if love_val <= 0:
            return "gui/icon hud/Love empty.png"
        elif love_val < 30:
            return "gui/icon hud/Love 1 cancel date.png"
        elif love_val < 45:
            return "gui/icon hud/Love start.png"
        elif love_val < 60:
            return "gui/icon hud/Love half.png"
        elif love_val < 90:
            return "gui/icon hud/Love 1 date.png"
        else:
            return "gui/icon hud/Love full.png"

    def get_love_status_label(love_val):
        if love_val >= 100:
            return "Penuh Cinta (Bonus Melamar!)"
        elif love_val >= 70:
            return "Sangat Hangat"
        elif love_val >= 50:
            return "Cukup Dekat"
        elif love_val >= 30:
            return "Perlu Perhatian"
        elif love_val > 0:
            return "Mulai Renggang"
        else:
            return "Terputus"


## =============================================================================
## BACKGROUNDS (Normalized to 1920x1080)
## =============================================================================

image bg black = Solid("#000000")
image bg white = Solid("#ffffff")

image bg main_menu = Transform("images/bg/main_menu.png", size=(1920, 1080), fit="cover")
image bg kamar_siang = Transform("images/bg/kamar_mc_siang.png", size=(1920, 1080), fit="cover")
image bg kamar_malam = Transform("images/bg/kamar_mc_malam.png", size=(1920, 1080), fit="cover")
image bg belajar_siang = Transform("images/bg/ruang_belajar_siang.png", size=(1920, 1080), fit="cover")
image bg belajar_malam = Transform("images/bg/ruang_belajar_malam.png", size=(1920, 1080), fit="cover")
image bg lorong_siang = Transform("images/bg/lorong_kos_siang.png", size=(1920, 1080), fit="cover")
image bg lorong_malam = Transform("images/bg/lorong_kos_malam.png", size=(1920, 1080), fit="cover")
image bg kos_radit = Transform("images/bg/kos_radit.png", size=(1920, 1080), fit="cover")
image bg kampus = Transform("images/bg/kampus_bimbingan.png", size=(1920, 1080), fit="cover")
image bg kafe_ruang = Transform("images/bg/kafe_ruang.png", size=(1920, 1080), fit="cover")
image bg kafe_barista = Transform("images/bg/Cafe Barista.jpeg", size=(1920, 1080), fit="cover")
image bg jalan_kurir = Transform("images/bg/jalan_kurir.png", size=(1920, 1080), fit="cover")
image bg warnet = Transform("images/bg/warnet_jonathan.png", size=(1920, 1080), fit="cover")
image bg dating = Transform("images/bg/tempat_dating.png", size=(1920, 1080), fit="cover")
image bg toko_bunga_depan = Transform("images/bg/toko_bunga_depan.png", size=(1920, 1080), fit="cover")
image bg toko_bunga_dalam = Transform("images/bg/toko_bunga_dalam.png", size=(1920, 1080), fit="cover")
image bg jalan_malam_horror = Transform("images/bg/Jalan Horror.png", size=(1920, 1080), fit="cover")

## =============================================================================
## DAY 7 ENDING SPLASH ARTS (Script Day 7 — auto-loads images/splash/<name>.png)
## =============================================================================

image splash good_ending = _splash_displayable("splash_good_ending", "images/bg/tempat_dating.png")
image splash melamar = _splash_displayable("splash_melamar", "images/bg/main_menu.png")
image splash success_cost = _splash_displayable("splash_success_cost", "images/bg/kampus_bimbingan.png")
image splash humble_beginning = _splash_displayable("splash_humble_beginning", "images/bg/toko_bunga_depan.png")
image splash lulus_kehilangan = _splash_displayable("splash_lulus_kehilangan", "images/bg/kamar_mc_malam.png")
image splash drop_out = _splash_displayable("splash_drop_out", "images/bg/lorong_kos_malam.png")
image splash the_worst_outcome = _splash_displayable("splash_the_worst_outcome", "images/bg/kamar_mc_malam.png")


## =============================================================================
## CHARACTER SPRITES & PROPS (Synchronized Outfits & Expressions)
## =============================================================================

# --- KEVIN: Outfit 1 (Casual Hoodie — Outdoor, Warnet, Jalan Malam) ---
image kevin = Transform("images/sprites/Kevin.png", ysize=900, fit="contain")
image kevin biasa = Transform("images/sprites/Kevin.png", ysize=900, fit="contain")
image kevin senyum = Transform("images/sprites/Kevin senyum.png", ysize=900, fit="contain")
image kevin kesel = Transform("images/sprites/Kevin kesel.png", ysize=900, fit="contain")

# --- KEVIN: Outfit 2 (Kos / Sleepwear — Kamar Kos, Ruang Belajar, Lorong, Karaoke) ---
image kevin kos = Transform("images/sprites/Kevin kos biasa.png", ysize=900, fit="contain")
image kevin kos biasa = Transform("images/sprites/Kevin kos biasa.png", ysize=900, fit="contain")
image kevin kos senyum = Transform("images/sprites/Kevin kos senyum.png", ysize=900, fit="contain")
image kevin kos kesel = Transform("images/sprites/Kevin kos kesel.png", ysize=900, fit="contain")
image kevin kos kaget = Transform("images/sprites/Kevin kos kaget.png", ysize=900, fit="contain")

# --- KEVIN: Outfit 3 (Kampus / Skripsi — Kemeja Telkom University & Dasi Merah) ---
image kevin skripsi = Transform("images/sprites/Kevin skripsi.png", ysize=900, fit="contain")
image kevin skripsi biasa = Transform("images/sprites/Kevin skripsi.png", ysize=900, fit="contain")
image kevin skripsi fokus = Transform("images/sprites/Kevin skripsi fokus.png", ysize=900, fit="contain")

# --- KEVIN: Outfit 4 (Date 1 — Blazer Abu & Kaos Hitam) ---
image kevin date = Transform("images/sprites/Kevin date.png", ysize=900, fit="contain")
image kevin date biasa = Transform("images/sprites/Kevin date.png", ysize=900, fit="contain")
image kevin date senyum = Transform("images/sprites/Kevin date senyum.png", ysize=900, fit="contain")
image kevin date teasing = Transform("images/sprites/Kevin date teasing.png", ysize=900, fit="contain")

# --- KEVIN: Outfit 5 (Date 2 Toko Bunga — Cardigan Abu & Syal Hitam) ---
image kevin bunga = Transform("images/sprites/Kevin date bunga.png", ysize=900, fit="contain")
image kevin bunga biasa = Transform("images/sprites/Kevin date bunga.png", ysize=900, fit="contain")
image kevin bunga senyum = Transform("images/sprites/Kevin date bunga senyum.png", ysize=900, fit="contain")
image kevin bunga nyengir = Transform("images/sprites/Kevin date bunga nyengir.png", ysize=900, fit="contain")

# --- KEVIN: Outfit 6 & 7 (Pekerjaan Paruh Waktu — Barista & Kurir) ---
image kevin barista = Transform("images/sprites/Kevin Barista.png", ysize=900, fit="contain")
image kevin kurir = Transform("images/sprites/Kevin kurir.png", ysize=900, fit="contain")

# --- ALYA: Outfit Date 1 (Coat Abu & Syal Biru) ---
image alya = Transform("images/sprites/Alya date 2.png", ysize=940, fit="contain")
image alya biasa = Transform("images/sprites/Alya date 2.png", ysize=940, fit="contain")
image alya senyum = Transform("images/sprites/Alya date 2 senyum.png", ysize=940, fit="contain")
image alya tawa = Transform("images/sprites/Alya date 2 tawa.png", ysize=940, fit="contain")

# --- ALYA: Outfit Kerja / Date 2 Toko Bunga (Turtleneck Hitam & Lanyard ID) ---
image alya kerja = Transform("images/sprites/Alya date bunga biasa.png", ysize=940, fit="contain")
image alya kerja biasa = Transform("images/sprites/Alya date bunga biasa.png", ysize=940, fit="contain")
image alya kerja senyum = Transform("images/sprites/Alya date bunga senyum.png", ysize=940, fit="contain")
image alya kerja shock = Transform("images/sprites/Alya date bunga shock.png", ysize=940, fit="contain")

# --- PROP: Buket Bunga untuk Alya (Day 5 Date 2) ---
image prop bunga_alya = Transform("images/sprites/bunga untuk alya.png", ysize=560, fit="contain")

# --- DOSEN PEMBIMBING (Cropped bottom transparent margin so torso sits flush) ---
image dosen = Transform(Crop((0, 0, 1100, 1252), "images/sprites/Dospem.png"), ysize=920, fit="contain")
image dosen biasa = Transform(Crop((0, 0, 1100, 1252), "images/sprites/Dospem.png"), ysize=920, fit="contain")
image dosen kesel = Transform(Crop((0, 0, 1100, 1252), "images/sprites/Dospem kesel.png"), ysize=920, fit="contain")
image dosen teriak = Transform(Crop((0, 0, 1100, 1252), "images/sprites/Dospem teriak.png"), ysize=920, fit="contain")

# --- JONATHAN (Warnet / Teman Kuliah) ---
image jonathan = Transform("images/sprites/Jonatan.png", ysize=900, fit="contain")
image jonathan biasa = Transform("images/sprites/Jonatan.png", ysize=900, fit="contain")
image jonathan senyum = Transform("images/sprites/Jonatan senyum.png", ysize=900, fit="contain")
image jonathan ketawa = Transform("images/sprites/Jonatan ketawa.png", ysize=900, fit="contain")
image jonathan serius = Transform("images/sprites/Jonatan serius.png", ysize=900, fit="contain")

# --- RADIT (Tetangga Kos / Karaoke) ---
image radit = Transform("images/sprites/Radit.png", ysize=900, fit="contain")
image radit biasa = Transform("images/sprites/Radit.png", ysize=900, fit="contain")
image radit nyengir = Transform("images/sprites/Radit nyengir.png", ysize=900, fit="contain")
image radit ketawa = Transform("images/sprites/Radit ketawa.png", ysize=900, fit="contain")

# --- KUNTILANAK (Updated Manga Ink Sprite — Special Event Horror Day 4) ---
image kuntilanak = Transform("images/sprites/char_kuntilanak.png", ysize=950, fit="contain")


## =============================================================================
## TRANSFORMS & VISUAL EFFECTS
## =============================================================================

transform pos_center:
    xalign 0.5
    yalign 1.0
    yoffset 30

transform pos_left:
    xalign 0.24
    yalign 1.0
    yoffset 30

transform pos_right:
    xalign 0.76
    yalign 1.0
    yoffset 30

transform pos_prop_center:
    xalign 0.5
    yalign 0.44
    alpha 0.0
    zoom 0.85
    parallel:
        easein 0.35 alpha 1.0
    parallel:
        easeout_back 0.42 zoom 1.0

transform ghost_far:
    xalign 0.52
    yalign 0.72
    zoom 0.42
    alpha 0.0
    easein 0.8 alpha 0.72
    block:
        easein 1.8 yoffset -10 alpha 0.58
        easeout 1.8 yoffset 8 alpha 0.76
        repeat

transform ghost_float:
    xalign 0.5
    yalign 0.92
    zoom 1.0
    alpha 0.0
    easein 0.35 alpha 0.96
    block:
        easein 1.4 yoffset -22 alpha 0.88
        easeout 1.4 yoffset 14 alpha 0.98
        repeat

transform horror_flash:
    linear 0.05 xoffset -18 yoffset 8
    linear 0.05 xoffset 18 yoffset -8
    linear 0.05 xoffset -14 yoffset -6
    linear 0.05 xoffset 14 yoffset 6
    linear 0.05 xoffset -8 yoffset 4
    linear 0.05 xoffset 0 yoffset 0

define flash_red = Fade(0.08, 0.05, 0.25, color="#7f1d1d")
define flash_white = Fade(0.1, 0.05, 0.3, color="#ffffff")


## =============================================================================
## CHARACTERS
## =============================================================================

define k = Character("Kevin", color="#642ca9", what_color="#001514")
define k_chat = Character("Kevin (Chat)", color="#642ca9", what_color="#001514")
define a = Character("Alya", color="#c72b72", what_color="#001514")
define a_chat = Character("Alya (Chat)", color="#c72b72", what_color="#001514")
define j = Character("Jonathan", color="#483d9e", what_color="#001514")
define j_chat = Character("Jonathan (Chat)", color="#483d9e", what_color="#001514")
define r = Character("Radit", color="#3d734d", what_color="#001514")
define r_chat = Character("Radit (Chat)", color="#3d734d", what_color="#001514")
define d = Character("Dosen Pembimbing", color="#8c5414", what_color="#001514")
define d_chat = Character("Dosen Pembimbing (Chat)", color="#8c5414", what_color="#001514")
define h = Character("???", color="#ae1424", what_color="#001514")
define hp = Character("Notifikasi HP", color="#642ca9", what_color="#001514")
define cust = Character("Pelanggan", color="#47595b", what_color="#001514")


## =============================================================================
## AUDIO DEFINITIONS (BGM & SFX — includes newest composer tracks!)
## =============================================================================

define audio.bgm_main_menu = "audio/bgm/bgm_mainMenu.mp3"
define audio.bgm_daily = "audio/bgm/bgm_morning.mp3"
define audio.bgm_campus = "audio/bgm/campus_working.wav"
define audio.bgm_casual = "audio/bgm/casual_friendship.wav"
define audio.bgm_romance = "audio/bgm/bgm_dating1.mp3"
define audio.bgm_dating2 = "audio/bgm/bgm_dating2.mp3"
define audio.bgm_chapter_complete = "audio/bgm/bgm_chapterComplete.ogg"
define audio.bgm_night = "audio/bgm/night_melancholic.wav"
define audio.bgm_horror = "audio/bgm/horror_suspense.wav"
define audio.bgm_drama = "audio/bgm/drama_emotional.wav"
define audio.bgm_ending_good = "audio/bgm/ending_hopeful.wav"
define audio.bgm_ending_warm = "audio/bgm/romance_date.wav"
define audio.bgm_ending_bad = "audio/bgm/ending_sad.wav"

define audio.sfx_click = "audio/sfx/ui_click.wav"
define audio.sfx_notif = "audio/sfx/sfx_notif.mp3"
define audio.sfx_typing = "audio/sfx/keyboard_typing.wav"
define audio.sfx_footstep = "audio/sfx/footsteps.wav"
define audio.sfx_door = "audio/sfx/door_open.wav"
define audio.sfx_cash = "audio/sfx/cash_gain.wav"
define audio.sfx_heartbeat = "audio/sfx/heartbeat.wav"
define audio.sfx_stinger = "audio/sfx/horror_stinger.wav"
define audio.sfx_laugh = "audio/sfx/horror_laugh.wav"
define audio.sfx_karaoke = "audio/sfx/karaoke_chord.wav"
