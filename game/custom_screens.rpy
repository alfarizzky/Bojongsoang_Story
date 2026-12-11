## Bojongsoang Story — Custom UI Screens (1920x1080)
## Visual Direction: "Petal & Ink — Bojongsoang Indie Anime Notebook"
## Custom Palette:
##   - Ink Black    (#001514) : crisp outlines, hard shadows, high-contrast body text
##   - Dry Sage     (#BBC7A4) : calm notebook memo cards, academic/money accents
##   - Petal Frost  (#FFE1EA) : tactile anime paper dialogue box, cards, pills, modals
##   - Violet       (#FFA0FD) : soft romantic hover glow & highlights
##   - Indigo Bloom (#642CA9) : signature accent, headings, nameplates, active controls

## =============================================================================
## MAIN MENU CUSTOM ASSETS & TRANSFORMS
## =============================================================================

image menu_video_bg = Movie(play="gui/mainmenu/animasi main menu.mp4", loop=True, size=(1920, 1080))

transform menu_chara_float:
    xalign 0.86
    yalign 0.54
    block:
        easein_quad 2.2 yoffset -18
        easeout_quad 2.2 yoffset 18
        repeat

transform menu_btn_hover:
    on idle:
        easein 0.14 zoom 1.0
    on hover:
        easeout 0.14 zoom 1.045

transform hud_btn_hover:
    on idle:
        easein 0.14 zoom 1.0
    on hover:
        easeout 0.14 zoom 1.06


## =============================================================================
## OVERRIDE DIALOGUE BOX & CHOICE STYLES (PETAL FROST + INK BLACK + INDIGO BLOOM)
## =============================================================================

style window:
    xalign 0.5
    xsize 1660
    yalign 0.968
    ysize 262
    padding (48, 30, 48, 34)
    background Frame(Solid("#ffe1eaf2"), 0, 0)

style namebox:
    xpos 138
    ypos -44
    xanchor 0.0
    xsize None
    ysize 54
    padding (28, 8, 28, 8)
    background Solid("#642ca9")

style say_label:
    font gui.name_text_font
    size 31
    bold True
    color "#ffe1ea"
    outlines [ (0, "#001514", 0, 0) ]

style say_dialogue:
    font gui.text_font
    size 32
    color "#001514"
    line_spacing 8
    xpos 22
    ypos 26
    xsize 1540
    outlines []

style choice_vbox:
    xalign 0.5
    ypos 470
    yanchor 0.5
    spacing 20

style choice_button:
    xsize 1000
    ysize None
    padding (36, 20, 36, 20)
    background Solid("#ffe1eaf5")
    hover_background Solid("#ffa0fdf2")
    insensitive_background Solid("#d9d1d5aa")

style choice_button_text:
    font gui.text_font
    size 30
    bold True
    xalign 0.5
    color "#642ca9"
    hover_color "#001514"
    insensitive_color "#6b7280"


## =============================================================================
## CUSTOM MAIN MENU (ANIMATED VIDEO + CUSTOM TITLE + SILHOUETTE + 4 PILL BUTTONS)
## =============================================================================

