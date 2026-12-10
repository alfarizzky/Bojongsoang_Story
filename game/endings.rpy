## Bojongsoang Story — Day 7 Climax & 6 Final Endings System
## Strictly aligned with GDD v1.1, Master Notes (Bab 9), and Note Mekanisme Status Final:
##   1. Good Ending (Uang >= 400k, Skripsi 100%, Love >= 50%)
##      - Love 100%: Bonus adegan Kevin melamar Alya
##      - Love 50%:  Merayakan kelulusan bersama Alya tanpa adegan melamar
##   2. Success Comes at a Cost (Uang >= 400k, Skripsi 100%, Love 0%)
##   3. A Humble New Beginning (Uang < 400k, Skripsi 100%, Love >= 50%)
##   4. Lulus, tetapi Kehilangan Banyak Hal (Uang < 400k, Skripsi 100%, Love 0%)
##   5. Drop Out (Skripsi < 100%, dan minimal salah satu Uang >= 400k atau Love >= 50%)
##   6. The Worst Outcome (Uang < 400k, Skripsi < 100%, Love 0%)
## Note: Pada seluruh kondisi Love 0%, perpisahan disampaikan langsung melalui narasi tanpa chat.

label day_7_climax:
    $ day = 7
    $ current_slot = 1
    $ hud_visible = False

    stop music fadeout 1.0
    show screen day_banner("DAY 7", get_day_subtitle(7))
    pause 2.4
    hide screen day_banner with dissolve

    play music bgm_daily fadein 1.2
    scene bg kamar_siang with dissolve
    show kevin kos at pos_center with dissolve

    "Hari ketujuh akhirnya tiba. Matahari pagi menembus jendela kamar kos Kevin di Bojongsoang."
    k "Enam hari penuh perjuangan... Hari ini adalah hari penentuan segalanya: kelulusan semester 14, kondisi keuangan, dan hubunganku dengan Alya."
    "Kevin menarik napas dalam-dalam, mengganti pakaian dengan kemeja kampus, lalu melangkah keluar menuju kampus."

    $ ending_result = evaluate_ending()

    if ending_result == "good_proposal":
        jump ending_good_proposal
    elif ending_result == "good":
        jump ending_good
    elif ending_result == "success_cost":
        jump ending_success_cost
    elif ending_result == "humble":
        jump ending_humble
    elif ending_result == "graduated_loss":
        jump ending_graduated_loss
    elif ending_result == "worst":
        jump ending_worst
    else:
        jump ending_dropout


## =============================================================================
## 1A. GOOD ENDING (BONUS MELAMAR ALYA — AFFECTION 100%)
##     Syarat: Uang >= Rp400.000, Skripsi 100%, Love Meter == 100%
## =============================================================================

