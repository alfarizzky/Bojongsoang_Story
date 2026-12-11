## Bojongsoang Story — Custom UI Screens (1920x1080)
## Includes: Status HUD, Activity Selector, Toast Popup, Day Banner, Target Guide,
##           Ending Summary, and Polished Dialogue / Main Menu styling.

## =============================================================================
## OVERRIDE DIALOGUE BOX & CHOICE STYLES FOR CRISP 1920x1080 READABILITY
## =============================================================================

style window:
    xalign 0.5
    xsize 1680
    yalign 0.97
    ysize 270
    padding (48, 28, 48, 36)
    background Solid("#0f172ae6")

style namebox:
    xpos 120
    ypos -56
    xanchor 0.0
    xsize None
    ysize 54
    padding (26, 8, 26, 8)
    background Solid("#1e293bf2")

style say_label:
    font gui.name_text_font
    size 34
    bold True
    outlines [ (2, "#000000cc", 0, 0) ]

style say_dialogue:
    font gui.text_font
    size 33
    color "#f8fafc"
    line_spacing 8
    xpos 24
    ypos 28
    xsize 1540
    outlines [ (1, "#00000088", 0, 1) ]

style choice_vbox:
    xalign 0.5
    ypos 470
    yanchor 0.5
    spacing 20

style choice_button:
    xsize 1020
    ysize None
    padding (36, 20, 36, 20)
    background Solid("#1e293be6")
    hover_background Solid("#b45309f0")
    insensitive_background Solid("#1e293b88")

style choice_button_text:
    font gui.text_font
    size 32
    xalign 0.5
    color "#f8fafc"
    hover_color "#ffffff"
    insensitive_color "#64748b"


## =============================================================================
## CUSTOM MAIN MENU (USES PROVIDED bg_Main Menu.png + STYLISH OVERLAY)
## =============================================================================

screen main_menu():
    tag menu

    add Transform("images/bg/main_menu.png", size=(1920, 1080), fit="cover")

    # Subtle dark gradient strip on the right for crisp menu contrast
    frame:
        xalign 1.0
        yalign 0.5
        xsize 660
        ysize 1080
        background Solid("#0b1120cc")
        padding (64, 80, 64, 80)

        vbox:
            xalign 0.5
            yalign 0.5
            spacing 18

            text "MBC LABORATORY WORKSHOP 2026":
                size 20
                color "#f59e0b"
                bold True
                kerning 2
                xalign 0.0

            text "BOJONGSOANG":
                size 68
                color "#ffffff"
                bold True
                outlines [ (3, "#000000aa", 0, 2) ]
                xalign 0.0

            text "STORY":
                size 56
                color "#fbbf24"
                bold True
                outlines [ (3, "#000000aa", 0, 2) ]
                xalign 0.0

            text "7 Hari • Skripsi • Kerja • Cinta":
                size 24
                color "#cbd5e1"
                xalign 0.0

            null height 34

            vbox:
                spacing 14
                xfill True

                textbutton "Mulai Permainan":
                    action [ Play("sound", "audio/sfx/ui_click.wav"), Start() ]
                    style "bojong_menu_btn_primary"

                textbutton "Muat Permainan (Load)":
                    action [ Play("sound", "audio/sfx/ui_click.wav"), ShowMenu("load") ]
                    style "bojong_menu_btn"

                textbutton "Pengaturan (Preferences)":
                    action [ Play("sound", "audio/sfx/ui_click.wav"), ShowMenu("preferences") ]
                    style "bojong_menu_btn"

                textbutton "Tentang Game (About)":
                    action [ Play("sound", "audio/sfx/ui_click.wav"), ShowMenu("about") ]
                    style "bojong_menu_btn"

                textbutton "Keluar":
                    action [ Play("sound", "audio/sfx/ui_click.wav"), Quit(confirm=False) ]
                    style "bojong_menu_btn"

            null height 30
            text "v1.1 • Visual Novel Ren'Py":
                size 19
                color "#94a3b8"
                xalign 0.0