screen main_menu():
    tag menu

    # Static fallback underlay + looping animated MP4 background
    add Transform("images/bg/main_menu.png", size=(1920, 1080), fit="cover")
    add "menu_video_bg"

    # Light Ink Black atmospheric tint (no bulky black sidebar!)
    add Solid("#00151458")

    # Floating Character Silhouette on right
    add Transform(Crop((400, 160, 1400, 1720), "gui/mainmenu/Asset_chara_for_Interface.png"), ysize=860, fit="contain") at menu_chara_float

    # Open Left Column: Brand Pill + Title Game.png + 4 Custom Pill Buttons
    vbox:
        xpos 96
        yalign 0.5
        spacing 16

        frame:
            background Solid("#001514d9")
            padding (18, 7)
            text "MBC LABORATORY WORKSHOP 2026 • GAME TECH":
                size 16
                bold True
                color "#bbc7a4"
                kerning 1

        add Transform(Crop((16, 60, 3920, 860), "gui/mainmenu/Title Game.png"), xsize=740, fit="contain")

        frame:
            background Solid("#642ca9")
            padding (22, 8)
            text "7 Hari  •  Skripsi  •  Kerja  •  Cinta":
                size 20
                bold True
                color "#ffe1ea"

        null height 10

        # 4 Custom Cropped Main Menu Buttons (Play, Load Game, Options, Quit)
        vbox:
            spacing 10

            imagebutton:
                idle Transform(Crop((310, 440, 2100, 715), "gui/mainmenu/Play Button.png"), xsize=350, fit="contain")
                hover Transform(Crop((310, 440, 2100, 715), "gui/mainmenu/Play Button.png"), xsize=350, fit="contain", matrixcolor=TintMatrix("#ffe8ff"))
                at menu_btn_hover
                action [ Play("sound", "audio/sfx/ui_click.wav"), Start() ]

            imagebutton:
                idle Transform(Crop((310, 440, 2100, 715), "gui/mainmenu/Load Game Button.png"), xsize=350, fit="contain")
                hover Transform(Crop((310, 440, 2100, 715), "gui/mainmenu/Load Game Button.png"), xsize=350, fit="contain", matrixcolor=TintMatrix("#ffe8ff"))
                at menu_btn_hover
                action [ Play("sound", "audio/sfx/ui_click.wav"), ShowMenu("load") ]

            imagebutton:
                idle Transform(Crop((310, 440, 2100, 715), "gui/mainmenu/Options Button.png"), xsize=350, fit="contain")
                hover Transform(Crop((310, 440, 2100, 715), "gui/mainmenu/Options Button.png"), xsize=350, fit="contain", matrixcolor=TintMatrix("#ffe8ff"))
                at menu_btn_hover
                action [ Play("sound", "audio/sfx/ui_click.wav"), ShowMenu("preferences") ]

            imagebutton:
                idle Transform(Crop((310, 440, 2100, 715), "gui/mainmenu/Quit Button.png"), xsize=350, fit="contain")
                hover Transform(Crop((310, 440, 2100, 715), "gui/mainmenu/Quit Button.png"), xsize=350, fit="contain", matrixcolor=TintMatrix("#ffe8ff"))
                at menu_btn_hover
                action [ Play("sound", "audio/sfx/ui_click.wav"), Quit(confirm=False) ]

        null height 6

        hbox:
            spacing 16
            yalign 0.5
            textbutton "Tentang Game":
                action [ Play("sound", "audio/sfx/ui_click.wav"), ShowMenu("about") ]
                background Solid("#001514cc")
                hover_background Solid("#642ca9")
                padding (20, 8)
                text_size 18
                text_bold True
                text_color "#ffe1ea"
            text "v1.1 • Bojongsoang Story":
                size 17
                color "#ffe1ea"
                yalign 0.5


## =============================================================================
## ULTRA-CLEAN HUD: SINGLE FLOATING NOTEBOOK / CATATAN BUTTON (TOP-RIGHT)
## =============================================================================

screen status_hud():
    zorder 50

    if hud_visible and not main_menu:
        vbox:
            xalign 1.0
            yalign 0.0
            xoffset -32
            yoffset 24
            spacing 6

            frame:
                background Solid("#001514")
                padding (4, 4, 8, 8)
                button:
                    at hud_btn_hover
                    action [ Play("sound", "audio/sfx/ui_click.wav"), Show("target_guide_modal") ]
                    background Solid("#ffe1ea")
                    hover_background Solid("#ffa0fd")
                    xsize 82
                    ysize 82
                    padding (8, 8)
                    add Transform("gui/icon hud/icon_catatan.png", xsize=64, ysize=64, fit="contain") align (0.5, 0.5)

            frame:
                xalign 0.5
                background Solid("#642ca9")
                padding (14, 4)
                text "DAY [day]":
                    size 16
                    bold True
                    color "#ffe1ea"

define config.overlay_screens += [ "status_hud" ]


## =============================================================================
## STATUS CHANGE TOAST NOTIFICATION (INK BLACK + PETAL FROST PILL)
## =============================================================================

transform toast_slide:
    on show:
        alpha 0.0 yoffset -20
        easein 0.25 alpha 1.0 yoffset 0
    on hide:
        easeout 0.25 alpha 0.0 yoffset -20

screen status_toast():
    zorder 90
    timer 2.6 action Hide("status_toast")

    frame at toast_slide:
        xalign 0.5
        ypos 26
        padding (28, 13, 28, 13)
        background Solid("#001514f0")

        hbox:
            spacing 14
            yalign 0.5
            add Solid(toast_accent, xsize=10, ysize=28) yalign 0.5
            text "[toast_message]":
                size 24
                bold True
                color "#ffe1ea"
                yalign 0.5