label ending_good_proposal:
    play music bgm_campus fadein 1.0
    scene bg kampus with dissolve
    show dosen at pos_right with dissolve
    show kevin skripsi fokus at pos_left with dissolve

    d "Kevin Nugraha... Setelah melalui sidang dan verifikasi revisi menyeluruh, dewan penguji memutuskan kamu dinyatakan LULUS dengan hasil memuaskan!"
    show kevin skripsi at pos_left with dissolve
    k "Terima kasih banyak, Pak! Terima kasih sudah membimbing saya hingga akhirnya lulus di semester 14 ini."
    d "Selamat, Kevin. Konsistensimu selama seminggu terakhir akhirnya terbayar lunas."

    play music bgm_romance fadein 1.4
    scene bg toko_bunga_depan with dissolve
    show kevin date at pos_center with dissolve
    "Dengan gelar sarjana di tangan dan tabungan sebesar [format_rupiah(money)] yang sudah aman untuk biaya kos serta administrasi sidang, Kevin mampir ke toko bunga yang pernah ia kunjungi bersama Alya."

    scene bg toko_bunga_dalam with dissolve
    show kevin date senyum at pos_center with dissolve
    k "Permisi Kak, saya mau pesan satu buket bunga warna putih dan peach yang paling cantik, ya."
    "Di saku blazer-nya, sebuah kotak cincin sederhana yang sudah ia siapkan dengan penuh keyakinan terasa hangat."

    scene bg dating with dissolve
    show kevin date senyum at pos_left with dissolve
    show alya tawa at pos_right with dissolve

    a "BUB!! Selamat ya atas kelulusannya!! Aku bangga banget sama kamu, akhirnya resmi jadi Sarjana Informatika!"
    k "Makasih banyak, Al. Aku nggak mungkin bisa sampai titik ini tanpa kamu yang selalu ada di sampingku."

    "Kevin menyerahkan buket bunga putih dan peach ke hadapan Alya."
    show alya senyum at pos_right with dissolve
    a "Wah... kamu beneran ingat bunga favoritku?! Cantik banget, Bub..."

    show kevin date at pos_left with dissolve
    k "Al... selama tujuh hari terakhir ini aku belajar banyak hal. Soal tanggung jawab, soal berjuang, dan soal siapa orang yang paling ingin aku ajak melangkah ke masa depan."

    play music bgm_ending_good fadein 1.5
    "Kevin membuka kotak cincin kecil di tangannya, lalu menatap mata Alya dengan tulus."
    show kevin date senyum at pos_left with dissolve
    k "Alya Kinanti... sekarang aku sudah lulus dan siap membangun masa depan yang lebih baik. Maukah kamu menikah denganku?"

    show alya tawa at pos_right with dissolve
    "Mata Alya berkaca-kaca haru, disusul senyum paling cerah yang pernah Kevin lihat."
    a "Iya, Bub... IYA!! Aku mau!!"

    scene bg main_menu with flash_white
    "Di sudut sederhana Bojongsoang tempat segala perjuangan dimulai, Kevin menutup babak kuliahnya dengan kemenangan sempurna—lulus, mandiri, dan melangkah menuju masa depan bersama Alya."

    call screen ending_summary(
        "good_proposal",
        "Good Ending — Wisuda & Lamaran",
        "Kevin berhasil lulus dari semester 14, kondisi keuangan aman, dan melamar Alya sebagai awal babak baru hidup mereka (Bonus Affection 100%)."
    )
    return


## =============================================================================
## 1B. GOOD ENDING (TANPA MELAMAR — AFFECTION 50%)
##     Syarat: Uang >= Rp400.000, Skripsi 100%, Love Meter >= 50% (< 100%)
## =============================================================================

label ending_good:
    play music bgm_campus fadein 1.0
    scene bg kampus with dissolve
    show dosen at pos_right with dissolve
    show kevin skripsi fokus at pos_left with dissolve

    d "Selamat, Kevin. Seluruh revisimu tuntas 100 persen dan presentasi sidangmu berjalan baik. Kamu dinyatakan LULUS!"
    show kevin skripsi at pos_left with dissolve
    k "Alhamdulillah... Terima kasih banyak, Pak! Akhirnya perjuangan panjang ini selesai juga."

    play music bgm_ending_good fadein 1.4
    scene bg dating with dissolve
    show kevin date senyum at pos_left with dissolve
    show alya tawa at pos_right with dissolve

    a "Selamat ya, Bub! Kamu beneran berhasil membuktikan kalau kamu bisa lulus dan mandiri!"
    k "Iya, Al. Tabunganku sekarang juga sudah aman di angka [format_rupiah(money)] untuk kos dan administrasi sidang. Beban di pundakku akhirnya terangkat."

    show alya senyum at pos_right with dissolve
    a "Meski minggu ini kita sama-sama sibuk, aku senang banget kita masih bisa saling jaga dan merayakan kelulusan ini bareng."
    show kevin date teasing at pos_left with dissolve
    k "Ke depannya aku janji bakal punya lebih banyak waktu buat kamu, Al. Terima kasih sudah tetap percaya sama aku."

    scene bg lorong_siang with dissolve
    show kevin senyum at pos_center with dissolve
    show radit ketawa at pos_left with dissolve
    show jonathan senyum at pos_right with dissolve
    "Sore itu terasa begitu cerah di Bojongsoang. Bersama Radit, Jonathan, dan Alya yang ikut merayakan kelulusannya, Kevin resmi meninggalkan status mahasiswa semester 14 dengan kepala tegak."

    call screen ending_summary(
        "good",
        "Good Ending",
        "Kevin berhasil lulus dari semester 14 dengan keuangan aman dan merayakan kelulusannya bersama Alya."
    )
    return