style bojong_menu_btn_primary:
    xfill True
    ysize 68
    padding (28, 12)
    background Solid("#d97706")
    hover_background Solid("#f59e0b")

style bojong_menu_btn_primary_text:
    size 30
    bold True
    color "#ffffff"
    xalign 0.0
    yalign 0.5

style bojong_menu_btn:
    xfill True
    ysize 60
    padding (28, 10)
    background Solid("#1e293bcc")
    hover_background Solid("#334155ee")

style bojong_menu_btn_text:
    size 27
    color "#e2e8f0"
    hover_color "#fcd34d"
    xalign 0.0
    yalign 0.5


## =============================================================================
## STATUS HUD OVERLAY (TOP BAR DURING GAMEPLAY)
## =============================================================================

screen status_hud():
    zorder 50

    if hud_visible and not main_menu:
        frame:
            xalign 0.5
            ypos 18
            xsize 1840
            ysize 92
            padding (28, 12, 28, 12)
            background Solid("#0f172ad9")

            hbox:
                xfill True
                yalign 0.5
                spacing 26

                # Day & Time Slot Badge
                frame:
                    background Solid("#d97706")
                    padding (20, 8, 20, 8)
                    yalign 0.5
                    vbox:
                        spacing 2
                        text "HARI [day] / 7":
                            size 22
                            bold True
                            color "#ffffff"
                        text "[get_slot_name(current_slot)]":
                            size 17
                            color "#fef3c7"

                # Money Indicator (dengan icon_uang.png dari gui/icon hud/)
                hbox:
                    yalign 0.5
                    spacing 14
                    xsize 340
                    add Transform("gui/icon hud/icon_uang.png", xsize=72, ysize=32, fit="contain") yalign 0.5
                    vbox:
                        yalign 0.5
                        spacing 3
                        hbox:
                            spacing 8
                            text "UANG":
                                size 16
                                bold True
                                color "#94a3b8"
                            if money >= TARGET_MONEY:
                                text "(Target Tercapai!)":
                                    size 15
                                    bold True
                                    color "#4ade80"
                            else:
                                text "(Target: Rp400k)":
                                    size 15
                                    color "#94a3b8"
                        text "[format_rupiah(money)]":
                            size 27
                            bold True
                            color ("#4ade80" if money >= TARGET_MONEY else "#fbbf24")

                # Thesis Progress Indicator + Bar
                vbox:
                    yalign 0.5
                    spacing 6
                    xsize 345
                    hbox:
                        xfill True
                        text "PROGRES SKRIPSI":
                            size 17
                            bold True
                            color "#94a3b8"
                        text "[thesis]%":
                            size 20
                            bold True
                            color ("#4ade80" if thesis >= 100 else "#38bdf8")
                            xalign 1.0
                    bar:
                        value thesis
                        range 100
                        xsize 345
                        ysize 16
                        left_bar Solid("#22c55e" if thesis >= 100 else "#0ea5e9")
                        right_bar Solid("#334155")

                # Love Meter Alya (dengan 6 state ikon hati terbaru dari gui/icon hud/)
                hbox:
                    yalign 0.5
                    spacing 14
                    xsize 390
                    add Transform(get_love_icon_path(love), xsize=64, ysize=64, fit="contain") yalign 0.5
                    vbox:
                        yalign 0.5
                        spacing 6
                        xsize 310
                        hbox:
                            xfill True
                            text "LOVE METER ALYA":
                                size 16
                                bold True
                                color "#94a3b8"
                            text "[love]%":
                                size 20
                                bold True
                                color ("#fb7185" if love >= 50 else "#f87171")
                                xalign 1.0
                        bar:
                            value love
                            range 100
                            xsize 310
                            ysize 16
                            left_bar Solid("#f43f5e" if love >= 100 else "#fb7185")
                            right_bar Solid("#334155")

                # Target Guide Button
                textbutton "Target & Info":
                    action [ Play("sound", "audio/sfx/ui_click.wav"), Show("target_guide_modal") ]
                    yalign 0.5
                    xalign 1.0
                    background Solid("#1e293b")
                    hover_background Solid("#334155")
                    padding (20, 12)
                    text_size 20
                    text_color "#f8fafc"
                    text_hover_color "#fcd34d"

