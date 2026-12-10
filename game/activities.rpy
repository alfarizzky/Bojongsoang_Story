## Bojongsoang Story — Regular Activity Scenes
## Handles: Progres Skripsi (+18%), Kerja Kurir (+Rp65k), Kerja Barista (+Rp75k),
##          Hangout Warnet (-Rp10k), Hangout Karaoke (Rp0, skips next morning Slot 1)

label run_activity(choice):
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

    if thesis >= 100:
        if current_slot == 1:
            scene bg belajar_siang with dissolve
        else:
            scene bg belajar_malam with dissolve
        show kevin at pos_center with dissolve
        play sound sfx_typing
        k "Sebenarnya draf skripsiku sudah 100 persen rapi, tinggal cek typo dan format daftar pustaka lagi biar tenang pas sidang."
        k "Oke, margin aman, sitasi rapi, slide presentasi juga sudah siap. Aku tidak boleh lengah soal hal lain juga."
        $ show_toast("Skripsi sudah 100% — Siap Sidang!", "#4ade80")
        pause 0.6
        return

    if thesis_count == 1:
        scene bg kampus with dissolve
        play sound sfx_door
        show dosen at pos_right with dissolve
        show kevin at pos_left with dissolve
        d "Kevin, akhirnya kamu muncul juga. Semester 14 bukan waktu untuk menunda-nunda lagi."
        k "Maaf, Pak. Saya sudah merapikan Bab 1 sampai Bab 3 sesuai catatan minggu lalu."
        d "Mari saya lihat... Hmm, rumusan masalahmu sudah jauh lebih tajam. Tapi metodologi pengujiannya masih kurang rinci."
        k "Baik, Pak. Saya catat poin-poin revisinya dan langsung saya kerjakan hari ini juga."
        d "Bagus. Pertahankan ritme seperti ini kalau kamu mau wisuda tahun ini."

    elif thesis_count == 2:
        if current_slot == 1:
            scene bg belajar_siang with dissolve
        else:
            scene bg belajar_malam with dissolve
        show kevin at pos_center with dissolve
        play sound sfx_typing
        "Suara ketikan keyboard memenuhi kamar kos yang sunyi. Kopi sachet dingin menemani Kevin merapikan kode program dan diagram alur."
        k "Akhirnya bug di modul utama beres juga... Rasanya beban di kepala berkurang sedikit."
        k "Lanjut rapikan tabel hasil pengujian di Bab 4. Pelan-pelan tapi pasti, semester 14 harus jadi yang terakhir!"

    elif thesis_count == 3:
        scene bg kampus with dissolve
        play sound sfx_footstep
        show dosen at pos_right with dissolve
        show kevin at pos_left with dissolve
        d "Wah, progres implementasi dan analisis Bab 4 kamu lumayan cepat juga, Kevin."
        k "Saya kebut tiap ada waktu luang, Pak. Hasil akurasi dan evaluasinya juga sudah saya bandingkan."
        d "Grafik perbandingannya bagus. Tinggal perkuat pembahasan di bagian kesimpulan dan cek lagi daftar pustaka IEEE-nya."
        k "Siap, Pak! Terima kasih banyak arahannya."

    elif thesis_count == 4:
        if current_slot == 1:
            scene bg belajar_siang with dissolve
        else:
            scene bg belajar_malam with dissolve
        show kevin at pos_center with dissolve
        play sound sfx_typing
        "Kevin duduk tegak di depan laptopnya, meninjau ulang Bab 5 serta menyiapkan jawaban untuk pertanyaan-pertanyaan maut dosen penguji."
        k "Tinggal sedikit lagi... Satu sesi revisi terakhir dan naskah ini benar-benar siap cetak!"
        k "Ayo, Vin. Jangan kendor di garis finis."

    else:
        scene bg kampus with dissolve
        play sound sfx_door
        show dosen at pos_right with dissolve
        show kevin at pos_left with dissolve
        d "Kevin... saya sudah baca seluruh naskah revisimu dari halaman pertama sampai lampiran."
        k "Bagaimana, Pak? Masih ada yang perlu saya perbaiki?"
        d "Semua catatan revisi sudah terpenuhi dengan baik. Saya ACC naskahmu untuk maju sidang!"
        k "Beneran, Pak?! Alhamdulillah... Terima kasih banyak, Pak!"
        "Untuk pertama kalinya dalam berbulan-bulan, dada Kevin terasa lega luar biasa."

    $ prev_t = thesis
    $ add_thesis(REWARD_THESIS)
    $ gained = thesis - prev_t
    play sound sfx_cash
    $ show_toast("Progres Skripsi +[gained]%  (Sekarang: [thesis]%)", "#38bdf8")
    pause 0.7
    return