## =============================================================================
## 2. SUCCESS COMES AT A COST
##    Syarat: Uang >= Rp400.000, Skripsi 100%, Love Meter 0% (< 50%)
##    Catatan GDD: Perpisahan disampaikan langsung melalui narasi tanpa adegan chat.
## =============================================================================

label ending_success_cost:
    play music bgm_campus fadein 1.0
    scene bg kampus with dissolve
    show dosen at pos_right with dissolve
    show kevin skripsi fokus at pos_left with dissolve

    d "Kevin, seluruh revisimu sudah memenuhi syarat dan sidangmu berhasil. Kamu resmi dinyatakan LULUS."
    show kevin skripsi at pos_left with dissolve
    k "Terima kasih banyak, Pak."

    play music bgm_ending_bad fadein 1.4
    scene bg kamar_malam with dissolve
    show kevin kos at pos_center with dissolve

    "Malam setelah kelulusan, Kevin kembali ke kamar kosnya. Di atas meja tersimpan map kelulusan yang sudah lama ia impikan, dan saldo rekeningnya sebesar [format_rupiah(money)] lebih dari cukup untuk melunasi kos serta biaya administrasi sidang."
    "Namun, kamar itu terasa jauh lebih sunyi dari biasanya. Tidak ada perayaan hangat, dan tidak ada lagi sosok Alya di sisinya."
    "Hubungan Kevin dengan Alya telah berakhir. Terlalu sering menunda dan menolak meluangkan waktu membuat jarak di antara mereka tak lagi bisa dijembatani."
    show kevin kos kesel at pos_center with dissolve
    k "Aku berhasil lulus... dan keuanganku aman. Tapi ternyata, tidak semua hal bisa dipertahankan bersamaan."
    "Kevin menatap gelapnya langit Bojongsoang dari jendela kamar. Kesuksesan itu memang berhasil ia raih, tetapi dengan harga yang sangat mahal."

    call screen ending_summary(
        "success_cost",
        "Success Comes at a Cost",
        "Kevin berhasil lulus dari semester 14 dan kondisi finansialnya aman, namun hubungannya dengan Alya berakhir."
    )
    return


## =============================================================================
## 3. A HUMBLE NEW BEGINNING
##    Syarat: Uang < Rp400.000, Skripsi 100%, Love Meter >= 50%
## =============================================================================

label ending_humble:
    play music bgm_campus fadein 1.0
    scene bg kampus with dissolve
    show dosen at pos_right with dissolve
    show kevin skripsi fokus at pos_left with dissolve

    d "Selamat, Kevin. Skripsimu sudah tuntas 100 persen dan kamu dinyatakan LULUS di batas akhir semester 14 ini."
    show kevin skripsi at pos_left with dissolve
    k "Alhamdulillah... Terima kasih banyak atas bimbingannya selama ini, Pak."

    play music bgm_romance fadein 1.4
    scene bg dating with dissolve
    show kevin date at pos_left with dissolve
    show alya senyum at pos_right with dissolve

    "Sore itu Kevin bertemu Alya untuk merayakan kelulusannya secara sederhana. Meski lega akhirnya resmi lulus, pikiran Kevin sempat berat melihat saldo tabungannya yang hanya tersisa [format_rupiah(money)]—belum mencapai target ideal untuk biaya kos dan administrasi."
    a "Selamat ya, Bub! Kamu berhasil nyelesain skripsi kamu sampai garis finis!"
    k "Makasih, Al... Jujur, kondisi keuanganku sekarang masih pas-pasan banget. Habis ini aku harus kerja lebih keras lagi buat nutup kebutuhan dari nol."
    show alya tawa at pos_right with dissolve
    a "Nggak apa-apa kok, Bub! Yang penting kamu udah lulus dan kita masih sama-sama di sini."
    show alya senyum at pos_right with dissolve
    a "Pelan-pelan aja, kita mulai semuanya dari nol bareng-bareng ya."
    show kevin date senyum at pos_left with dissolve
    k "Iya, Al. Makasih udah selalu ada buat aku."
    "Meski dompetnya masih tipis, Kevin melangkah ke babak hidup yang baru dengan hati hangat—karena ia tahu ia tidak berjalan sendirian."

    call screen ending_summary(
        "humble",
        "A Humble New Beginning",
        "Kevin berhasil lulus dan hubungannya dengan Alya tetap bertahan, namun keuangannya pas-pasan; keduanya memulai hidup baru pelan-pelan dari nol."
    )
    return