## =============================================================================
## ACTIVITY SELECTION SCREEN (POLAROID LOCATION THUMBNAIL CARDS!)
## =============================================================================

screen activity_selector(current_day, slot_num):
    modal True
    zorder 70

    add Solid("#001514b0")

    frame:
        xalign 0.5
        yalign 0.5
        xsize 1520
        ysize 850
        background Solid("#001514")
        padding (5, 5, 11, 11)

        frame:
            xfill True
            yfill True
            padding (40, 30, 40, 30)
            background Solid("#fff3f7")

            vbox:
                xfill True
                spacing 14

                text "AGENDA BOJONGSOANG — DAY [current_day] ([get_slot_name(slot_num)])":
                    size 34
                    bold True
                    color "#642ca9"

                text "Pilih tujuan Kevin hari ini — aktivitas yang sama boleh dipilih di kedua slot.":
                    size 20
                    color "#3a4949"

                add Solid("#bbc7a4", xsize=1420, ysize=4)

                grid 2 3:
                    xfill True
                    spacing 22

                    # 1. Progres Skripsi (Thumbnail: kampus_bimbingan)
                    button:
                        style "activity_card"
                        action [ Play("sound", "audio/sfx/ui_click.wav"), Return("skripsi") ]
                        hbox:
                            spacing 18
                            yalign 0.5
                            frame:
                                background Solid("#001514")
                                padding (4, 4)
                                add Transform("images/bg/kampus_bimbingan.png", size=(198, 152), fit="cover")
                            vbox:
                                spacing 6
                                xsize 435
                                text "Progres Skripsi":
                                    size 25
                                    bold True
                                    color "#642ca9"
                                frame:
                                    background Solid("#642ca9")
                                    padding (12, 4)
                                    text ("100% SELESAI" if thesis >= 100 else "+18% Skripsi"):
                                        size 16
                                        bold True
                                        color "#ffe1ea"
                                text "Kerjakan revisi di kos atau bimbingan dosen di kampus.":
                                    size 18
                                    color "#001514"
                                text "Biaya: Rp0  •  Slot 1 & 2":
                                    size 15
                                    color "#4a5a5a"

                    # 2. Kerja Barista (Thumbnail: Cafe Barista)
                    button:
                        style "activity_card"
                        action [ Play("sound", "audio/sfx/ui_click.wav"), Return("barista") ]
                        hbox:
                            spacing 18
                            yalign 0.5
                            frame:
                                background Solid("#001514")
                                padding (4, 4)
                                add Transform("images/bg/Cafe Barista.jpeg", size=(198, 152), fit="cover")
                            vbox:
                                spacing 6
                                xsize 435
                                text "Kerja – Barista":
                                    size 25
                                    bold True
                                    color "#642ca9"
                                frame:
                                    background Solid("#5d744e")
                                    padding (12, 4)
                                    text "+Rp75.000":
                                        size 16
                                        bold True
                                        color "#ffe1ea"
                                text "Ambil shift meracik kopi di kafe sekitar Bojongsoang.":
                                    size 18
                                    color "#001514"
                                text "Lokasi: Kafe Bojongsoang":
                                    size 15
                                    color "#4a5a5a"

                    # 3. Kerja Kurir (Thumbnail: jalan_kurir)
                    button:
                        style "activity_card"
                        action [ Play("sound", "audio/sfx/ui_click.wav"), Return("kurir") ]
                        hbox:
                            spacing 18
                            yalign 0.5
                            frame:
                                background Solid("#001514")
                                padding (4, 4)
                                add Transform("images/bg/jalan_kurir.png", size=(198, 152), fit="cover")
                            vbox:
                                spacing 6
                                xsize 435
                                text "Kerja – Kurir":
                                    size 25
                                    bold True
                                    color "#642ca9"
                                frame:
                                    background Solid("#5d744e")
                                    padding (12, 4)
                                    text "+Rp75.000":
                                        size 16
                                        bold True
                                        color "#ffe1ea"
                                text "Antar pesanan makanan & paket keliling area kampus.":
                                    size 18
                                    color "#001514"
                                text "Lokasi: Jalanan Bojongsoang":
                                    size 15
                                    color "#4a5a5a"

                    # 4. Hangout Warnet (Thumbnail: warnet_jonathan — Slot 1 ONLY)
                    button:
                        style "activity_card"
                        sensitive (slot_num == 1 and can_afford_warnet())
                        action [ Play("sound", "audio/sfx/ui_click.wav"), Return("warnet") ]
                        hbox:
                            spacing 18
                            yalign 0.5
                            frame:
                                background Solid("#001514")
                                padding (4, 4)
                                add Transform("images/bg/warnet_jonathan.png", size=(198, 152), fit="cover")
                            vbox:
                                spacing 6
                                xsize 435
                                text "Hangout – Warnet":
                                    size 25
                                    bold True
                                    color ("#642ca9" if (slot_num == 1 and can_afford_warnet()) else "#6b7280")
                                frame:
                                    background Solid("#b91c1c" if (slot_num == 1 and can_afford_warnet()) else "#6b7280")
                                    padding (12, 4)
                                    text "-Rp30.000 • Slot 1":
                                        size 16
                                        bold True
                                        color "#ffe1ea"
                                if slot_num != 1:
                                    text "Terkunci — Hanya tersedia pada Slot 1 (Pagi–Siang).":
                                        size 18
                                        color "#4a5a5a"
                                elif can_afford_warnet():
                                    text "Mabar game bareng Jonathan buat melepas penat.":
                                        size 18
                                        color "#001514"
                                elif date_scheduled_today and can_afford(COST_WARNET):
                                    text "Sisakan Rp30.000 untuk Date bersama Alya hari ini!":
                                        size 18
                                        color "#b91c1c"
                                else:
                                    text "Saldo tidak mencukupi (butuh Rp30.000).":
                                        size 18
                                        color "#b91c1c"
                                text "Lokasi: Warnet Bareng Jonathan":
                                    size 15
                                    color "#4a5a5a"

                    # 5. Hangout Karaoke (Thumbnail: kos_radit — Slot 2 ONLY)
                    button:
                        style "activity_card"
                        sensitive (slot_num == 2)
                        action [ Play("sound", "audio/sfx/ui_click.wav"), Return("karaoke") ]
                        hbox:
                            spacing 18
                            yalign 0.5
                            frame:
                                background Solid("#001514")
                                padding (4, 4)
                                add Transform("images/bg/kos_radit.png", size=(198, 152), fit="cover")
                            vbox:
                                spacing 6
                                xsize 435
                                text "Hangout – Karaoke":
                                    size 25
                                    bold True
                                    color ("#642ca9" if slot_num == 2 else "#6b7280")
                                frame:
                                    background Solid("#642ca9" if slot_num == 2 else "#6b7280")
                                    padding (12, 4)
                                    text "Rp0 • Tidur Larut":
                                        size 16
                                        bold True
                                        color "#ffe1ea"
                                if slot_num == 2:
                                    text "Nyanyi santai di kos Radit. Peringatan: Slot 1 besok hangus!":
                                        size 18
                                        color "#001514"
                                else:
                                    text "Terkunci — Hanya tersedia pada Slot 2 (Sore–Malam).":
                                        size 18
                                        color "#4a5a5a"
                                text "Tidak mengubah Uang / Skripsi / Love":
                                    size 15
                                    color "#4a5a5a"

                    # 6. Cozy Dry Sage Sticky-Note Status Card (Money Icon + Love Heart Icon!)
                    frame:
                        background Solid("#001514")
                        padding (3, 3, 7, 7)
                        xsize 698
                        ysize 196
                        frame:
                            background Solid("#d6dfc5")
                            xfill True
                            yfill True
                            padding (22, 16)
                            hbox:
                                xfill True
                                yalign 0.5
                                spacing 16
                                vbox:
                                    spacing 8
                                    xsize 460
                                    text "CATATAN STATUS KEVIN":
                                        size 20
                                        bold True
                                        color "#001514"
                                    hbox:
                                        spacing 12
                                        yalign 0.5
                                        add Transform("gui/icon hud/icon_uang.png", xsize=58, ysize=26, fit="contain") yalign 0.5
                                        text "{b}[format_rupiah(money)]{/b}  (Target Rp400k)":
                                            size 19
                                            color "#001514"
                                    text "Skripsi: {b}[thesis]%{/b}  (Target 100%)":
                                        size 19
                                        color "#001514"
                                    text "Love Alya: {b}[love]%{/b}  •  Sisakan Rp30k untuk Date!":
                                        size 16
                                        color "#3a4949"
                                add Transform(get_love_icon_path(love), xsize=86, ysize=86, fit="contain") yalign 0.5

