## Bojongsoang Story — Main Story Flow (Prologue & Day 1–7 Loop)
## Synchronized with GDD v1.1, Master Notes, Script Day 1-3, and character outfits/expressions.

label start:
    # Reset seluruh state awal permainan sesuai GDD v1.1 & Note Mekanisme Status
    $ day = 1
    $ current_slot = 1
    $ money = START_MONEY
    $ thesis = START_THESIS
    $ love = START_LOVE
    $ skip_next_morning = False
    $ hud_visible = False
    $ last_slot2_activity = ""
    $ date1_accepted = False
    $ date2_accepted = False
    $ date_scheduled_today = False
    $ thesis_count = 0
    $ kurir_count = 0
    $ barista_count = 0
    $ warnet_count = 0
    $ karaoke_count = 0
    $ day4_horror_done = False

    jump prologue


## =============================================================================
## PROLOGUE
## =============================================================================

label prologue:
    stop music fadeout 0.8
    scene bg black with fade
    play music bgm_night fadein 1.5

    "Bojongsoang, Kabupaten Bandung."
    "Kawasan yang tak pernah tidur bagi ribuan mahasiswa perantau—penuh warung kopi, deretan kosan, suara motor yang bersahutan, dan tumpukan tugas akhir yang seolah tak ada habisnya."

    scene bg kamar_malam with dissolve
    show kevin kos at pos_center with dissolve

    k "Namaku Kevin Nugraha. Umur 24 tahun, asli Jakarta Timur, dan saat ini masih berjuang di semester 14 jurusan Informatika."
    k "Hidupku sehari-hari muter di antara kamar kos, kampus, dan kerja paruh waktu demi nutup kebutuhan kos dan biaya kuliah."

    scene bg belajar_malam with dissolve
    show kevin kos at pos_center with dissolve
    play sound sfx_typing

    "Di layar laptop yang redup, dokumen skripsinya baru menunjukkan progres 10 persen."
    show kevin kos kesel at pos_center with dissolve
    k "Minggu ini adalah kesempatan terakhirku sebelum batas akhir semester 14 ditutup. Kalau gagal lulus, artinya Drop Out sudah di depan mata."
    show kevin kos at pos_center with dissolve
    k "Di sisi lain, tabunganku sekarang cuma Rp200.000. Aku harus mengumpulkan minimal Rp400.000 di akhir Hari ke-6 untuk biaya kos dan administrasi sidang."

    play sound sfx_notif
    "Ponsel Kevin bergetar di atas meja. Pesan masuk dari Alya."
    a_chat "Bub, jangan begadang terus ya! Besok mulai minggu yang baru, semangat skripsinya! Aku selalu dukung kamu kok!"
    show kevin kos senyum at pos_center with dissolve
    k "Itu Alya Kinanti—pacarku, mahasiswi Antropologi asal Bandung yang selalu ramah, perhatian, dan sabar ngadepin sifat cuekku."
    show kevin kos at pos_center with dissolve
    k "Aku nggak boleh ngecewain dia, tapi aku juga nggak boleh gagal lulus. Tujuh hari ke depan... semuanya tergantung bagaimana aku membagi waktuku."

    scene bg black with fade
    jump day_loop


## =============================================================================
## MAIN LOOP: DAY 1 SAMPAI DAY 6 (2 SLOT PER HARI)
## =============================================================================