## =============================================================================
## 4. LULUS, TETAPI KEHILANGAN BANYAK HAL
##    Syarat: Uang < Rp400.000, Skripsi 100%, Love Meter 0% (< 50%)
##    Catatan GDD: Perpisahan disampaikan langsung melalui narasi tanpa adegan chat.
## =============================================================================

label ending_graduated_loss:
    play music bgm_campus fadein 1.0
    scene bg kampus with dissolve
    show dosen at pos_right with dissolve
    show kevin skripsi fokus at pos_left with dissolve

    d "Kevin, sidangmu selesai dan kamu dinyatakan LULUS dari semester 14."
    k "Terima kasih, Pak..."

    play music bgm_ending_bad fadein 1.5
    scene bg kamar_malam with dissolve
    show kevin kos at pos_center with dissolve

    "Kevin akhirnya resmi terbebas dari bayang-bayang Drop Out. Namun, kelegaan itu tidak bertahan lama begitu ia kembali ke kamar kosnya."
    "Tabungannya yang hanya tersisa [format_rupiah(money)] tidak mencukupi target biaya kos dan administrasi sidang, membuatnya harus segera mencari pinjaman atau pekerjaan tambahan."
    "Lebih pahit lagi, hubungannya dengan Alya juga telah berakhir. Sikapnya yang terus mengabaikan waktu bersama membuat Alya memilih mengakhiri semuanya."
    show kevin kos kesel at pos_center with dissolve
    k "Skripsi akhirnya selesai... tapi kenapa rasanya semuanya justru terasa kosong begini?"
    "Kevin duduk terdiam di kamar kos yang sunyi. Ia memang berhasil lulus, tetapi harus kehilangan banyak hal berharga di sepanjang perjalanannya."

    call screen ending_summary(
        "graduated_loss",
        "Lulus, tetapi Kehilangan Banyak Hal",
        "Kevin berhasil lulus dari semester 14, tetapi kondisi keuangannya menipis dan hubungannya dengan Alya berakhir."
    )
    return


## =============================================================================
## 5. DROP OUT
##    Syarat: Skripsi < 100%, dan minimal salah satu Uang >= Rp400.000 atau Love >= 50%
##    Catatan GDD: Jika Love 0%, putus disampaikan langsung melalui narasi tanpa chat.
## =============================================================================

