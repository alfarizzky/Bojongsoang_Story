## Bojongsoang Story — Day 7 (Time Skip, Splash Art & 6 Final Endings)
## Synchronized with script_day7.docx, GDD v1.1, and Master Notes:
##   1. Good Ending (splash_good_ending; Cabang B Love 100%: splash_melamar)
##   2. Success Comes at a Cost (splash_success_cost)
##   3. A Humble New Beginning (splash_humble_beginning)
##   4. Lulus, tetapi Kehilangan Banyak Hal (splash_lulus_kehilangan)
##   5. Drop Out (splash_drop_out)
##   6. The Worst Outcome (splash_the_worst_outcome)

label day_7_climax:
    $ day = 7
    $ current_slot = 1
    $ hud_visible = False

    # SCENE 0 — TRANSISI TIME SKIP (SEMUA ENDING)
    stop music fadeout 1.2
    scene bg black with fade
    show screen day_banner("DAY 7", get_day_subtitle(7))
    pause 2.2
    hide screen day_banner with dissolve

    "Beberapa minggu kemudian..."
    "Batas akhir semester 14 telah berlalu. Segala kerja keras, pengorbanan waktu, dan pilihan yang diambil Kevin selama di Bojongsoang kini membuahkan hasilnya masing-masing."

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
## ENDING 1A — GOOD ENDING (TANPA MELAMAR — AFFECTION 50%)
## =============================================================================

label ending_good:
    play music bgm_ending_good fadein 1.4
    scene splash good_ending with dissolve

    "Setelah melewati perjuangan panjang di semester 14, Kevin akhirnya resmi dinyatakan lulus. Sidang skripsinya berjalan lancar, dan dosen pembimbing yang selama ini tegas akhirnya mengangguk puas."
    "Tabungan hasil kerja kerasnya selama ini ([format_rupiah(money)]) cukup untuk melunasi seluruh kebutuhan kos dan biaya administrasi kelulusan tanpa harus merasa terbebani."
    "Di luar ruangan, Alya menyambutnya dengan senyum paling hangat yang pernah Kevin lihat. Mereka merayakan kelulusan itu bersama dengan perasaan lega yang sulit dijelaskan dengan kata-kata."

    a "Selamat ya, Bub! Akhirnya kamu resmi lulus juga! Aku bangga banget sama kamu."
    k "Makasih udah selalu nemenin dan sabar sama aku selama ini."
    a "Sekarang beban kamu udah lepas, Bub. Ayo kita mulai babak baru pelan-pelan bareng ya!"

    "Kevin tersenyum tipis. Untuk pertama kalinya setelah sekian lama, masa depan tidak lagi terasa menakutkan. Perjuangannya di Bojongsoang ditutup dengan kemenangan yang utuh."

    play music bgm_chapter_complete fadein 1.0 noloop
    call screen ending_summary(
        "good",
        "GOOD ENDING — Akhirnya, Sarjana",
        "Kevin berhasil lulus dari semester 14 dengan keuangan aman dan merayakan kelulusannya bersama Alya."
    )
    return


## =============================================================================
## ENDING 1B — GOOD ENDING (TRUE — BONUS ADEGAN MELAMAR ALYA, AFFECTION 100%)
## =============================================================================

label ending_good_proposal:
    play music bgm_ending_good fadein 1.4
    scene splash good_ending with dissolve

    "Setelah melewati perjuangan panjang di semester 14, Kevin akhirnya resmi dinyatakan lulus. Sidang skripsinya berjalan lancar, dan dosen pembimbing yang selama ini tegas akhirnya mengangguk puas."
    "Tabungan hasil kerja kerasnya selama ini ([format_rupiah(money)]) cukup untuk melunasi seluruh kebutuhan kos dan biaya administrasi kelulusan tanpa harus merasa terbebani."
    "Di luar ruangan, Alya menyambutnya dengan senyum paling hangat yang pernah Kevin lihat. Mereka merayakan kelulusan itu bersama dengan perasaan lega yang sulit dijelaskan dengan kata-kata."

    a "Selamat ya, Bub! Akhirnya kamu resmi lulus juga! Aku bangga banget sama kamu."
    k "Makasih udah selalu nemenin dan sabar sama aku selama ini."

    # CABANG B — BONUS ADEGAN MELAMAR ALYA
    scene splash melamar with flash_white
    "Setelah tawa mereka mereda, Kevin terdiam sejenak. Raut wajahnya yang biasanya cuek berubah menjadi jauh lebih serius."
    k "Sekarang skripsi udah selesai, dan aku udah siap mulai hidup baru. Selama ini kamu satu-satunya orang yang selalu ada di samping aku."
    k "Aku nggak mau cuma jalan bareng sampai sini aja. Kamu mau nggak... nikah sama aku?"
    a "Bub... kamu serius?! Iya, aku mau! Tentu aja aku mau!"

    "Dengan gelar sarjana di tangan, finansial yang aman, dan Alya yang menerima lamarannya, Kevin menutup kisahnya di Bojongsoang dengan akhir paling indah yang bisa ia impikan."

    play music bgm_chapter_complete fadein 1.0 noloop
    call screen ending_summary(
        "good_proposal",
        "GOOD ENDING (TRUE) — Akhirnya, Sarjana & Awal Selamanya",
        "Kevin lulus dari semester 14, keuangan aman, dan melamar Alya sebagai awal babak baru hidup mereka (Bonus Affection 100%)."
    )
    return


