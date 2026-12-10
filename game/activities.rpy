## Bojongsoang Story — Regular Activity Scenes
## Synchronized with GDD v1.1, Master Notes, Script Day 1-3, and sprite outfits/expressions:
##   - Progres Skripsi (+18%, max 100%)
##   - Kerja Kurir (+Rp75.000) — Outfit: kevin kurir
##   - Kerja Barista (+Rp75.000) — Outfit: kevin barista
##   - Hangout Warnet (-Rp30.000, Slot 1 only) — Outfit: kevin (hoodie) + jonathan
##   - Hangout Karaoke (Rp0, Slot 2 only, skips next morning Slot 1) — Outfit: kevin kos + radit

label run_activity(choice):
    if current_slot == 2:
        $ last_slot2_activity = choice

    if choice == "skripsi":
        call activity_skripsi
    elif choice == "kurir":
        call activity_kurir
    elif choice == "barista":
        call activity_barista
    elif choice == "warnet":
        call activity_warnet
    elif choice == "karaoke":
        call activity_karaoke
    return


## =============================================================================
## 1. PROGRES SKRIPSI (+18%, MAX 100%)
## =============================================================================

label activity_skripsi:
    $ thesis_count += 1
    play music bgm_campus fadein 1.0

    # Jika progres sudah 100%
    if thesis >= 100:
        if current_slot == 1:
            scene bg belajar_siang with dissolve
        else:
            scene bg belajar_malam with dissolve
        show kevin kos at pos_center with dissolve
        play sound sfx_typing
        "Kevin memeriksa kembali seluruh halaman draf skripsinya yang sudah selesai seratus persen."
        show kevin kos senyum at pos_center with dissolve
        k "Margin aman, sitasi rapi, slide presentasi juga sudah siap. Tinggal fokus jaga hal lain sebelum Hari ke-7."
        $ show_toast("Skripsi sudah 100% — Siap Sidang!", "#4ade80")
        pause 0.6
        return

    # DAY 3 SLOT 1 — Bimbingan Skripsi khusus sesuai Script Day 3
    if day == 3 and current_slot == 1:
        scene bg kampus with dissolve
        play sound sfx_door
        show dosen at pos_right with dissolve
        show kevin skripsi fokus at pos_left with dissolve

        "Kevin tiba di kampus dan menuju ruangan dosen pembimbingnya."
        k "Permisi, Pak. Saya Kevin."
        d "Oh, Kevin. Silakan masuk."
        "Kevin duduk dan membuka laptopnya untuk menunjukkan perkembangan skripsi."
        show dosen kesel at pos_right with dissolve
        d "Saya sudah melihat perkembangan skripsi kamu sebelumnya. Tapi masih ada beberapa bagian yang perlu diperbaiki."
        k "Bagian mana saja, Pak?"
        d "Terutama bagian metodologi penelitian. Kamu harus bisa menjelaskan alasan memilih metode tersebut. Jangan hanya menuliskan langkah-langkahnya."
        k "Baik, Pak. Nanti saya perbaiki."
        show dosen at pos_right with dissolve
        d "Perhatikan juga bagian analisisnya. Pastikan semuanya sesuai dengan tujuan penelitian kamu."
        show kevin skripsi at pos_left with dissolve
        k "Baik, Pak. Terima kasih atas masukannya."
        "Setelah bimbingan selesai, Kevin mencatat semua masukan dari dosen pembimbingnya. Setidaknya, sekarang dia tahu bagian mana yang harus diperbaiki."

    # DAY 3 SLOT 2 — Mengerjakan Revisi Skripsi khusus sesuai Script Day 3
    elif day == 3 and current_slot == 2:
        scene bg belajar_malam with dissolve
        show kevin kos at pos_center with dissolve
        "Di kamar kos, Kevin membuka laptopnya dan mulai mengerjakan revisi berdasarkan catatan dari dosen pembimbingnya."
        k "Metodologi... bagian ini memang harus gue perjelas lagi."
        play sound sfx_typing
        "Kevin mulai mengetik dan memperbaiki beberapa bagian skripsinya."
        k "Alasan pemilihan metode penelitian... harus dijelasin lebih detail."
        "Waktu berlalu tanpa terasa. Kevin terus memperbaiki skripsinya hingga beberapa bagian berhasil diselesaikan."
        show kevin kos senyum at pos_center with dissolve
        k "Setidaknya ada yang selesai hari ini."

    # DAY 1 — Skripsi mandiri di ruang belajar sesuai Script Day 1
    elif day == 1:
        if current_slot == 1:
            scene bg belajar_siang with dissolve
            show kevin kos at pos_center with dissolve
            play sound sfx_typing
            "Kevin membuka laptop dan mulai mengerjakan revisi skripsinya."
            k "Oke, fokus dulu. Setidaknya hari ini harus ada yang selesai."
            "Kevin menghabiskan waktunya membaca referensi dan memperbaiki beberapa bagian skripsinya."
            show kevin kos senyum at pos_center with dissolve
        else:
            scene bg belajar_malam with dissolve
            show kevin kos at pos_center with dissolve
            play sound sfx_typing
            "Kevin kembali membuka laptopnya. Ia mencoba melanjutkan pekerjaan yang belum selesai."
            "Kevin melanjutkan revisi skripsinya hingga aktivitas tersebut selesai."
            show kevin kos senyum at pos_center with dissolve

    # DAY 2 — Skripsi mandiri sesuai Script Day 2
    elif day == 2:
        if current_slot == 1:
            scene bg belajar_siang with dissolve
            show kevin kos at pos_center with dissolve
            play sound sfx_typing
            "Kevin membuka laptop dan kembali mengerjakan revisi skripsinya."
            show kevin kos kesel at pos_center with dissolve
            k "Bab tiga ini masih banyak yang harus dibenerin."
            show kevin kos at pos_center with dissolve
            "Kevin mulai membaca referensi dan memperbaiki beberapa bagian skripsinya."
        else:
            scene bg belajar_malam with dissolve
            show kevin kos at pos_center with dissolve
            play sound sfx_typing
            "Kevin kembali duduk di depan laptopnya dan mencoba menyelesaikan revisi skripsi."
            k "Daripada waktunya kebuang, mending gue lanjutin aja."
            "Kevin menghabiskan waktunya untuk membaca dan memperbaiki skripsinya."
            show kevin kos senyum at pos_center with dissolve

    # Sesi Final (mencapai 100% ACC di Kampus!)
    elif thesis + REWARD_THESIS >= 100:
        scene bg kampus with dissolve
        play sound sfx_door
        show dosen at pos_right with dissolve
        show kevin skripsi fokus at pos_left with dissolve
        d "Kevin... saya sudah baca seluruh naskah revisimu dari halaman pertama sampai lampiran."
        k "Bagaimana, Pak? Masih ada yang perlu saya perbaiki?"
        d "Semua catatan revisi sudah terpenuhi dengan baik. Saya ACC naskahmu untuk maju sidang!"
        show kevin skripsi at pos_left with dissolve
        k "Beneran, Pak?! Alhamdulillah... Terima kasih banyak, Pak!"
        "Untuk pertama kalinya dalam berbulan-bulan, dada Kevin terasa lega luar biasa."

    # Variasi Day 4-6: Bimbingan Kampus (Slot 1) vs Revisi Mandiri di Kos (Slot 2)
    elif current_slot == 1:
        scene bg kampus with dissolve
        play sound sfx_footstep
        show dosen at pos_right with dissolve
        show kevin skripsi fokus at pos_left with dissolve
        if thesis < 50:
            show dosen kesel at pos_right with dissolve
            d "Progres kamu masih [thesis] persen, Kevin. Waktu menuju batas sidang semakin sempit."
            k "Maaf, Pak. Hari ini saya sudah selesaikan perbaikan struktur Bab dan pengujian utamanya."
            show dosen at pos_right with dissolve
            d "Baik, saya lihat ada peningkatan. Segera lanjutkan revisi bagian analisisnya tanpa menunda lagi."
            show kevin skripsi at pos_left with dissolve
            k "Siap, Pak. Terima kasih banyak arahannya."
        else:
            d "Progres implementasi dan analisis kamu sudah jauh lebih rapi, Kevin."
            show kevin skripsi at pos_left with dissolve
            k "Saya kebut tiap ada waktu luang, Pak. Hasil evaluasi dan daftar pustakanya juga sudah saya cek ulang."
            d "Bagus. Pertahankan ritme ini, tinggal sedikit lagi sampai naskahmu siap disidangkan."
            k "Baik, Pak! Akan saya tuntaskan secepatnya."

    else:
        scene bg belajar_malam with dissolve
        show kevin kos at pos_center with dissolve
        play sound sfx_typing
        "Suara ketikan keyboard memenuhi kamar kos yang sunyi. Kevin meninjau ulang hasil pengujian dan merapikan catatan revisi dari dosen pembimbing."
        k "Oke, satu bagian lagi selesai... Jangan kendor, semester 14 harus jadi yang terakhir."
        show kevin kos senyum at pos_center with dissolve
        "Pelan tapi pasti, draf skripsinya semakin mendekati kata selesai."

    $ prev_t = thesis
    $ add_thesis(REWARD_THESIS)
    $ gained = thesis - prev_t
    play sound sfx_cash
    $ show_toast("Progres Skripsi +[gained]%  (Sekarang: [thesis]%)", "#38bdf8")
    pause 0.7
    return