label ending_dropout:
    play music bgm_drama fadein 1.2
    scene bg kampus with dissolve
    show dosen kesel at pos_right with dissolve
    show kevin skripsi fokus at pos_left with dissolve

    d "Kevin... Progres skripsimu baru [thesis] persen sementara batas akhir pendaftaran sidang semester 14 sudah ditutup hari ini."
    show dosen teriak at pos_right with dissolve
    d "Saya sudah berkali-kali mengingatkan kamu untuk tidak menunda-nunda!"
    show dosen at pos_right with dissolve
    d "Dengan sangat berat hati, pihak kampus tidak lagi bisa memperpanjang masa studimu. Kamu resmi dinyatakan Drop Out."

    play music bgm_ending_bad fadein 1.4
    "Langkah Kevin terasa gontai saat meninggalkan ruang bimbingan. Perjuangan panjangnya di kampus akhirnya harus terhenti sebelum garis finis."

    if love >= TARGET_LOVE_GOOD and money >= TARGET_MONEY:
        scene bg dating with dissolve
        show kevin at pos_left with dissolve
        show alya senyum at pos_right with dissolve
        "Meski pukulan itu sangat berat, Kevin tidak benar-benar jatuh sendirian. Tabungannya sebesar [format_rupiah(money)] masih cukup menjadi pegangan hidup sementara, dan Alya tetap setia mendampinginya."
        a "Nggak apa-apa, Bub... Ini bukan akhir dari segalanya. Kamu masih punya kemampuan, dan aku masih ada di sini nemenin kamu bangkit lagi."
        show kevin senyum at pos_left with dissolve
        k "Makasih banyak, Al... Aku nggak akan nyerah sampai di sini."

    elif love >= TARGET_LOVE_GOOD:
        scene bg dating with dissolve
        show kevin at pos_left with dissolve
        show alya senyum at pos_right with dissolve
        "Saldo tabungannya yang hanya [format_rupiah(money)] membuatnya cemas memikirkan hari esok setelah resmi Drop Out. Namun, kehadiran Alya yang tetap bertahan di sisinya menjadi satu-satunya pegangan yang menguatkan Kevin."
        a "Jangan nyalahin diri sendiri terus ya, Bub. Pelan-pelan kita cari jalan keluar bareng-bareng. Aku percaya kamu masih bisa bangkit."
        k "Makasih, Al... Untung masih ada kamu."

    else:
        scene bg kamar_malam with dissolve
        show kevin kos at pos_center with dissolve
        "Kevin kembali ke kamar kosnya dengan langkah berat. Selain resmi Drop Out dari kampus, hubungannya dengan Alya juga telah berakhir karena jarak dan waktu yang tak pernah ia sisihkan."
        "Satu-satunya pegangan yang masih tersisa hanyalah tabungan sebesar [format_rupiah(money)] dari kerja kerasnya selama ini—cukup untuk menyambung hidup sementara sambil memikirkan langkah baru di luar bangku kuliah."
        k "Semuanya memang nggak berjalan sesuai rencana... Setidaknya masih ada tabungan ini buat mulai dari awal lagi."

    call screen ending_summary(
        "dropout",
        "Drop Out",
        "Kevin gagal menyelesaikan skripsi di batas akhir semester 14 sehingga resmi Drop Out, namun masih memiliki pegangan dari tabungan atau dukungan Alya."
    )
    return


## =============================================================================
## 6. THE WORST OUTCOME
##    Syarat: Uang < Rp400.000, Skripsi < 100%, Love Meter 0% (< 50%)
##    Catatan GDD: Perpisahan disampaikan langsung melalui narasi tanpa adegan chat.
## =============================================================================

label ending_worst:
    play music bgm_drama fadein 1.2
    scene bg kampus with dissolve
    show dosen kesel at pos_right with dissolve
    show kevin skripsi fokus at pos_left with dissolve

    d "Kevin, batas akhir semester 14 telah lewat dan progres skripsimu masih terhenti di angka [thesis] persen."
    show dosen teriak at pos_right with dissolve
    d "Tidak ada lagi toleransi perpanjangan waktu. Mulai hari ini, status kemahasiswaanmu resmi dinyatakan Drop Out!"

    play music bgm_ending_bad fadein 1.5
    scene bg kamar_malam with dissolve
    show kevin kos kesel at pos_center with dissolve

    "Malam di Hari ke-7 terasa begitu dingin dan menekan. Di kamar kos yang gelap, Kevin duduk terdiam menatap kenyataan pahit yang datang bersamaan."
    "Ia resmi Drop Out dari kampus setelah bertahun-tahun bertahan hingga semester 14."
    "Saldo tabungannya yang hanya tersisa [format_rupiah(money)] bahkan tidak mencukupi untuk menutup biaya kos dan kebutuhan hidup bulan depan."
    "Dan di tengah semua keterpurukan itu, hubungannya dengan Alya juga telah berakhir. Tak ada lagi tempat bersandar di saat ia paling membutuhkannya."
    show kevin kos at pos_center with dissolve
    k "Skripsi gagal... uang nggak cukup... dan Alya pun sudah pergi. Andai dari awal aku bisa mengatur hidupku dengan lebih baik..."
    "Lampu kamar kos meredup. Di sudut Bojongsoang yang sunyi, Kevin harus menghadapi konsekuensi terberat dari setiap pilihan yang ia ambil."

    call screen ending_summary(
        "worst",
        "The Worst Outcome",
        "Kevin resmi Drop Out, kondisi finansial tidak mencukupi untuk kebutuhan kos, dan hubungannya dengan Alya berakhir."
    )
    return