## =============================================================================
## ENDING 2 — SUCCESS COMES AT A COST
## =============================================================================

label ending_success_cost:
    play music bgm_ending_bad fadein 1.4
    scene splash success_cost with dissolve

    "Kevin berhasil menyelesaikan skripsinya tepat sebelum batas akhir semester 14 dan resmi dinyatakan lulus. Kondisi keuangannya pun aman—seluruh biaya kos dan administrasi kelulusan terbayar lunas dari hasil kerjanya ([format_rupiah(money)])."
    "Di atas kertas, Kevin berhasil memenangkan segalanya. Namun di tengah keramaian perayaan kelulusan, ia hanya berdiri sendirian."
    "Hubungannya dengan Alya telah benar-benar berakhir. Setelah terus-menerus diabaikan dan tidak pernah mendapat ruang di tengah kesibukan Kevin, Alya akhirnya memilih pergi dari hidupnya."
    "Kevin menatap berkas kelulusannya dalam diam. Ia berhasil meraih gelar dan keamanan finansial, tetapi harus membayarnya dengan kehilangan orang yang paling tulus mendukungnya."

    scene bg black with fade
    call screen ending_summary(
        "success_cost",
        "SUCCESS COMES AT A COST — Berdiri Sendirian di Puncak",
        "Kevin berhasil lulus dan kondisi finansialnya aman, namun hubungannya dengan Alya berakhir."
    )
    return


## =============================================================================
## ENDING 3 — A HUMBLE NEW BEGINNING
## =============================================================================

label ending_humble:
    play music bgm_ending_warm fadein 1.4
    scene splash humble_beginning with dissolve

    "Kevin berhasil menuntaskan skripsinya dan resmi lulus dari semester 14. Beban kuliah yang menghantuinya bertahun-tahun akhirnya berakhir."
    "Meski begitu, kondisi keuangannya masih jauh dari kata aman. Tabungannya pas-pasan ([format_rupiah(money)]), dan ia harus mulai berjuang dari nol lagi untuk menutup kebutuhan hidup pasca-lulus."
    "Sempat muncul rasa minder karena belum bisa memberikan perayaan yang layak, tetapi Alya tetap berdiri di sisinya tanpa sedikit pun mengeluh."

    a "Nggak apa-apa kok, Bub. Yang penting kamu udah lulus. Soal sisanya, kita mulai pelan-pelan dari nol bareng-bareng ya."

    "Hidup setelah kuliah memang belum langsung mudah, tetapi selama masih ada Alya di sampingnya, Kevin tahu ia punya alasan kuat untuk terus melangkah."

    scene bg black with fade
    call screen ending_summary(
        "humble",
        "A HUMBLE NEW BEGINNING — Mulai dari Nol, Bareng Kamu",
        "Kevin berhasil lulus dan hubungannya dengan Alya tetap bertahan; keduanya memulai kehidupan baru pelan-pelan dari nol."
    )
    return


## =============================================================================
## ENDING 4 — LULUS, TETAPI KEHILANGAN BANYAK HAL
## =============================================================================

