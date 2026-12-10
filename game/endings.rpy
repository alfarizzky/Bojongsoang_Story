## Bojongsoang Story — Day 7 Climax & Ending Evaluation
## Endings:
##   1. Special Ending: Uang >= 400.000, Skripsi == 100%, Love == 100%
##   2. Good Ending:    Uang >= 400.000, Skripsi == 100%, Love >= 50%
##   3. Bad Ending:     Tidak memenuhi syarat Good Ending

label day_7_climax:
    $ day = 7
    $ current_slot = 1
    $ hud_visible = False

    stop music fadeout 1.0
    show screen day_banner("HARI 7", get_day_subtitle(7))
    pause 2.4
    hide screen day_banner with dissolve

    play music bgm_daily fadein 1.2
    scene bg kamar_siang with dissolve
    show kevin at pos_center with dissolve

    "Hari ketujuh akhirnya tiba. Matahari pagi menembus tirai kamar kos Kevin di Bojongsoang."
    k "Tujuh hari penuh perjuangan... Hari ini adalah hari penentuan segalanya: sidang skripsiku, kondisi tabunganku, dan masa depan hubunganku dengan Alya."
    "Kevin menarik napas dalam-dalam, mengecek map naskah skripsi dan saldo rekening di ponselnya, lalu melangkah keluar kamar."

    $ ending_result = evaluate_ending()

    if ending_result == "special":
        jump ending_special
    elif ending_result == "good":
        jump ending_good
    else:
        jump ending_bad


## =============================================================================
## A. SPECIAL ENDING — WISUDA & LAMARAN DI BOJONGSOANG
## =============================================================================

label ending_special:
    play music bgm_campus fadein 1.0
    scene bg kampus with dissolve
    show dosen at pos_right with dissolve
    show kevin at pos_left with dissolve

    d "Kevin Nugraha... Setelah melalui proses sidang dan verifikasi revisi menyeluruh, dewan penguji memutuskan kamu dinyatakan LULUS dengan nilai sangat memuaskan!"
    k "Terima kasih banyak, Pak! Terima kasih sudah membimbing saya sampai titik ini!"
    d "Selamat, Kevin. Perjuanganmu di semester 14 akhirnya terbayar lunas."

    play music bgm_romance fadein 1.4
    scene bg toko_bunga_depan with dissolve
    show kevin at pos_center with dissolve

    "Dengan gelar sarjana di genggaman dan tabungan sebesar [format_rupiah(money)] yang sudah melampaui target, Kevin mampir ke toko bunga tempat ia dan Alya pernah singgah."

    scene bg toko_bunga_dalam with dissolve
    show kevin at pos_center with dissolve
    k "Permisi Kak, saya mau pesan satu buket bunga mawar putih dan peach yang paling cantik, ya."
    "Kevin merogoh saku kemejanya. Di dalam kotak beludru kecil, sebuah cincin sederhana yang sudah lama ia impikan kini siap ia berikan."

    scene bg dating with dissolve
    show kevin at pos_left with dissolve
    show alya happy at pos_right with dissolve

    a "BUB!! Selamat ya atas kelulusannya!! Aku bangga banget sama kamu, akhirnya resmi jadi Sarjana Informatika!!"
    k "Makasih banyak, Al. Aku nggak mungkin bisa sampai sini tanpa kamu yang selalu ada di sampingku."

    "Kevin menyodorkan buket bunga putih dan peach ke hadapan Alya."
    show alya blush at pos_right with dissolve
    a "Wah... kamu beneran ingat bunga favoritku?! Cantik banget, Bub..."
    k "Al... selama tujuh hari terakhir ini aku belajar banyak hal. Soal tanggung jawab, soal berjuang, dan soal siapa orang yang paling ingin aku ajak menua bersama."

    play music bgm_ending_good fadein 1.5
    "Kevin menarik napas pelan, membuka kotak cincin kecil di tangannya, dan menatap mata Alya penuh keyakinan."
    k "Alya Kinanti... sekarang aku sudah lulus, dan aku siap membangun masa depan yang lebih baik. Maukah kamu menikah denganku?"

    show alya blush at pos_right with dissolve
    "Mata Alya berkaca-kaca, lalu senyum paling cerah yang pernah Kevin lihat merekah di wajahnya."
    a "Iya, Bub... IYA!! Aku mau!!"

    scene bg main_menu with flash_white
    "Beberapa bulan kemudian, kisah cinta yang tumbuh di sudut sederhana Bojongsoang itu resmi berlabuh di pelaminan."
    "Di tengah tepuk tangan Jonathan, Radit, keluarga, dan sahabat-sahabat kampus, Kevin menggenggam erat tangan Alya—memulai babak kehidupan baru yang penuh kebahagiaan."

    call screen ending_summary(
        "special",
        "Wisuda & Lamaran di Bojongsoang",
        "Kevin lulus dengan gemilang, mencapai kestabilan finansial, dan melamar Alya hingga keduanya resmi menikah!"
    )
    return


