## Bojongsoang Story — Assets, Characters, Transforms & Audio Definitions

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
image bg kafe_barista = Transform("images/bg/kafe_barista.png", size=(1920, 1080), fit="cover")
image bg jalan_kurir = Transform("images/bg/jalan_kurir.png", size=(1920, 1080), fit="cover")
image bg warnet = Transform("images/bg/warnet_jonathan.png", size=(1920, 1080), fit="cover")
image bg dating = Transform("images/bg/tempat_dating.png", size=(1920, 1080), fit="cover")
image bg toko_bunga_depan = Transform("images/bg/toko_bunga_depan.png", size=(1920, 1080), fit="cover")
image bg toko_bunga_dalam = Transform("images/bg/toko_bunga_dalam.png", size=(1920, 1080), fit="cover")
image bg jalan_malam_horror = Transform("images/bg/jalan_malam_horror.png", size=(1920, 1080), fit="cover")


## =============================================================================
## CHARACTER SPRITES (Transparent PNGs, normalized height ~880px)
## =============================================================================

image kevin = Transform("images/sprites/kevin.png", ysize=900, fit="contain")
image alya happy = Transform("images/sprites/alya_happy.png", ysize=870, fit="contain")
image alya blush = Transform("images/sprites/alya_blush.png", ysize=870, fit="contain")
image alya sad = Transform("images/sprites/alya_sad.png", ysize=870, fit="contain")
image jonathan = Transform("images/sprites/jonathan.png", ysize=900, fit="contain")
image radit = Transform("images/sprites/radit.png", ysize=900, fit="contain")
image dosen = Transform("images/sprites/dosen.png", ysize=910, fit="contain")
image kuntilanak = Transform("images/sprites/kuntilanak.png", ysize=930, fit="contain")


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

transform ghost_float:
    xalign 0.5
    yalign 0.92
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

define k = Character("Kevin", color="#60a5fa", what_color="#f8fafc")
define a = Character("Alya", color="#fb7185", what_color="#fff1f2")
define j = Character("Jonathan", color="#a78bfa", what_color="#f5f3ff")
define r = Character("Radit", color="#34d399", what_color="#ecfdf5")
define d = Character("Dosen Pembimbing", color="#fbbf24", what_color="#fefce8")
define h = Character("???", color="#ef4444", what_color="#fee2e2")
define hp = Character("Notifikasi HP", color="#38bdf8", what_color="#e0f2fe")
define cust = Character("Pelanggan", color="#cbd5e1", what_color="#f8fafc")


## =============================================================================
## AUDIO DEFINITIONS (BGM & SFX)
## =============================================================================

define audio.bgm_daily = "audio/bgm/daily_life.wav"
define audio.bgm_campus = "audio/bgm/campus_working.wav"
define audio.bgm_casual = "audio/bgm/casual_friendship.wav"
define audio.bgm_romance = "audio/bgm/romance_date.wav"
define audio.bgm_night = "audio/bgm/night_melancholic.wav"
define audio.bgm_horror = "audio/bgm/horror_suspense.wav"
define audio.bgm_drama = "audio/bgm/drama_emotional.wav"
define audio.bgm_ending_good = "audio/bgm/ending_hopeful.wav"
define audio.bgm_ending_bad = "audio/bgm/ending_sad.wav"

define audio.sfx_click = "audio/sfx/ui_click.wav"
define audio.sfx_notif = "audio/sfx/phone_notif.wav"
define audio.sfx_typing = "audio/sfx/keyboard_typing.wav"
define audio.sfx_footstep = "audio/sfx/footsteps.wav"
define audio.sfx_door = "audio/sfx/door_open.wav"
define audio.sfx_cash = "audio/sfx/cash_gain.wav"
define audio.sfx_heartbeat = "audio/sfx/heartbeat.wav"
define audio.sfx_stinger = "audio/sfx/horror_stinger.wav"
define audio.sfx_laugh = "audio/sfx/horror_laugh.wav"
define audio.sfx_karaoke = "audio/sfx/karaoke_chord.wav"