## =============================================================================
## 2. KERJA – KURIR (+Rp75.000) — Outfit: kevin kurir
## =============================================================================

label activity_kurir:
    $ kurir_count += 1
    play music bgm_campus fadein 1.0
    scene bg jalan_kurir with dissolve
    show kevin kurir at pos_center with dissolve

    if day == 1 and current_slot == 1:
        "Kevin mengambil pesanan dan mulai mengantarkannya ke beberapa pelanggan."
        "Di bawah terik matahari Bojongsoang, Kevin menyelesaikan beberapa pengantaran."
    elif day == 1 and current_slot == 2:
        "Kevin kembali mengambil pesanan untuk diantarkan kepada pelanggan di jalanan Bojongsoang pada sore hari."
        "Kevin menyelesaikan pekerjaannya sebelum hari semakin malam."
    elif day == 2:
        if current_slot == 1:
            "Kevin mulai mengambil pesanan dan mengantarkannya kepada pelanggan."
            "Setelah menyelesaikan beberapa pengantaran, Kevin akhirnya menyelesaikan pekerjaannya."
        else:
            "Kevin kembali mengambil pesanan untuk diantarkan kepada pelanggan."
            "Ia menyelesaikan beberapa pengantaran sebelum hari semakin malam."
    elif day == 3:
        if current_slot == 1:
            "Kevin menghabiskan waktunya mengantarkan pesanan ke beberapa lokasi. Walaupun melelahkan, pekerjaan ini cukup membantu keuangannya."
            k "Akhirnya selesai juga. Lumayan buat nambah uang."
        else:
            "Kevin kembali mengambil pekerjaan sebagai kurir. Kali ini dia harus mengantarkan beberapa pesanan sebelum hari berakhir."
            k "Capek juga, tapi lumayan buat tabungan."
    elif kurir_count % 2 == 1:
        "Antrean jalanan Bojongsoang sempat menguji kesabaran, tapi Kevin sudah hafal setiap jalan tikus menuju kosan pelanggan."
        cust "Makasih ya Mas, cepat banget sampainya!"
        k "Sama-sama, Kak. Hati-hati makanannya masih panas."
    else:
        "Beberapa jam Kevin bolak-balik mengantar pesanan makanan dan paket kecil milik anak kos di sekitar kampus."
        k "Punggung agak pegal, tapi lumayan banget buat nambah tabungan kos dan sidang."

    $ add_money(REWARD_KURIR)
    play sound sfx_cash
    $ show_toast("Kerja Kurir Selesai • +Rp75.000  (Saldo: [format_rupiah(money)])", "#4ade80")
    pause 0.7
    return