style activity_card:
    xsize 698
    ysize 196
    padding (16, 14)
    background Solid("#ffe1ea")
    hover_background Solid("#ffa0fd")
    insensitive_background Solid("#ddd4d8bb")


## =============================================================================
## DAY TRANSITION CALENDAR NOTEBOOK BANNER
## =============================================================================

transform banner_fade:
    on show:
        alpha 0.0
        easein 0.42 alpha 1.0
    on hide:
        easeout 0.42 alpha 0.0

screen day_banner(day_title, day_sub):
    zorder 80
    add Solid("#001514f0") at banner_fade

    frame at banner_fade:
        xalign 0.5
        yalign 0.5
        xsize 780
        ysize 360
        background Solid("#001514")
        padding (4, 4, 12, 12)

        frame:
            xfill True
            yfill True
            background Solid("#ffe1ea")
            padding (0, 0)

            vbox:
                xfill True
                spacing 22

                frame:
                    xfill True
                    ysize 64
                    background Solid("#642ca9")
                    text "B O J O N G S O A N G   S T O R Y":
                        size 21
                        bold True
                        color "#ffe1ea"
                        align (0.5, 0.5)

                text "[day_title]":
                    size 80
                    bold True
                    color "#001514"
                    xalign 0.5

                add Solid("#bbc7a4", xsize=280, ysize=6) xalign 0.5

                text "[day_sub]":
                    size 30
                    bold True
                    color "#642ca9"
                    xalign 0.5