## =============================================================================
## 2. KERJA – KURIR (+Rp65.000)
## =============================================================================

label activity_kurir:
    $ kurir_count += 1
    play music bgm_campus fadein 1.0
    scene bg jalan_kurir with dissolve
    show kevin at pos_center with dissolve

    if kurir_count % 3 == 1:
        "Kevin menyalakan aplikasi kurir dan mulai menyusuri jalanan sekitar Bojongsoang, Sukapura, hingga gerbang kampus."
        k "Orderan pertama: antar paket makanan ke gang belakang Sukabirus. Untung jalanan siang ini belum terlalu macet."
        "Meski terik matahari Bandung selatan cukup menyengat, setiap pesanan yang tuntas menambah saldo dompetnya."
        k "Lumayan, dapat beberapa trip beruntun plus tip kecil dari pelanggan."

    elif kurir_count % 3 == 2:
        "Antrean perlintasan dan lampu merah Bojongsoang sempat menguji kesabaran, tapi Kevin sudah hafal setiap jalan tikus di kawasan ini."
        k "Lewat gang sebelah aja biar lebih cepat sampai ke kosan pelanggan."
        cust "Makasih ya Mas, cepat banget sampainya!"
        k "Sama-sama, Kak! Hati-hati makanannya masih panas."

    else:
        "Hampir empat jam Kevin bolak-balik mengantar pesanan minuman, makanan berat, dan paket kecil milik anak kos."
        k "Punggung agak pegal, tapi lihat saldo masuk rasanya langsung seger lagi. Lumayan banget buat tambah tabungan!"

    $ add_money(REWARD_KURIR)
    play sound sfx_cash
    $ show_toast("Kerja Kurir Selesai • +Rp65.000  (Saldo: [format_rupiah(money)])", "#4ade80")
    pause 0.7
    return


## =============================================================================
## 3. KERJA – BARISTA (+Rp75.000)
## =============================================================================

label activity_barista:
    $ barista_count += 1
    play music bgm_campus fadein 1.0
    scene bg kafe_barista with dissolve
    show kevin at pos_center with dissolve

    if barista_count % 3 == 1:
        "Aroma biji kopi yang baru digiling menyambut Kevin di balik meja bar kafe."
        k "Oke, pasang apron, cek mesin espresso, dan bersiap menghadapi gelombang mahasiswa yang lagi nugas."
        cust "Mas, pesan es kopi susu gula aren satu sama matcha latte less sugar ya!"
        k "Siap, ditunggu sebentar ya Kak!"
        "Tangan Kevin bergerak cekatan menuang espresso dan steamed milk hingga shift berakhir dengan mulus."

    elif barista_count % 3 == 2:
        scene bg kafe_ruang with dissolve
        "Ruang kafe siang sampai sore ini penuh oleh mahasiswa yang sibuk dengan laptop masing-masing."
        scene bg kafe_barista with dissolve
        show kevin at pos_center with dissolve
        k "Kadang kalau lagi ramai begini, aku lupa kalau aku sendiri juga punya skripsi yang nungguin di kos."
        "Meski sibuk, ritme kerja di kafe membuat Kevin fokus dan bayaran shift-nya sangat membantu keuangan bulan ini."

    else:
        "Shift kali ini berjalan lancar. Bahkan kepala bar memuji hasil latte art Kevin yang mulai rapi."
        k "Heh, nggak nyangka anak Informatika bisa bikin latte art berbentuk daun juga."
        "Upah shift cair tepat waktu sebelum Kevin melepas apronnya."

    $ add_money(REWARD_BARISTA)
    play sound sfx_cash
    $ show_toast("Shift Barista Selesai • +Rp75.000  (Saldo: [format_rupiah(money)])", "#4ade80")
    pause 0.7
    return


