## Bojongsoang Story — Special Story Events
## Includes:
##   - Day 2 Event: Date 1 dengan Alya (Slot 2)
##   - Day 3 Morning Event: Bimbingan & Revisi Skripsi di Kampus
##   - Day 4 Night Event: Special Horror Event (Jalan Bojongsoang + Kuntilanak)
##   - Day 5 Event: Date 2 dengan Alya (Slot 2)

## =============================================================================
## DAY 2 — EVENT DATE 1 DENGAN ALYA (SLOT 2)
## =============================================================================

label event_day2_date1:
    play music bgm_daily fadein 1.0
    scene bg kamar_siang with dissolve
    show kevin at pos_center with dissolve

    play sound sfx_notif
    hp "Pesan masuk dari Alya:"
    a "“Bub!! Sore ini kamu kosong nggak? Aku kangen banget nih, udah hampir seminggu kita nggak ketemu. Kita nongkrong bareng yuk di tempat makan dekat kampus!”"

    k "Alya ngajak ketemu sore ini... Kalau aku terima, butuh biaya sekitar Rp30.000 dan bakal pakai Slot 2 hari ini."
    k "Tapi kalau aku tolak, pasti dia bakal kecewa berat..."

    if not can_afford(COST_DATE):
        k "Aduh... uangku sekarang cuma [format_rupiah(money)], belum cukup Rp30.000 buat biaya date. Aku terpaksa harus menolak ajakan Alya kali ini..."

    menu:
        "Apa keputusanmu untuk ajakan date Alya? (Uang saat ini: [format_rupiah(money)])"

        "Terima ajakan date Alya (-Rp30.000, +30% Love Meter)" if can_afford(COST_DATE):
            $ date1_accepted = True
            k "Aku harus luangin waktu buat dia. Lagian aku juga kangen sama Alya."
            play sound sfx_notif
            k "“Boleh banget, Al! Jam 5 aku jemput di depan tempat biasa ya.”"

            play music bgm_romance fadein 1.2
            scene bg dating with dissolve
            show kevin at pos_left with dissolve
            show alya happy at pos_right with dissolve

            a "Bub! Akhirnya ketemu juga! Kamu kelihatan agak kurusan deh, beneran makan teratur kan?"
            k "Hehe, aman kok, Al. Cuma akhir-akhir ini lagi bolak-balik revisi sama kerja aja."
            a "Aku ngerti kok kamu lagi berjuang keras di semester 14 ini. Makanya aku pengen kamu punya waktu buat tarik napas sebentar."

            "Sore itu berlalu hangat. Di meja kayu dekat jendela, mereka berbagi cerita tentang tugas lapangan Antropologi Alya dan lika-liku kode skripsi Kevin."
            show alya blush at pos_right with dissolve
            a "Bub... makasih ya udah mau nyempetin waktu di tengah jadwal kamu yang padat. Kehadiran kamu aja udah bikin aku tenang."
            k "Makasih juga, Al, udah selalu sabar dan dukung aku terus."

            $ add_money(-COST_DATE)
            $ add_love(REWARD_DATE_LOVE)
            play sound sfx_cash
            $ show_toast("Date 1 Berhasil! • -Rp30.000  |  +30% Love Meter (Sekarang: [love]%)", "#fb7185")
            pause 0.9
            return True

        "Tolak dengan halus — Fokus aktivitas lain (-20% Love Meter)":
            $ date1_accepted = False
            play music bgm_drama fadein 1.0
            k "Maaf banget, Al... aku harus kejar target dulu hari ini. Kalau sampai telat lagi, aku takut semuanya berantakan."
            play sound sfx_notif
            k "“Maaf ya Al, sore ini aku belum bisa ketemu. Aku masih banyak tanggungan yang harus dikejar...”"
            pause 0.6
            play sound sfx_notif
            show alya sad at pos_right with dissolve
            a "“...Oh, gitu ya Bub. Ya udah nggak apa-apa, semangat ya. Aku cuma kangen aja padahal.”"
            hide alya with dissolve
            "Melihat balasan singkat itu membuat dada Kevin sedikit sesak. Namun, waktu tidak berhenti berjalan."

            $ add_love(PENALTY_DATE_LOVE)
            $ show_toast("Ajakan Date Ditolak • -20% Love Meter (Sekarang: [love]%)", "#f87171")
            pause 0.9
            return False


## =============================================================================
## DAY 3 — MORNING EVENT: TEKANAN BIMBINGAN & REVISI
## =============================================================================