label day_loop:
    while day <= 6:
        $ hud_visible = False
        $ date_scheduled_today = False
        $ last_slot2_activity = ""
        stop music fadeout 0.8
        show screen day_banner("DAY [day]", get_day_subtitle(day))
        pause 2.0
        hide screen day_banner with dissolve

        # ---------------------------------------------------------------------
        # PEMBUKA PAGI & CEK EFEK KARAOKE MALAM SEBELUMNYA
        # ---------------------------------------------------------------------
        $ current_slot = 1
        $ hud_visible = True
        $ skipped_today = skip_next_morning
        $ skip_next_morning = False

        if day == 1:
            call event_day1_morning

        elif day == 2:
            play music bgm_daily fadein 1.0
            scene bg kamar_siang with dissolve
            show kevin kos at pos_center with dissolve
            "Cahaya matahari mulai masuk melalui jendela kamar kos. Kevin perlahan membuka matanya dan mencoba mengumpulkan kesadarannya."
            k "Ugh... pagi lagi."
            k "Masih banyak yang harus gue kerjain hari ini."

            if skipped_today:
                show kevin kos kaget at pos_center with dissolve
                "Kevin terlihat masih kelelahan setelah menghabiskan malam dengan karaoke bersama Radit. Ia baru terbangun ketika hari sudah semakin siang."
                k "HAH?! JAM BERAPA INI?!"
                k "Astaga, gue kesiangan!"
                "Karena bangun terlambat, Kevin kehilangan kesempatan untuk melakukan aktivitas pertamanya hari ini."
                $ show_toast("Bangun Kesiangan! • Slot 1 Day 2 Otomatis Dilewati", "#f87171")
                pause 0.8
            else:
                "Kevin bangun seperti biasanya dan bersiap menjalani aktivitas hari ini."
                k "Oke, hari ini harus lebih produktif."

            # Scene 2 Day 2: Chat Alya (Ajakan Date Pertama) tetap muncul di pagi/siang
            call event_day2_invite

        elif day == 3:
            play music bgm_daily fadein 1.0
            scene bg kamar_malam with dissolve
            show kevin kos at pos_center with dissolve
            "Kevin terbangun dari tidurnya di kamar kos yang lampunya belum menyala."
            scene bg kamar_siang with dissolve

            if skipped_today:
                show kevin kos kaget at pos_center with dissolve
                k "Anjir... jam berapa ini?"
                "Kevin terbangun lebih siang dari biasanya karena semalam terlalu larut bermain karaoke bersama Radit."
                show kevin kos kesel at pos_center with dissolve
                k "Harusnya gue tidur lebih awal..."
                "Karena bangun terlambat, Kevin kehilangan kesempatan untuk melakukan aktivitas pertama hari ini."
                $ show_toast("Bangun Kesiangan! • Slot 1 Day 3 Otomatis Dilewati", "#f87171")
                pause 0.8
            else:
                show kevin kos at pos_center with dissolve
                k "Hmm... udah pagi aja."
                "Kevin bangun seperti biasa dan menyalakan lampu kamar. Hari ini masih ada banyak hal yang harus dia selesaikan, terutama skripsinya."

            # Scene 2 & 3 Day 3: Pesan Dosen Pembimbing & Chat Alya
            call event_day3_morning

        elif day == 4:
            play music bgm_daily fadein 1.0
            scene bg kamar_siang with dissolve
            if skipped_today:
                show kevin kos kaget at pos_center with dissolve
                k "Waduh... kesiangan lagi gara-gara karaoke semalam!"
                "Karena bangun terlalu siang, Slot 1 Hari ke-4 otomatis terlewat."
                $ show_toast("Bangun Kesiangan! • Slot 1 Day 4 Otomatis Dilewati", "#f87171")
                pause 0.8
            call event_day4_morning

        elif day == 5:
            play music bgm_daily fadein 1.0
            scene bg kamar_siang with dissolve
            if skipped_today:
                show kevin kos kaget at pos_center with dissolve
                k "Aduh... jam berapa ini?! Kesiangan gara-gara karaoke semalam..."
                "Karena bangun terlalu siang, Slot 1 Hari ke-5 otomatis terlewat."
                $ show_toast("Bangun Kesiangan! • Slot 1 Day 5 Otomatis Dilewati", "#f87171")
                pause 0.8
            call event_day5_invite

        elif day == 6:
            play music bgm_daily fadein 1.0
            scene bg kamar_siang with dissolve
            if skipped_today:
                show kevin kos kaget at pos_center with dissolve
                k "Gawat... hari terakhir malah kesiangan gara-gara karaoke semalam!"
                "Karena bangun terlambat, Slot 1 Hari ke-6 terpaksa terlewat."
                $ show_toast("Bangun Kesiangan! • Slot 1 Day 6 Otomatis Dilewati", "#f87171")
                pause 0.8
            call event_day6_morning

        # ---------------------------------------------------------------------
        # SLOT 1: PAGI - SIANG (JIKA TIDAK HANGUS)
        # ---------------------------------------------------------------------
        if not skipped_today:
            $ current_slot = 1
            scene bg kamar_siang with dissolve
            show kevin kos at pos_center with dissolve
            "Kevin memutuskan aktivitas pertamanya hari ini."
            call screen activity_selector(day, 1)
            $ chosen_slot1 = _return
            call run_activity(chosen_slot1)

        # ---------------------------------------------------------------------
        # SLOT 2: SORE - MALAM
        # ---------------------------------------------------------------------
        $ current_slot = 2

        if day == 2 and date1_accepted:
            $ last_slot2_activity = "date"
            call event_day2_date1

        elif day == 5 and date2_accepted:
            $ last_slot2_activity = "date"
            call event_day5_date2

        else:
            scene bg kamar_siang with dissolve
            show kevin kos at pos_center with dissolve
            "Hari mulai beranjak sore. Setelah menyelesaikan aktivitas sebelumnya, Kevin harus menentukan kegiatan berikutnya."
            call screen activity_selector(day, 2)
            $ chosen_slot2 = _return
            call run_activity(chosen_slot2)

        # ---------------------------------------------------------------------
        # SPECIAL EVENT MALAM DAY 4: HORROR KUNTILANAK (SELALU MUNCUL SETELAH SLOT 2)
        # ---------------------------------------------------------------------
        if day == 4:
            call event_day4_horror

        # ---------------------------------------------------------------------
        # PENUTUP HARI
        # ---------------------------------------------------------------------
        if day == 1:
            call event_day1_night
        elif day == 2:
            call event_day2_night
        elif day == 3:
            call event_day3_night
        elif day == 5:
            call event_day5_night
        elif day == 6:
            call event_day6_night

        scene bg black with fade
        $ day += 1

    # Setelah Day 6 selesai -> Menuju Hari ke-7 (Evaluasi & 6 Ending Final)
    jump day_7_climax