define config.overlay_screens += [ "status_hud" ]


## =============================================================================
## STATUS CHANGE TOAST NOTIFICATION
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
        ypos 128
        padding (32, 14, 32, 14)
        background Solid("#0f172af0")

        hbox:
            spacing 14
            yalign 0.5
            add Solid(toast_accent, xsize=10, ysize=32) yalign 0.5
            text "[toast_message]":
                size 26
                bold True
                color "#ffffff"
                yalign 0.5


## =============================================================================
## ACTIVITY SELECTION SCREEN (CARD-BASED MENU)
## =============================================================================

screen activity_selector(current_day, slot_num):
    modal True
    zorder 70

    # Soft dim backdrop so current location stays visible behind cards
    add Solid("#020617a8")

    frame:
        xalign 0.5
        yalign 0.53
        xsize 1440
        ysize 820
        padding (44, 36, 44, 36)
        background Solid("#0f172af2")

        vbox:
            xfill True
            spacing 20

            # Header
            hbox:
                xfill True
                vbox:
                    spacing 4
                    text "PILIH AKTIVITAS — HARI [current_day] ([get_slot_name(slot_num)])":
                        size 36
                        bold True
                        color "#fbbf24"
                    text "Atur waktumu dengan bijak. Kamu boleh memilih aktivitas yang sama di kedua slot.":
                        size 22
                        color "#cbd5e1"

            add Solid("#334155", xsize=1352, ysize=2)

            # Activity Grid (2 columns x 3 rows / clean layout)
            grid 2 3:
                xfill True
                spacing 20

                # 1. Progress Skripsi
                button:
                    style "activity_card"
                    action [ Play("sound", "audio/sfx/ui_click.wav"), Return("skripsi") ]
                    vbox:
                        spacing 8
                        hbox:
                            xfill True
                            text "Progres Skripsi":
                                size 28
                                bold True
                                color "#38bdf8"
                            if thesis >= 100:
                                text "SUDAH 100%":
                                    size 19
                                    bold True
                                    color "#4ade80"
                                    xalign 1.0
                            else:
                                text "+18% Skripsi":
                                    size 21
                                    bold True
                                    color "#4ade80"
                                    xalign 1.0
                        text "Bimbingan dosen atau mengerjakan revisi skripsi agar cepat lulus di semester 14.":
                            size 20
                            color "#cbd5e1"
                        text "Biaya: Rp0":
                            size 18
                            color "#94a3b8"

                # 2. Kerja Barista
                button:
                    style "activity_card"
                    action [ Play("sound", "audio/sfx/ui_click.wav"), Return("barista") ]
                    vbox:
                        spacing 8
                        hbox:
                            xfill True
                            text "Kerja – Barista":
                                size 28
                                bold True
                                color "#fbbf24"
                            text "+Rp75.000":
                                size 22
                                bold True
                                color "#4ade80"
                                xalign 1.0
                        text "Ambil shift paruh waktu meracik kopi di kafe dekat kawasan kampus Bojongsoang.":
                            size 20
                            color "#cbd5e1"
                        text "Lokasi: Kafe Bojongsoang":
                            size 18
                            color "#94a3b8"

                # 3. Kerja Kurir
                button:
                    style "activity_card"
                    action [ Play("sound", "audio/sfx/ui_click.wav"), Return("kurir") ]
                    vbox:
                        spacing 8
                        hbox:
                            xfill True
                            text "Kerja – Kurir":
                                size 28
                                bold True
                                color "#fb923c"
                            text "+Rp75.000":
                                size 22
                                bold True
                                color "#4ade80"
                                xalign 1.0
                        text "Keliling Bojongsoang mengantar pesanan makanan dan paket untuk tambahan tabungan.":
                            size 20
                            color "#cbd5e1"
                        text "Lokasi: Jalanan Bojongsoang":
                            size 18
                            color "#94a3b8"

                # 4. Hangout Warnet (Khusus Slot 1 sesuai GDD v1.1 & Master Notes)
                button:
                    style "activity_card"
                    sensitive (slot_num == 1 and can_afford_warnet())
                    action [ Play("sound", "audio/sfx/ui_click.wav"), Return("warnet") ]
                    vbox:
                        spacing 8
                        hbox:
                            xfill True
                            text "Hangout – Warnet":
                                size 28
                                bold True
                                color ("#a78bfa" if (slot_num == 1 and can_afford_warnet()) else "#64748b")
                            text "-Rp30.000 • Slot 1":
                                size 20
                                bold True
                                color ("#f87171" if (slot_num == 1 and can_afford_warnet()) else "#64748b")
                                xalign 1.0
                        if slot_num != 1:
                            text "Hanya tersedia pada Slot 1 (Pagi–Siang) bersama Jonathan.":
                                size 20
                                color "#94a3b8"
                        elif can_afford_warnet():
                            text "Mabar game bareng Jonathan di warnet langganan untuk melepas penat kuliah.":
                                size 20
                                color "#cbd5e1"
                        elif date_scheduled_today and can_afford(COST_WARNET):
                            text "Sisakan minimal Rp30.000 untuk Date bersama Alya di Slot 2 hari ini.":
                                size 20
                                color "#fbbf24"
                        else:
                            text "Uang tidak mencukupi (butuh minimal Rp30.000).":
                                size 20
                                color "#ef4444"
                        text "Lokasi: Warnet Bareng Jonathan":
                            size 18
                            color "#94a3b8"

                # 5. Hangout Karaoke (Hanya Slot 2 sesuai Note Mekanisme Status)
                button:
                    style "activity_card"
                    sensitive (slot_num == 2)
                    action [ Play("sound", "audio/sfx/ui_click.wav"), Return("karaoke") ]
                    vbox:
                        spacing 8
                        hbox:
                            xfill True
                            text "Hangout – Karaoke":
                                size 28
                                bold True
                                color ("#34d399" if slot_num == 2 else "#64748b")
                            text "Rp0 • Tidur Larut":
                                size 20
                                bold True
                                color ("#fbbf24" if slot_num == 2 else "#64748b")
                                xalign 1.0
                        if slot_num == 2:
                            text "Karaoke santai di kamar kos Radit. Peringatan: Slot 1 besok otomatis terlewat!":
                                size 20
                                color "#fde68a"
                        else:
                            text "Hanya tersedia pada Slot 2 (Sore–Malam) saat Radit sudah pulang ke kos.":
                                size 20
                                color "#94a3b8"
                        text "Tidak mengubah Uang, Skripsi, atau Love Meter":
                            size 18
                            color "#94a3b8"

                # 6. Info Panel Card (Target Reminder)
                frame:
                    background Solid("#1e293bb0")
                    padding (24, 18)
                    xsize 664
                    ysize 176
                    vbox:
                        spacing 6
                        text "CATATAN TARGET DAY 7 (6 ENDING FINAL)":
                            size 22
                            bold True
                            color "#fbbf24"
                        text "• Good Ending: Uang >= Rp400.000, Skripsi 100%, Love >= 50%":
                            size 19
                            color "#e2e8f0"
                        text "• Bonus Melamar Alya: Capai Good Ending dengan Love 100%!":
                            size 19
                            color "#fda4af"
                        text "• Tips: Sisakan minimal Rp30.000 untuk Date Day 2 & Day 5!":
                            size 18
                            color "#94a3b8"