## =============================================================================
## BUKU CATATAN KEVIN — OBJEKTIF & STATUS MODAL (LOVE METER = HEART ICON ONLY!)
## =============================================================================

screen target_guide_modal():
    modal True
    zorder 120

    add Solid("#001514b0")

    frame:
        xalign 0.5
        yalign 0.5
        xsize 1040
        background Solid("#001514")
        padding (4, 4, 12, 12)

        frame:
            xfill True
            padding (38, 30, 38, 30)
            background Solid("#fff3f7")

            vbox:
                spacing 16
                xfill True

                hbox:
                    xfill True
                    text "BUKU CATATAN — STATUS & OBJEKTIF":
                        size 31
                        bold True
                        color "#642ca9"
                        yalign 0.5
                    textbutton "Tutup ✕":
                        action [ Play("sound", "audio/sfx/ui_click.wav"), Hide("target_guide_modal") ]
                        xalign 1.0
                        background Solid("#001514")
                        hover_background Solid("#642ca9")
                        padding (24, 10)
                        text_size 19
                        text_bold True
                        text_color "#ffe1ea"

                add Solid("#bbc7a4", xsize=950, ysize=4)

                # Day & Slot Banner Pill
                frame:
                    xfill True
                    background Solid("#642ca9")
                    padding (20, 10)
                    text "DAY [day] / 7  •  [get_slot_name(current_slot)]  —  [get_day_subtitle(day)]":
                        size 21
                        bold True
                        color "#ffe1ea"
                        xalign 0.5

                # 3 Status Cards: Uang | Skripsi | Love Meter (Heart Icon ONLY!)
                hbox:
                    xfill True
                    spacing 18

                    # Card 1: Keuangan
                    frame:
                        xsize 304
                        ysize 210
                        background Solid("#001514")
                        padding (3, 3, 6, 6)
                        frame:
                            xfill True
                            yfill True
                            background Solid("#ffe1ea")
                            padding (14, 14)
                            vbox:
                                xalign 0.5
                                spacing 10
                                text "KEUANGAN":
                                    size 16
                                    bold True
                                    color "#642ca9"
                                    xalign 0.5
                                add Transform("gui/icon hud/icon_uang.png", xsize=100, ysize=44, fit="contain") xalign 0.5
                                text "[format_rupiah(money)]":
                                    size 29
                                    bold True
                                    color ("#3d734d" if money >= TARGET_MONEY else "#001514")
                                    xalign 0.5
                                text ("✓ Target Tercapai!" if money >= TARGET_MONEY else "Target >= Rp400.000"):
                                    size 15
                                    bold True
                                    color ("#3d734d" if money >= TARGET_MONEY else "#4a5a5a")
                                    xalign 0.5

                    # Card 2: Progres Skripsi
                    frame:
                        xsize 304
                        ysize 210
                        background Solid("#001514")
                        padding (3, 3, 6, 6)
                        frame:
                            xfill True
                            yfill True
                            background Solid("#ffe1ea")
                            padding (14, 14)
                            vbox:
                                xalign 0.5
                                spacing 12
                                text "PROGRES SKRIPSI":
                                    size 16
                                    bold True
                                    color "#642ca9"
                                    xalign 0.5
                                text "[thesis]%":
                                    size 42
                                    bold True
                                    color ("#3d734d" if thesis >= 100 else "#642ca9")
                                    xalign 0.5
                                bar:
                                    value thesis
                                    range 100
                                    xsize 230
                                    ysize 16
                                    xalign 0.5
                                    left_bar Solid("#3d734d" if thesis >= 100 else "#642ca9")
                                    right_bar Solid("#d9c2cf")
                                text "Target: 100% (+18%/sesi)":
                                    size 15
                                    bold True
                                    color "#4a5a5a"
                                    xalign 0.5

                    # Card 3: Hubungan Alya (100% Love Heart Icon — TANPA BAR!)
                    frame:
                        xsize 304
                        ysize 210
                        background Solid("#001514")
                        padding (3, 3, 6, 6)
                        frame:
                            xfill True
                            yfill True
                            background Solid("#ffe1ea")
                            padding (14, 12)
                            vbox:
                                xalign 0.5
                                spacing 4
                                text "HUBUNGAN ALYA":
                                    size 16
                                    bold True
                                    color "#c72b72"
                                    xalign 0.5
                                add Transform(get_love_icon_path(love), xsize=92, ysize=92, fit="contain") xalign 0.5
                                text "[love]%":
                                    size 24
                                    bold True
                                    color "#001514"
                                    xalign 0.5
                                text "[get_love_status_label(love)]":
                                    size 15
                                    bold True
                                    color ("#c72b72" if love >= TARGET_LOVE_GOOD else "#b91c1c")
                                    xalign 0.5

                # Cozy Dry Sage Notebook Checklist
                frame:
                    xfill True
                    background Solid("#001514")
                    padding (3, 3, 6, 6)
                    frame:
                        xfill True
                        background Solid("#d6dfc5")
                        padding (24, 18)
                        text "{b}CATATAN TARGET DAY 7 & ATURAN PERMAINAN:{/b}\n• {b}Good Ending:{/b} Uang >= Rp400.000, Skripsi 100%, Love Alya >= 50% (Love 100% membuka bonus melamar!).\n• {b}2 Slot Waktu/Hari (Day 1–6):{/b} Pagi–Siang & Sore–Malam. Aktivitas yang sama boleh diulang.\n• {b}Kerja Paruh Waktu:{/b} Kurir & Barista sama-sama memberi {b}+Rp75.000{/b}.\n• {b}Hangout:{/b} Warnet khusus Slot 1 ({b}-Rp30.000{/b}); Karaoke khusus Slot 2 ({b}Rp0{/b}, namun Slot 1 besok hangus!).\n• {b}Date Alya (Day 2 & Day 5 Slot 2):{/b} Terima (-Rp30.000, +30% Love) atau Tolak (-20% Love).":
                            size 19
                            color "#001514"
                            line_spacing 6