## =============================================================================
## 3. KERJA – BARISTA (+Rp75.000) — Outfit: kevin barista
## =============================================================================

label activity_barista:
    $ barista_count += 1
    play music bgm_campus fadein 1.0
    scene bg kafe_barista with dissolve
    show kevin barista at pos_center with dissolve

    if day == 1 and current_slot == 1:
        "Kevin mulai bekerja di kafe tempat ia mengambil pekerjaan paruh waktu."
        "Kevin melayani pelanggan dan membuat beberapa minuman hingga waktu kerjanya selesai."
    elif day == 1 and current_slot == 2:
        scene bg kafe_ruang with dissolve
        show kevin barista at pos_center with dissolve
        "Kevin kembali membantu pekerjaan shift sore di kafe."
        scene bg kafe_barista with dissolve
        show kevin barista at pos_center with dissolve
        "Kevin menyelesaikan pesanan pelanggan hingga waktu kerjanya berakhir."
    elif day == 2:
        if current_slot == 1:
            "Kevin mulai bekerja di kafe tempat ia mengambil pekerjaan paruh waktu."
            "Kevin melayani pelanggan dan membuat beberapa minuman hingga waktu kerjanya selesai."
        else:
            "Kevin kembali membantu pekerjaan di kafe."
            "Kevin melayani pelanggan hingga waktu kerjanya selesai."
    elif day == 3:
        if current_slot == 1:
            "Kevin menjalani shift-nya di sebuah kafe. Dia sibuk melayani pelanggan dan menyiapkan pesanan."
            k "Pesanan terakhir akhirnya selesai juga."
            "Setelah menyelesaikan pekerjaannya, Kevin menerima upah dari shift hari ini."
        else:
            "Kevin menjalani shift sore di kafe. Beberapa pelanggan datang silih berganti hingga akhirnya waktu kerja selesai."
            k "Untungnya hari ini nggak terlalu ramai."
    elif barista_count % 2 == 1:
        "Aroma biji kopi yang baru digiling menyambut Kevin di balik meja bar kafe."
        cust "Mas, pesan es kopi susu gula aren satu sama matcha latte less sugar ya!"
        k "Siap, ditunggu sebentar ya Kak."
        "Tangan Kevin bergerak cekatan menyiapkan pesanan hingga shift berakhir dengan lancar."
    else:
        scene bg kafe_ruang with dissolve
        show kevin barista at pos_center with dissolve
        "Ruang kafe sore ini dipenuhi mahasiswa yang sibuk dengan laptop masing-masing."
        scene bg kafe_barista with dissolve
        show kevin barista at pos_center with dissolve
        k "Kadang kalau lagi ramai begini, gue hampir lupa kalau skripsi sendiri juga lagi nungguin di kos."
        "Shift selesai tepat waktu, dan upah kerja hari ini langsung cair."

    $ add_money(REWARD_BARISTA)
    play sound sfx_cash
    $ show_toast("Shift Barista Selesai • +Rp75.000  (Saldo: [format_rupiah(money)])", "#4ade80")
    pause 0.7
    return