label ending_graduated_loss:
    play music bgm_ending_bad fadein 1.4
    scene splash lulus_kehilangan with dissolve

    "Kevin berhasil menyelamatkan status kuliahnya di detik-detik terakhir semester 14 dan akhirnya menyandang gelar sarjana."
    "Namun tidak ada perayaan yang menantinya. Tabungannya menipis ([format_rupiah(money)]) hingga menyisakan kekhawatiran baru soal biaya kos dan hidup bulan depan."
    "Lebih dari itu, hubungannya dengan Alya juga telah kandas. Karena selalu ditolak dan dikesampingkan, Alya memilih mengakhiri semuanya dan melangkah pergi."
    "Di kamar kos yang sepi, Kevin hanya menatap gelar yang baru diraihnya. Ia memang lulus, tetapi terlalu banyak hal berharga yang terlepas sepanjang perjalanan."

    scene bg black with fade
    call screen ending_summary(
        "graduated_loss",
        "LULUS, TETAPI KEHILANGAN BANYAK HAL — Gelar yang Hampa",
        "Kevin berhasil lulus dari semester 14, tetapi tabungannya menipis dan hubungannya dengan Alya berakhir."
    )
    return


## =============================================================================
## ENDING 5 — DROP OUT
## =============================================================================

label ending_dropout:
    play music bgm_ending_bad fadein 1.4
    scene splash drop_out with dissolve

    "Batas akhir semester 14 telah lewat, sementara skripsi Kevin tidak pernah mencapai tahap selesai (terhenti di [thesis] persen). Meski di aspek lain ia masih sempat bertahan, tanpa skripsi yang tuntas tidak ada lagi perpanjangan waktu—status perkuliahannya resmi berakhir dengan keputusan Drop Out."
    "Tujuh tahun perjuangan di bangku kuliah runtuh begitu saja tanpa membawa pulang gelar sarjana. Rasa sesal dan kecewa menghantam Kevin dengan keras."

    if love >= TARGET_LOVE_GOOD:
        "Meski kecewa berat pada dirinya sendiri, Kevin tidak sepenuhnya sendirian. Alya tetap memilih bertahan di sisinya, menyemangatinya bahwa hidup tidak berhenti di ijazah dan mereka masih bisa mencari jalan baru bersama."
    else:
        "Hubungannya dengan Alya memang telah berakhir karena terus diabaikan, tetapi setidaknya tabungan sebesar [format_rupiah(money)] yang ia kumpulkan masih memberi Kevin pegangan untuk melanjutkan kerja penuh waktu dan menata ulang hidupnya dari luar kampus."

    scene bg black with fade
    call screen ending_summary(
        "dropout",
        "DROP OUT — Batas Waktu Habis",
        "Kevin gagal menuntaskan skripsi di batas akhir semester 14 sehingga resmi Drop Out, namun masih memiliki pegangan dari tabungan atau dukungan Alya."
    )
    return


## =============================================================================
## ENDING 6 — THE WORST OUTCOME
## =============================================================================

label ending_worst:
    play music bgm_ending_bad fadein 1.4
    scene splash the_worst_outcome with dissolve

    "Semester 14 akhirnya berakhir. Namun, Kevin tidak berhasil menyelesaikan skripsinya (terhenti di [thesis] persen). Setelah melewati batas waktu yang diberikan, ia dinyatakan Drop Out."
    "Kondisi keuangannya juga semakin memburuk. Uang yang dimilikinya ([format_rupiah(money)]) tidak cukup untuk memenuhi kebutuhan kos dan biaya hidup ke depannya."
    "Sementara itu, hubungannya dengan Alya telah benar-benar berakhir. Setelah berkali-kali merasa diabaikan dan dikesampingkan, Alya memilih pergi meninggalkan Kevin."
    "Malam itu, Kevin kembali berada di kamar kosnya. Laptopnya masih menyala, menampilkan dokumen skripsi yang belum selesai. Tidak ada pesan baru di ponselnya."
    "Tidak ada lagi yang bisa ia ajak bicara. Tidak ada lagi seseorang yang menunggunya pulang."

    stop music fadeout 1.2
    scene bg black with fade
    pause 0.7

    scene splash the_worst_outcome with dissolve
    "Kamar kos itu terbenam dalam sunyi yang dingin. Semua perjuangan, harapan, dan kesempatan yang pernah ia miliki di Bojongsoang berakhir tanpa sisa di kamar kecil itu."

    scene bg black with fade
    call screen ending_summary(
        "worst",
        "THE WORST OUTCOME — Akhir dari Segalanya",
        "Kevin resmi Drop Out, kondisi keuangannya tidak mencukupi kebutuhan kos, dan hubungannya dengan Alya berakhir."
    )
    return