style activity_card:
    xsize 664
    ysize 176
    padding (24, 18)
    background Solid("#1e293be6")
    hover_background Solid("#334155f5")
    insensitive_background Solid("#0f172a99")


## =============================================================================
## DAY TRANSITION BANNER SCREEN
## =============================================================================

transform banner_fade:
    on show:
        alpha 0.0
        easein 0.45 alpha 1.0
    on hide:
        easeout 0.45 alpha 0.0

screen day_banner(day_title, day_sub):
    zorder 80
    add Solid("#020617e6") at banner_fade

    vbox at banner_fade:
        xalign 0.5
        yalign 0.5
        spacing 16

        text "BOJONGSOANG STORY":
            size 22
            bold True
            color "#f59e0b"
            kerning 4
            xalign 0.5

        text "[day_title]":
            size 76
            bold True
            color "#ffffff"
            xalign 0.5

        add Solid("#f59e0b", xsize=240, ysize=4) xalign 0.5

        text "[day_sub]":
            size 32
            color "#cbd5e1"
            xalign 0.5


## =============================================================================
## TARGET & MECHANICS GUIDE MODAL
## =============================================================================

screen target_guide_modal():
    modal True
    zorder 120

    add Solid("#020617b8")

    frame:
        xalign 0.5
        yalign 0.5
        xsize 980
        padding (44, 36, 44, 36)
        background Solid("#0f172af7")

        vbox:
            spacing 16
            xfill True

            text "PANDUAN STATUS & TARGET ENDING":
                size 34
                bold True
                color "#fbbf24"

            add Solid("#334155", xsize=892, ysize=2)

            text "{b}Status Saat Ini (Hari [day]):{/b}":
                size 24
                color "#ffffff"

            text "• Uang: {b}[format_rupiah(money)]{/b}   (Target minimal Rp400.000)":
                size 22
                color ("#4ade80" if money >= TARGET_MONEY else "#e2e8f0")

            text "• Progres Skripsi: {b}[thesis]%{/b}   (Target 100% — +18% per sesi)":
                size 22
                color ("#4ade80" if thesis >= TARGET_THESIS else "#e2e8f0")

            text "• Love Meter Alya: {b}[love]%{/b}   (Cukup >= 50%, Bonus Melamar = 100%)":
                size 22
                color ("#fda4af" if love >= TARGET_LOVE_GOOD else "#e2e8f0")

            null height 8

            text "{b}Aturan Penting (Balancing Final v1.1):{/b}":
                size 24
                color "#ffffff"

            text "• Setiap hari (Day 1–6) memiliki 2 slot: Pagi–Siang dan Sore–Malam (aktivitas boleh diulang).\n• Kerja Kurir (+Rp75.000) & Barista (+Rp75.000); Skripsi (+18% per sesi, 5x = 100%).\n• Warnet khusus Slot 1 (-Rp30.000); Karaoke khusus Slot 2 (Rp0, tapi Slot 1 besok terlewat!).\n• Date bersama Alya hadir di Day 2 & Day 5 Slot 2 (-Rp30.000, +30% Love; menolak -20% Love).\n• Terdapat 6 Ending Final di Day 7 berdasarkan kombinasi Uang, Skripsi, dan Love Meter.":
                size 20
                color "#cbd5e1"
                line_spacing 6

            null height 14

            textbutton "Tutup":
                action [ Play("sound", "audio/sfx/ui_click.wav"), Hide("target_guide_modal") ]
                xalign 1.0
                background Solid("#d97706")
                hover_background Solid("#f59e0b")
                padding (36, 12)
                text_size 24
                text_bold True
                text_color "#ffffff"