## =============================================================================
## 4. HANGOUT – WARNET (-Rp30.000, SLOT 1 ONLY) — Outfit: kevin (hoodie) + jonathan
## =============================================================================

label activity_warnet:
    $ warnet_count += 1

    # Tahap 1: Chat ajakan Jonathan saat Kevin di kamar kos (Outfit: kevin kos)
    play music bgm_daily fadein 0.8
    scene bg kamar_siang with dissolve
    show kevin kos at pos_center with dissolve
    play sound sfx_notif

    if day == 1:
        "Kevin mendapat pesan dari Jonathan yang mengajaknya bermain game di warnet."
        j_chat "Vin, lu lagi ngapain?"
        k_chat "Di kos. Kenapa?"
        j_chat "Ke warnet yuk. Gue udah bosen di rumah."
        k_chat "Main apaan?"
        j_chat "Udah, ikut aja dulu. Sekalian refreshing."
        k_chat "Yaudah, tunggu."
    elif day == 2:
        "Saat sedang berada di kamar, Kevin menerima pesan dari Jonathan."
        j_chat "Vin, lu hari ini kosong nggak?"
        k_chat "Kenapa?"
        j_chat "Ke warnet lagi yuk."
        k_chat "Lu nggak bosen apa ke warnet terus?"
        j_chat "Daripada gabut di rumah."
        k_chat "Yaudah, tunggu."
    elif day == 3:
        "Kevin menerima pesan dari Jonathan."
        j_chat "Vin, lu lagi ngapain?"
        k_chat "Di kos. Kenapa?"
        j_chat "Ke warnet, yuk. Gue udah bosen di kos."
        k_chat "Yaudah, bentar."
    else:
        "Ponsel Kevin bergetar. Pesan masuk dari Jonathan."
        j_chat "Vin! Gas warnet yuk, gue butuh temen mabar nih."
        k_chat "Boleh lah, bentar gue ganti baju dulu."

    # Tahap 2: Berangkat ke Warnet (Outfit: kevin hoodie + jonathan)
    scene bg black with fade
    play music bgm_casual fadein 1.0
    scene bg warnet with dissolve
    show kevin at pos_left with dissolve
    show jonathan senyum at pos_right with dissolve

    if day == 1:
        j "Wih, akhirnya keluar juga lu dari kandang, Vin."
        show kevin kesel at pos_left with dissolve
        k "Berisik. Gue juga manusia, butuh hiburan."
        show jonathan ketawa at pos_right with dissolve
        j "Hahaha, tumben sadar."
        show kevin at pos_left with dissolve
        k "Udah, mau main apa?"
        show jonathan serius at pos_right with dissolve
        j "Gas palo, kita main beberapa match."
        play sound sfx_typing
        "Kevin dan Jonathan menghabiskan waktu bermain game bersama. Untuk sementara, Kevin bisa melupakan skripsinya."
    elif day == 2:
        show jonathan ketawa at pos_right with dissolve
        j "HAHAHA! Kalah lagi lu, Vin!"
        show kevin kesel at pos_left with dissolve
        k "Servernya yang nggak bener."
        show jonathan senyum at pos_right with dissolve
        j "Alasan mulu lu."
        show kevin at pos_left with dissolve
        k "Udah, rematch."
        show jonathan serius at pos_right with dissolve
        j "Gas!"
        play sound sfx_typing
        "Kevin dan Jonathan menghabiskan waktu bermain game bersama. Sesekali mereka bercanda dan membicarakan kehidupan kampus."
    elif day == 3:
        "Kevin akhirnya pergi ke warnet bersama Jonathan. Mereka menghabiskan waktu dengan bermain game."
        show jonathan serius at pos_right with dissolve
        j "WOI, VIN! Kiri, kiri! Ada musuh!"
        show kevin kesel at pos_left with dissolve
        k "Berisik banget lu. Gue juga lagi lihat."
        show jonathan at pos_right with dissolve
        j "Anjir, mati lagi gue."
        show kevin at pos_left with dissolve
        k "Makanya jangan maju sendirian."
        show jonathan senyum at pos_right with dissolve
        j "Udah, satu match lagi."
        show kevin kesel at pos_left with dissolve
        k "Katanya satu match, dari tadi juga begitu."
        play sound sfx_typing
        "Setelah beberapa pertandingan, Kevin memutuskan untuk pulang."
    else:
        j "Duduk sebelah gue, Vin! Tim musuh tadi sombong banget, bantu gue ratain!"
        show kevin senyum at pos_left with dissolve
        k "Santai, Jo. Gue ambil role support aja, lagi males mikir keras."
        show jonathan serius at pos_right with dissolve
        play sound sfx_typing
        "Beberapa jam berlalu cepat dipenuhi suara klik mouse, kalah-menang, dan obrolan santai tentang masa kuliah."
        show jonathan ketawa at pos_right with dissolve
        j "NICE!! Masih jago ternyata lu, Vin! Semangat terus skripsinya ya!"
        show kevin at pos_left with dissolve
        k "Iya, makasih Jo."

    $ add_money(-COST_WARNET)
    $ show_toast("Hangout Warnet • -Rp30.000  (Saldo: [format_rupiah(money)])", "#a78bfa")
    pause 0.7
    return