## =============================================================================
## 4. HANGOUT – WARNET (-Rp10.000)
## =============================================================================

label activity_warnet:
    $ warnet_count += 1
    play music bgm_casual fadein 1.0
    scene bg warnet with dissolve
    show kevin at pos_left with dissolve
    show jonathan at pos_right with dissolve

    if warnet_count % 2 == 1:
        j "Woi Vin! Akhirnya lo nongol juga di warnet! Gue pikir lo udah jadi penghuni tetap perpustakaan."
        k "Sekali-sekali butuh istirahat juga lah, Jo. Otak gue udah ngebul mikirin revisi sama kerjaan."
        j "Nah gitu dong! Ayo login cepat, billing tiga jam cuma sepuluh ribu. Malam ini kita gas push rank sampai menang!"
        play sound sfx_typing
        "Suara klik mouse dan teriakan khas anak Bekasi dari Jonathan menggema di bilik warnet."
        j "NICE!! Clutch gila lo, Vin! Masih jago ternyata!"
        k "Haha, lumayan lah buat buang stres."
    else:
        j "Vin, duduk sebelah gue! Tadi ada tim musuh bacot banget, bantu gue ratain!"
        k "Santai, Jo. Biar gue ambil role support aja, lagi males mikir keras."
        play sound sfx_typing
        "Beberapa jam berlalu cepat dipenuhi tawa, kalah-menang, dan obrolan ngalor-ngidul tentang masa kuliah."
        j "Thanks ya Vin udah nemenin. Semangat juga skripsinya, jangan sampai kalah sama semester!"
        k "Iya, makasih Jo."

    $ add_money(-COST_WARNET)
    $ show_toast("Hangout Warnet • -Rp10.000  (Saldo: [format_rupiah(money)])", "#a78bfa")
    pause 0.7
    return


## =============================================================================
## 5. HANGOUT – KARAOKE (Rp0, SLOT 2 ONLY -> SKIP NEXT MORNING SLOT 1)
## =============================================================================

label activity_karaoke:
    $ karaoke_count += 1
    play music bgm_casual fadein 1.0
    scene bg kos_radit with dissolve
    show kevin at pos_left with dissolve
    show radit at pos_right with dissolve

    if karaoke_count % 2 == 1:
        r "Eh Mas Kevin! Pas banget mampir, mic bluetooth-ku baru penuh nih baterainya!"
        k "Santai aja, Dit. Lagian gratis kan karaoke di kamar kamu?"
        r "Hahaha gratis tis, Mas! Cukup modal suara sama perasaan aja. Mau lagu pop Indo lawas atau galau akustik nih?"
        play sound sfx_karaoke
        "Radit mulai memutar musik karaoke dari laptopnya. Dengan logat Solo yang santai, ia bernyanyi penuh penghayatan sebelum menyodorkan mic ke Kevin."
        k "Aduh suara aku fals, Dit..."
        r "Nggak apa-apa, Mas! Yang penting lepas semua beban pikiran!"
    else:
        r "Wah, ketagihan konser di kamar kosku ya, Mas Kevin?"
        k "Butuh pengalihan pikiran sebentar, Dit. Kepala penat banget hari ini."
        r "Siap! Malam ini temanya nostalgia lagu-lagu kampus. Gas terus sampai tetangga ikut tepuk tangan!"
        play sound sfx_karaoke
        "Satu lagu berlanjut ke lagu berikutnya, diselingi cerita-cerita konyol Radit tentang kehidupan anak rantau di Bojongsoang."

    "Tak terasa jam dinding kamar Radit sudah menunjukkan lewat tengah malam."
    k "Waduh, udah jam setengah dua pagi, Dit... Aku balik kamar dulu ya, mata udah berat banget."
    r "Oke Mas, ati-ati besok kesiangan lho!"

    $ skip_next_morning = True
    $ show_toast("Karaoke Seru (Rp0) • Kevin tidur larut — Slot 1 besok terlewat!", "#fbbf24")
    pause 0.9
    return