label event_day3_morning:
    play music bgm_campus fadein 1.0
    scene bg kampus with dissolve
    play sound sfx_door
    show dosen at pos_right with dissolve
    show kevin at pos_left with dissolve

    d "Selamat pagi, Kevin. Saya sudah meninjau jadwal sidang periode ini. Batas pengumpulan draf final tinggal hitungan hari."
    k "Siap, Pak. Saya sedang berupaya menyelesaikan seluruh revisinya minggu ini juga."

    if thesis >= 64:
        d "Progres kamu sejauh ini cukup menjanjikan. Jangan lengah, selesaikan sampai 100 persen sebelum Hari 7."
        k "Baik, Pak! Saya pastikan tuntas sebelum batas waktu."
    else:
        d "Saya perhatikan progresmu baru [thesis] persen. Kalau kamu tidak segera mengebut bimbingan dan revisi, saya khawatir kamu terpaksa lanjut ke semester 15."
        k "Jangan sampai, Pak... Saya akan prioritaskan skripsi mulai hari ini!"

    d "Ingat, Kevin. Kunci menyelesaikan skripsi adalah konsistensi. Atur waktumu antara kuliah, pekerjaan, dan kehidupan pribadimu."
    hide dosen with dissolve
    k "Oke... waktu tinggal beberapa hari lagi. Aku harus benar-benar memperhitungkan setiap slot waktu."
    return


## =============================================================================
## DAY 4 — SPECIAL HORROR EVENT (MALAM DI JALAN BOJONGSOANG)
## =============================================================================

label event_day4_horror:
    $ day4_horror_done = True
    stop music fadeout 1.2
    scene bg black with fade
    pause 0.5

    play music bgm_horror fadein 1.5
    scene bg jalan_malam_horror with dissolve
    show kevin at pos_center with dissolve

    "Jam sudah menunjukkan hampir pukul sebelas malam saat Kevin berjalan kaki pulang menuju kos."
    "Jalanan kecil di sudut Bojongsoang malam ini terasa jauh lebih sepi dari biasanya. Semua warung sudah tutup rapat, dan kabut tipis mulai turun di antara pepohonan pisang."

    play sound sfx_footstep
    k "Tumben banget jalan ini sepi begini... Lampu jalannya juga kedap-kedip lagi."

    "Angin malam tiba-tiba berembus dingin, membawa aroma bunga melati yang menyengat entah dari mana asalnya."
    play sound sfx_heartbeat
    k "Lho... bau wangi apa ini? Di sini kan nggak ada yang jual bunga..."

    play sound sfx_laugh
    h "Hihihihi... Hihihihihi..."

    k "S-siapa tuh?! Halo? Radit, jangan bercanda deh!"
    "Langkah Kevin terhenti. Tepat di bawah lampu jalan yang berkedip di depan sana, sesosok bayangan putih berdiri melayang beberapa sentimeter di atas aspal."

    play sound sfx_stinger
    scene bg jalan_malam_horror with flash_red
    show kuntilanak at ghost_float
    with horror_flash

    h "Mau... pulang ke mana, Mas...?"

    play sound sfx_heartbeat
    k "ASTAGHFIRULLAH!! KUNTILANAK!!"
    "Wajah pucat di balik rambut panjang yang kusut itu perlahan menoleh, menampakkan seringai dingin yang membuat darah Kevin seketika membeku."

    menu:
        "Jantung Kevin berdegup kencang!"

        "Lari sekuat tenaga menuju kos!":
            play sound sfx_footstep
            k "MAAF PERMISI NUMPANG LEWAT!!"
            "Kevin langsung memutar badan dan berlari sekencang mungkin tanpa menoleh ke belakang!"

        "Baca doa dan melangkah mundur cepat-cepat":
            play sound sfx_footstep
            k "Bismillah... Bismillah... Ya Allah lindungi hamba..."
            "Sambil merapal doa dengan suara gemetar, Kevin mempercepat langkahnya lalu berlari kencang menuju gang kos!"

    play sound sfx_laugh
    scene bg lorong_malam with dissolve
    play sound sfx_footstep
    "Napas Kevin tersengal-sengal saat ia menerobos masuk ke lorong kos yang gelap dan sunyi. Lampu indikator merah di dinding lorong menjadi satu-satunya penunjuk arah ke pintu kamarnya."

    play sound sfx_door
    scene bg kamar_malam with dissolve
    show kevin at pos_center with dissolve
    stop music fadeout 1.5
    play music bgm_night fadein 1.5

    "KLIK! Kevin mengunci pintu kamar rapat-rapat dan bersandar di baliknya sambil mengatur napas."
    k "Hah... hah... Gila... Bojongsoang malam-malam emang nggak bisa diremehkan..."
    k "Untung aku selamat sampai kamar. Mending langsung istirahat dan jangan keluar lewat tengah malam lagi..."
    pause 0.5
    return