## =============================================================================
## ENDING SUMMARY / RESULT SCREEN (WITH LOVE HEART ICON!)
## =============================================================================

screen ending_summary(ending_type, ending_title, ending_desc):
    modal True
    zorder 110

    add Solid("#001514c8")

    frame:
        xalign 0.5
        yalign 0.5
        xsize 1160
        background Solid("#001514")
        padding (5, 5, 13, 13)

        frame:
            xfill True
            padding (52, 40, 52, 40)
            background Solid("#fff3f7")

            vbox:
                xfill True
                spacing 16

                if ending_type == "good_proposal":
                    text "★ GOOD ENDING (TRUE — BONUS MELAMAR ALYA) ★":
                        size 24
                        bold True
                        color "#c72b72"
                        xalign 0.5
                elif ending_type == "good":
                    text "✓ GOOD ENDING TERCAPAI":
                        size 24
                        bold True
                        color "#3d734d"
                        xalign 0.5
                elif ending_type in ("success_cost", "humble", "graduated_loss"):
                    text "◆ ENDING TERCAPAI (LULUS DENGAN KONSEKUENSI)":
                        size 24
                        bold True
                        color "#642ca9"
                        xalign 0.5
                elif ending_type == "dropout":
                    text "✕ ENDING: DROP OUT":
                        size 24
                        bold True
                        color "#b91c1c"
                        xalign 0.5
                else:
                    text "✕ ENDING: THE WORST OUTCOME":
                        size 24
                        bold True
                        color "#b91c1c"
                        xalign 0.5

                text "[ending_title]":
                    size 44
                    bold True
                    color "#001514"
                    xalign 0.5

                add Solid("#bbc7a4", xsize=300, ysize=5) xalign 0.5

                text "[ending_desc]":
                    size 22
                    color "#3a4949"
                    xalign 0.5
                    text_align 0.5

                null height 6

                hbox:
                    xfill True
                    spacing 20

                    frame:
                        xsize 332
                        ysize 176
                        background Solid("#001514")
                        padding (3, 3, 6, 6)
                        frame:
                            xfill True
                            yfill True
                            background Solid("#ffe1ea")
                            padding (14, 14)
                            vbox:
                                xalign 0.5
                                spacing 8
                                text "UANG AKHIR":
                                    size 16
                                    bold True
                                    color "#642ca9"
                                    xalign 0.5
                                text "[format_rupiah(money)]":
                                    size 34
                                    bold True
                                    color ("#3d734d" if money >= TARGET_MONEY else "#b91c1c")
                                    xalign 0.5
                                text ("✓ Target Rp400.000 Tercapai" if money >= TARGET_MONEY else "✕ Target Rp400.000 Belum"):
                                    size 16
                                    bold True
                                    color ("#3d734d" if money >= TARGET_MONEY else "#b91c1c")
                                    xalign 0.5

                    frame:
                        xsize 332
                        ysize 176
                        background Solid("#001514")
                        padding (3, 3, 6, 6)
                        frame:
                            xfill True
                            yfill True
                            background Solid("#ffe1ea")
                            padding (14, 14)
                            vbox:
                                xalign 0.5
                                spacing 8
                                text "PROGRES SKRIPSI":
                                    size 16
                                    bold True
                                    color "#642ca9"
                                    xalign 0.5
                                text "[thesis]%":
                                    size 36
                                    bold True
                                    color ("#3d734d" if thesis >= TARGET_THESIS else "#b91c1c")
                                    xalign 0.5
                                text ("✓ Skripsi 100% Selesai" if thesis >= TARGET_THESIS else "✕ Skripsi Belum 100%"):
                                    size 16
                                    bold True
                                    color ("#3d734d" if thesis >= TARGET_THESIS else "#b91c1c")
                                    xalign 0.5

                    frame:
                        xsize 332
                        ysize 176
                        background Solid("#001514")
                        padding (3, 3, 6, 6)
                        frame:
                            xfill True
                            yfill True
                            background Solid("#ffe1ea")
                            padding (14, 10)
                            vbox:
                                xalign 0.5
                                spacing 4
                                text "HUBUNGAN ALYA":
                                    size 16
                                    bold True
                                    color "#c72b72"
                                    xalign 0.5
                                add Transform(get_love_icon_path(love), xsize=72, ysize=72, fit="contain") xalign 0.5
                                text "[love]% — [get_love_status_label(love)]":
                                    size 15
                                    bold True
                                    color ("#c72b72" if love >= TARGET_LOVE_GOOD else "#b91c1c")
                                    xalign 0.5

                null height 10

                hbox:
                    xalign 0.5
                    spacing 28

                    textbutton "Main Lagi":
                        action [ Play("sound", "audio/sfx/ui_click.wav"), Start() ]
                        background Solid("#642ca9")
                        hover_background Solid("#481d7e")
                        padding (46, 16)
                        text_size 25
                        text_bold True
                        text_color "#ffe1ea"

                    textbutton "Kembali ke Main Menu":
                        action [ Play("sound", "audio/sfx/ui_click.wav"), MainMenu(confirm=False) ]
                        background Solid("#ffe1ea")
                        hover_background Solid("#ffa0fd")
                        padding (46, 16)
                        text_size 25
                        text_bold True
                        text_color "#642ca9"