## =============================================================================
## 5. HANGOUT – KARAOKE (Rp0, SLOT 2 ONLY -> SKIP NEXT MORNING SLOT 1)
##    Outfit: kevin kos + radit
## =============================================================================

label activity_karaoke:
    $ karaoke_count += 1

    if day == 1:
        play music bgm_casual fadein 1.0
        scene bg kos_radit with dissolve
        show kevin kos at pos_left with dissolve
        show radit at pos_right with dissolve
        "Saat malam hari, Radit mengajak Kevin karaoke bersama di kos."
        r "Vin! Malam ini kosong nggak?"
        k "Kenapa lagi?"
        show radit nyengir at pos_right with dissolve
        r "Karaoke, bro! Gue udah siapin playlist."
        k "Yaudah, ayok."
        show radit ketawa at pos_right with dissolve
        r "HAHAHA! Okee."
        play sound sfx_karaoke
        "Radit menyalakan speaker dan mulai bernyanyi dengan penuh semangat."
        show radit nyengir at pos_right with dissolve
        r "OKE! Lagu pertama, kita mulai!"
        show kevin kos kesel at pos_left with dissolve
        k "Jangan teriak-teriak, Dit. Ini kos."
        show radit ketawa at pos_right with dissolve
        r "Namanya juga menghayati lagu!"
        k "Yang punya kos bisa ikut menghayati nanti."
        r "Hahaha! Udah, giliran lu sekarang, Vin."
        show kevin kos at pos_left with dissolve
        "Kevin mengambil mikrofon dan ikut menyanyi sebentar dengan nada datar."
        k "Yaudah, iya."
        show radit nyengir at pos_right with dissolve
        r "Let's go, lanjut lagi!"
        "Malam itu Kevin dan Radit menghabiskan waktu dengan bernyanyi bersama. Tanpa terasa, waktu sudah semakin larut."

    elif day == 2:
        play music bgm_daily fadein 0.8
        scene bg kamar_siang with dissolve
        show kevin kos at pos_center with dissolve
        play sound sfx_notif
        "Saat Kevin sedang berada di kamar, Radit mengirim pesan untuk mengajaknya karaoke bersama di kos."
        r_chat "Vin, malam ini karaoke lagi yuk!"
        k_chat "Lu nggak bosen nyanyi terus?"
        r_chat "Mana ada bosen kalau soal nyanyi!"
        k_chat "Yaudah, ayok."
        r_chat "NAH GITU DONG!"
        scene bg black with fade
        play music bgm_casual fadein 1.0
        scene bg kos_radit with dissolve
        show kevin kos at pos_left with dissolve
        show radit nyengir at pos_right with dissolve
        r "OKE! Malam ini kita gas sampai puas!"
        show kevin kos kesel at pos_left with dissolve
        k "Jangan terlalu berisik, Dit."
        show radit at pos_right with dissolve
        r "Tenang aja, gue udah siapin playlist terbaik."
        "Radit mulai memilih lagu dari playlist yang sudah disiapkannya."
        show radit nyengir at pos_right with dissolve
        r "Ini lagu favorit gue!"
        play sound sfx_karaoke
        "Radit mulai bernyanyi."
        show kevin kos at pos_left with dissolve
        k "Wah, pede banget lu."
        show radit ketawa at pos_right with dissolve
        r "Ya iyalah! Sekarang giliran lu, Vin!"
        k "Yaudah, satu lagu doang."
        "Kevin mengambil mikrofon dan mulai bernyanyi."
        r "HAHAHA! Ternyata suara lu lumayan juga!"
        show kevin kos senyum at pos_left with dissolve
        k "Udah, jangan banyak komentar."
        "Malam semakin larut. Kevin dan Radit masih asyik bernyanyi hingga akhirnya mereka memutuskan untuk berhenti."

    elif day == 3:
        play music bgm_casual fadein 1.0
        scene bg lorong_malam with dissolve
        show kevin kos at pos_left with dissolve
        show radit at pos_right with dissolve
        "Radit menghampiri Kevin di depan kamar."
        r "Vin, lu nggak ada kegiatan lagi?"
        k "Kenapa?"
        show radit nyengir at pos_right with dissolve
        r "Karaoke, yuk! Biar nggak stres mikirin skripsi terus."
        k "Di kos?"
        show radit ketawa at pos_right with dissolve
        r "Iya lah. Santai aja, nggak perlu keluar duit."
        show kevin kos senyum at pos_left with dissolve
        k "Yaudah, boleh."
        scene bg black with fade
        scene bg kos_radit with dissolve
        show kevin kos at pos_left with dissolve
        show radit nyengir at pos_right with dissolve
        play sound sfx_karaoke
        "Kevin dan Radit mulai karaoke di kos. Suasana yang tadinya sepi berubah menjadi ramai karena suara mereka."
        r "WOI, VIN! MASA LU CUMA DIEM?"
        show kevin kos kesel at pos_left with dissolve
        k "Iya, iyaa, ini nyanyi gue."
        show radit ketawa at pos_right with dissolve
        r "Nah gitu dong. Sekali-kali nikmatin hidup, Vin!"
        k "Berisik banget, anjir."
        r "Hahaha! Udah, lanjut lagu berikutnya!"
        "Tanpa terasa, waktu sudah semakin malam. Kevin akhirnya memutuskan untuk berhenti dan beristirahat."
        show kevin kos at pos_left with dissolve
        k "Udah, Dit. Gue tidur dulu. Besok masih ada kerjaan."
        show radit at pos_right with dissolve
        r "Yah, baru juga seru."
        k "Besok aja kalau mau lagi."

    else:
        play music bgm_casual fadein 1.0
        scene bg kos_radit with dissolve
        show kevin kos at pos_left with dissolve
        show radit nyengir at pos_right with dissolve
        r "Wah, ketagihan konser di kamar kos gue ya, Vin?"
        k "Butuh pengalihan pikiran sebentar, Dit. Kepala penat banget hari ini."
        show radit ketawa at pos_right with dissolve
        r "Siap! Gratis tis, cukup modal suara sama perasaan! Gas terus sampai puas!"
        play sound sfx_karaoke
        "Satu lagu berlanjut ke lagu berikutnya, diselingi cerita-cerita konyol Radit tentang kehidupan anak rantau di Bojongsoang."
        show kevin kos senyum at pos_left with dissolve
        "Tak terasa jam dinding kamar Radit sudah menunjukkan lewat tengah malam."
        show kevin kos at pos_left with dissolve
        k "Waduh, udah larut banget, Dit... Gue balik kamar dulu ya, mata udah berat."
        show radit nyengir at pos_right with dissolve
        r "Oke, Vin! Ati-ati besok kesiangan lho!"

    $ skip_next_morning = True
    $ show_toast("Karaoke Seru (Rp0) • Tidur larut — Slot 1 besok terlewat!", "#fbbf24")
    pause 0.9
    return