## =============================================================================
## DAY 5 — EVENT DATE 2 DENGAN ALYA (SLOT 2)
## =============================================================================

label event_day5_date2:
    play music bgm_daily fadein 1.0
    scene bg kamar_siang with dissolve
    show kevin at pos_center with dissolve

    play sound sfx_notif
    hp "Pesan masuk dari Alya:"
    if date1_accepted:
        a "“Bub! Sore ini temenin aku ke toko bunga estetik baru di dekat Bojongsoang yuk, habis itu kita ngopi bareng! Aku pengen ngobrol sesuatu yang penting juga sama kamu.”"
    else:
        a "“Bub... kemarin kamu kan sibuk banget. Sore ini bisa nggak luangin waktu sebentar buat aku? Kita jalan ke toko bunga terus makan bareng yuk... aku beneran pengen ketemu.”"

    k "Ajakan date kedua dari Alya. Butuh Rp30.000 dan memakai Slot 2 sore ini."

    if not can_afford(COST_DATE):
        k "Dompetku cuma ada [format_rupiah(money)] sekarang... nggak cukup Rp30.000 buat date. Maaf banget, Al..."

    menu:
        "Bagaimana jawabanmu untuk Alya? (Uang saat ini: [format_rupiah(money)])"

        "Terima ajakan date Alya (-Rp30.000, +30% Love Meter)" if can_afford(COST_DATE):
            $ date2_accepted = True
            k "Aku nggak mau bikin dia nunggu. Hari ini waktunya buat Alya."
            play sound sfx_notif
            k "“Siap, Al! Aku berangkat sekarang ya, ketemu di depan toko bunga!”"

            play music bgm_romance fadein 1.2
            scene bg toko_bunga_depan with dissolve
            show kevin at pos_left with dissolve
            show alya happy at pos_right with dissolve

            a "Bub!! Lihat deh depannya lucu banget kan? Ayo masuk ke dalam!"

            scene bg toko_bunga_dalam with dissolve
            show kevin at pos_left with dissolve
            show alya happy at pos_right with dissolve

            "Aroma segar bunga mawar, baby's breath, dan matahari menyambut mereka begitu pintu kaca toko bunga terbuka."
            a "Aku suka banget warna bunga-bunga di sini, terutama yang putih sama peach... rasanya damai banget lihatnya."
            k "Catat nih, berarti kamu paling suka buket bunga warna putih dan peach ya."

            show alya blush at pos_right with dissolve
            a "Ih, kok dicatat segala sih, Bub? Emang mau ngasih aku bunga kapan?"
            k "Nanti, pas aku udah beresin semua perjuanganku di sini. Tungguin aku ya, Al."

            scene bg dating with dissolve
            show kevin at pos_left with dissolve
            show alya blush at pos_right with dissolve
            "Mereka menutup sore dengan secangkir teh hangat dan obrolan panjang tentang mimpi setelah lulus kuliah."
            a "Aku selalu percaya sama kamu, Bub. Apa pun yang terjadi di Hari ke-7 nanti, aku bangga sama usaha kamu."

            $ add_money(-COST_DATE)
            $ add_love(REWARD_DATE_LOVE)
            play sound sfx_cash
            $ show_toast("Date 2 Romantis! • -Rp30.000  |  +30% Love Meter (Sekarang: [love]%)", "#fb7185")
            pause 0.9
            return True

        "Tolak ajakan date Alya (-20% Love Meter)":
            $ date2_accepted = False
            play music bgm_drama fadein 1.0
            k "Waktu mepet banget menjelang Hari 7... maaf, Al."
            play sound sfx_notif
            k "“Maaf banget Al, aku belum bisa ketemu sore ini. Aku harus beresin target dulu.”"
            pause 0.6
            play sound sfx_notif
            show alya sad at pos_right with dissolve
            if not date1_accepted:
                a "“Dua kali berturut-turut, Bub... Aku ngerti kamu sibuk, tapi rasanya aku nggak lagi jadi prioritas di hidup kamu. Ya udah, terserah kamu aja.”"
            else:
                a "“Oh... ya udah deh Bub. Maaf ya kalau aku ganggu waktu kamu. Semangat terus.”"
            hide alya with dissolve
            "Layar ponsel meredup. Kevin menatap pesan terakhir itu dengan perasaan campur aduk."

            $ add_love(PENALTY_DATE_LOVE)
            $ show_toast("Ajakan Date Ditolak • -20% Love Meter (Sekarang: [love]%)", "#f87171")
            pause 0.9
            return False