## =============================================================================
## B. GOOD ENDING — LANGKAH BARU BERSAMA
## =============================================================================

label ending_good:
    play music bgm_campus fadein 1.0
    scene bg kampus with dissolve
    show dosen at pos_right with dissolve
    show kevin at pos_left with dissolve

    d "Selamat, Kevin. Revisimu sudah tuntas 100 persen dan presentasi sidangmu berjalan lancar. Kamu dinyatakan LULUS!"
    k "Alhamdulillah... Terima kasih banyak, Pak! Akhirnya perjuangan panjang ini selesai juga."

    play music bgm_ending_good fadein 1.4
    scene bg dating with dissolve
    show kevin at pos_left with dissolve
    show alya happy at pos_right with dissolve

    a "Selamat ya, Bub! Kamu beneran berhasil membuktikan kalau kamu bisa lulus dan mandiri!"
    k "Iya, Al. Tabunganku sekarang juga sudah aman di angka [format_rupiah(money)]. Akhirnya beban di pundakku jauh lebih ringan."

    show alya blush at pos_right with dissolve
    a "Meski minggu ini kita sama-sama sibuk, aku senang banget kita masih bisa saling jaga dan merayakan hari ini bareng."
    k "Ke depannya aku janji bakal punya lebih banyak waktu buat kamu, Al. Terima kasih sudah tetap di sini."

    scene bg lorong_siang with dissolve
    "Sore itu terasa begitu cerah di Bojongsoang. Bersama teman-teman kos seperti Radit dan Jonathan yang ikut memberi selamat, Kevin melangkah keluar dari status mahasiswa semester 14 dengan kepala tegak."
    "Masa depan yang lebih terang kini menanti di depan mata."

    call screen ending_summary(
        "good",
        "Langkah Baru Bersama",
        "Kevin berhasil menuntaskan skripsinya 100%, mengamankan kondisi finansial, dan menjaga hubungannya tetap hangat bersama Alya."
    )
    return


## =============================================================================
## C. BAD ENDING — SEMESTER 15 MENANTI
## =============================================================================

label ending_bad:
    play music bgm_ending_bad fadein 1.5
    $ missing = get_missing_targets()

    scene bg kamar_malam with dissolve
    show kevin at pos_center with dissolve

    "Malam di Hari ke-7 terasa jauh lebih sunyi dan dingin dari biasanya. Kevin duduk terdiam di kamar kosnya, menatap realitas yang harus ia hadapi."

    if "skripsi" in missing:
        "Naskah skripsinya yang baru mencapai [thesis] persen terpaksa ditolak untuk masuk jadwal sidang periode ini. Bayang-bayang perpanjangan ke semester 15 kini menjadi kenyataan pahit."
        k "Kenapa aku nggak lebih fokus nyelesain revisi kemarin..."

    if "uang" in missing:
        "Saldo tabungannya yang hanya tersisa [format_rupiah(money)] belum cukup untuk menutup biaya hidup dan tagihan kos bulan depan."
        k "Keuanganku juga masih jauh dari aman... bagaimana aku mau bertahan bulan depan?"

    if "love" in missing:
        show alya sad at pos_right with dissolve
        "Ponsel di atas meja menyala pelan. Sebuah pesan perpisahan dari Alya tertera di layar—hubungannya yang dingin di angka [love] persen tak lagi sanggup bertahan."
        a "“Maaf Bub, aku rasa kita perlu jalan masing-masing dulu. Semoga suatu hari kamu bisa nemuin keseimbangan hidup kamu ya.”"
        hide alya with dissolve

    k "Tujuh hari ternyata lewat begitu cepat... Andai aku bisa mengatur waktu, pekerjaan, skripsi, dan perasaanku dengan lebih baik."
    "Lampu kamar kos meredup. Di sudut Bojongsoang yang sunyi, Kevin hanya bisa berharap mendapat kesempatan kedua untuk memperbaiki semuanya."

    call screen ending_summary(
        "bad",
        "Semester 15 Menanti...",
        "Kevin belum berhasil memenuhi seluruh target finansial, skripsi, dan hubungannya dengan Alya. Coba atur kembali strategimu di permainan berikutnya!"
    )
    return
