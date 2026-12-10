## Bojongsoang Story — Main Story Flow (Prologue & Day 1–7 Loop)

label start:
    # Reset seluruh state awal permainan sesuai GDD & Note Mekanisme Status
    $ day = 1
    $ current_slot = 1
    $ money = START_MONEY
    $ thesis = START_THESIS
    $ love = START_LOVE
    $ skip_next_morning = False
    $ hud_visible = False
    $ date1_accepted = False
    $ date2_accepted = False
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
    show kevin at pos_center with dissolve

    k "Namaku Kevin Nugraha. Umur 24 tahun, asli Jakarta Timur, dan saat ini masih menyandang status 'mahasiswa abadi' Informatika semester 14."
    k "Jujur, aku bukan tipe orang yang gampang basa-basi. Hidupku sehari-hari cuma muter antara kamar kos, kampus, sama kerja paruh waktu demi bayar kos dan makan."

    scene bg belajar_malam with dissolve
    show kevin at pos_center with dissolve
    play sound sfx_typing

    "Di layar laptop yang redup, dokumen berjudul {i}SKRIPSI_FINAL_REVISI_BENERAN_V7.docx{/i} baru menampakkan progres sekitar 10 persen."
    k "Minggu ini adalah kesempatan terakhirku sebelum batas pendaftaran sidang ditutup. Kalau gagal lagi, artinya semester 15 sudah menunggu di depan mata."
    k "Di sisi lain, tabunganku sekarang cuma Rp200.000. Aku harus punya minimal Rp400.000 di Hari ke-7 biar biaya wisuda dan kebutuhan kos aman."

    play sound sfx_notif
    hp "Pesan masuk dari Alya:"
    show alya happy at pos_right with dissolve
    a "“Bub, jangan begadang terus ya! Besok mulai minggu yang baru, semangat skripsinya! Aku selalu dukung kamu kok!”"
    hide alya with dissolve

    k "Itu Alya Kinanti—pacarku, anak Antropologi Bandung yang selalu ceria dan sabar ngadepin sifat cuekku."
    k "Aku nggak boleh ngecewain dia, tapi aku juga nggak boleh gagal lulus. Tujuh hari ke depan... semuanya tergantung bagaimana aku membagi waktuku."

    scene bg black with fade
    jump day_loop


## =============================================================================
## MAIN LOOP: DAY 1 SAMPAI DAY 6 (2 SLOT PER HARI)
## =============================================================================

label day_loop:
    while day <= 6:
        $ hud_visible = False
        stop music fadeout 0.8
        show screen day_banner("HARI [day]", get_day_subtitle(day))
        pause 2.0
        hide screen day_banner with dissolve

        # ---------------------------------------------------------------------
        # PEMBUKA PAGI & CEK EFEK KARAOKE MALAM SEBELUMNYA
        # ---------------------------------------------------------------------
        $ current_slot = 1
        $ hud_visible = True
        play music bgm_daily fadein 1.0
        scene bg kamar_siang with dissolve
        show kevin at pos_center with dissolve

        if skip_next_morning:
            $ skip_next_morning = False
            "Sinar matahari siang sudah tinggi saat Kevin terbangun dengan kepala sedikit berat."
            k "Aduh... jam berapa ini?! Udah lewat jam dua siang?! Gara-gara begadang karaoke sama Radit semalam..."
            k "Slot pagi-siang hari ini terpaksa terlewat. Aku harus langsung bersiap untuk aktivitas sore-malam!"
            $ show_toast("Bangun Kesiangan! • Slot 1 Hari [day] Terlewat", "#f87171")
            pause 0.8
        else:
            # Narasi singkat pembuka tiap hari
            if day == 1:
                k "Hari pertama dimulai! Uang di dompet Rp200.000, progres skripsi 10 persen, dan hubungan dengan Alya di 40 persen."
                k "Setiap hari aku punya dua slot waktu: Pagi–Siang dan Sore–Malam. Ayo manfaatkan sebaik mungkin!"
            elif day == 2:
                k "Pagi di Hari ke-2. Udara Bojongsoang masih cukup sejuk. Kayaknya sore nanti Alya bakal ngabarin deh..."
            elif day == 3:
                call event_day3_morning
            elif day == 4:
                k "Sudah masuk pertengahan minggu—Hari ke-4. Aku harus cek lagi progres skripsi dan tabunganku supaya tidak keteteran."
            elif day == 5:
                k "Hari ke-5! Tinggal dua hari lagi sebelum Hari Penentuan. Semoga hari ini semuanya berjalan lancar."
            elif day == 6:
                k "Hari ke-6—hari terakhir untuk menyiapkan segalanya sebelum besok menghadapi Hari ke-7! Tidak boleh ada langkah yang sia-sia!"

            # SLOT 1: PAGI - SIANG
            $ current_slot = 1
            scene bg kamar_siang with dissolve
            call screen activity_selector(day, 1)
            $ chosen_slot1 = _return
            call run_activity(chosen_slot1)

        # ---------------------------------------------------------------------
        # SLOT 2: SORE - MALAM
        # ---------------------------------------------------------------------
        $ current_slot = 2

        # Cek Event Date Khusus di Day 2 dan Day 5
        if day == 2:
            call event_day2_date1
            $ used_slot_for_date = _return
            if not used_slot_for_date:
                # Jika menolak date, slot 2 tetap bisa digunakan untuk aktivitas reguler!
                scene bg kamar_siang with dissolve
                k "Karena aku menolak ajakan date, slot sore–malam ini masih bisa aku pakai untuk aktivitas lain."
                call screen activity_selector(day, 2)
                $ chosen_slot2 = _return
                call run_activity(chosen_slot2)

        elif day == 5:
            call event_day5_date2
            $ used_slot_for_date = _return
            if not used_slot_for_date:
                scene bg kamar_siang with dissolve
                k "Slot sore–malam masih kosong. Aku harus manfaatkan waktu yang tersisa ini."
                call screen activity_selector(day, 2)
                $ chosen_slot2 = _return
                call run_activity(chosen_slot2)

        else:
            scene bg lorong_siang with dissolve
            k "Matahari mulai condong ke barat. Saatnya menentukan aktivitas untuk Slot 2 (Sore–Malam)."
            call screen activity_selector(day, 2)
            $ chosen_slot2 = _return
            call run_activity(chosen_slot2)

        # ---------------------------------------------------------------------
        # SPECIAL EVENT MALAM DAY 4: HORROR KUNTILANAK
        # ---------------------------------------------------------------------
        if day == 4:
            call event_day4_horror

        # ---------------------------------------------------------------------
        # PENUTUP HARI
        # ---------------------------------------------------------------------
        if day != 4:
            play music bgm_night fadein 1.2
            scene bg kamar_malam with dissolve
            show kevin at pos_center with dissolve
            if skip_next_morning:
                k "Capek banget tapi seru juga karaoke tadi... Yah, semoga besok nggak terlalu kesiangan deh."
            else:
                k "Hari ke-[day] selesai. Uang sekarang [format_rupiah(money)], skripsi [thesis] persen, dan Love Meter Alya [love] persen. Waktunya tidur."

        scene bg black with fade
        $ day += 1

    # Setelah Day 6 selesai -> Menuju Hari ke-7 (Climax & Ending)
    jump day_7_climax