## =============================================================================
## ENDING SUMMARY / RESULT SCREEN
## =============================================================================

screen ending_summary(ending_type, ending_title, ending_desc):
    modal True
    zorder 110

    add Solid("#020617cc")

    frame:
        xalign 0.5
        yalign 0.5
        xsize 1120
        padding (56, 46, 56, 46)
        background Solid("#0f172af5")

        vbox:
            xfill True
            spacing 18

            if ending_type == "good_proposal":
                text "★ GOOD ENDING (BONUS MELAMAR ALYA) ★":
                    size 26
                    bold True
                    color "#fb7185"
                    xalign 0.5
            elif ending_type == "good":
                text "✓ GOOD ENDING TERCAPAI":
                    size 26
                    bold True
                    color "#4ade80"
                    xalign 0.5
            elif ending_type in ("success_cost", "humble", "graduated_loss"):
                text "◆ ENDING TERCAPAI (LULUS DENGAN KONSEKUENSI)":
                    size 26
                    bold True
                    color "#fbbf24"
                    xalign 0.5
            elif ending_type == "dropout":
                text "✕ ENDING: DROP OUT":
                    size 26
                    bold True
                    color "#fb923c"
                    xalign 0.5
            else:
                text "✕ ENDING: THE WORST OUTCOME":
                    size 26
                    bold True
                    color "#f87171"
                    xalign 0.5

            text "[ending_title]":
                size 52
                bold True
                color "#ffffff"
                xalign 0.5

            add Solid("#f59e0b", xsize=320, ysize=4) xalign 0.5

            text "[ending_desc]":
                size 25
                color "#cbd5e1"
                xalign 0.5
                text_align 0.5

            null height 8

            # Final Stats Summary Box
            frame:
                background Solid("#1e293bcc")
                padding (32, 24)
                xfill True

                hbox:
                    xfill True
                    spacing 24

                    vbox:
                        xsize 310
                        spacing 6
                        text "UANG AKHIR":
                            size 18
                            color "#94a3b8"
                            bold True
                        text "[format_rupiah(money)]":
                            size 34
                            bold True
                            color ("#4ade80" if money >= TARGET_MONEY else "#f87171")
                        text ("Target Rp400.000: Tercapai" if money >= TARGET_MONEY else "Target Rp400.000: Belum"):
                            size 18
                            color ("#86efac" if money >= TARGET_MONEY else "#fca5a5")

                    vbox:
                        xsize 310
                        spacing 6
                        text "PROGRES SKRIPSI":
                            size 18
                            color "#94a3b8"
                            bold True
                        text "[thesis]%":
                            size 34
                            bold True
                            color ("#4ade80" if thesis >= TARGET_THESIS else "#f87171")
                        text ("Target 100%: Tercapai" if thesis >= TARGET_THESIS else "Target 100%: Belum"):
                            size 18
                            color ("#86efac" if thesis >= TARGET_THESIS else "#fca5a5")

                    vbox:
                        xsize 310
                        spacing 6
                        text "LOVE METER ALYA":
                            size 18
                            color "#94a3b8"
                            bold True
                        text "[love]%":
                            size 34
                            bold True
                            color ("#fb7185" if love >= TARGET_LOVE_GOOD else "#f87171")
                        if love >= TARGET_LOVE_PROPOSAL:
                            text "100% — Bonus Melamar Terbuka!":
                                size 18
                                color "#fda4af"
                        elif love >= TARGET_LOVE_GOOD:
                            text "Target >= 50%: Tercapai":
                                size 18
                                color "#86efac"
                        else:
                            text "Target >= 50%: Belum":
                                size 18
                                color "#fca5a5"

            null height 14

            hbox:
                xalign 0.5
                spacing 28

                textbutton "Main Lagi":
                    action [ Play("sound", "audio/sfx/ui_click.wav"), Start() ]
                    background Solid("#d97706")
                    hover_background Solid("#f59e0b")
                    padding (44, 16)
                    text_size 26
                    text_bold True
                    text_color "#ffffff"

                textbutton "Kembali ke Main Menu":
                    action [ Play("sound", "audio/sfx/ui_click.wav"), MainMenu(confirm=False) ]
                    background Solid("#334155")
                    hover_background Solid("#475569")
                    padding (44, 16)
                    text_size 26
                    text_color "#f8fafc"
