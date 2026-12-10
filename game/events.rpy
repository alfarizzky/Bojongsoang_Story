## Bojongsoang Story — Story & Special Events (Day 1 - Day 6)
## Synchronized with GDD v1.1, Master Notes, Script Day 1-3, and sprite outfits/expressions.
## Note: Alya consistently calls Kevin "Bub" per Master Notes & GDD rules.

## =============================================================================
## DAY 1 — SCENE 1-5 (PAGI: KAMAR KOS, CHAT DOSEN, CHAT ALYA, RADIT, TUTORIAL)
## =============================================================================

label event_day1_morning:
    # SCENE 1 — KAMAR KOS (PAGI, LAMPU BELUM MENYALA)
    play music bgm_daily fadein 1.0
    scene bg kamar_malam with dissolve
    show kevin kos at pos_center with dissolve

    "Kevin terbangun di kamar kos yang sederhana, dengan lampu kamar yang belum menyala."
    k "Ugh... udah pagi aja."
    show kevin kos kesel at pos_center with dissolve
    k "Semester 14, tapi skripsi masih belum kelar-kelar."

    scene bg belajar_siang with dissolve
    show kevin kos at pos_center with dissolve
    "Kevin menyalakan lampu dan melihat laptopnya yang masih menampilkan dokumen skripsi."
    k "Yah, mau nggak mau harus mulai dikerjain."

    # SCENE 2 — PESAN DOSEN PEMBIMBING
    play sound sfx_notif
    "Ponsel Kevin berbunyi. Ada pesan masuk dari dosen pembimbing."
    d_chat "Kevin, bagaimana perkembangan revisi skripsi kamu?"
    d_chat "Saya harap minggu ini sudah ada perkembangan yang signifikan. Jangan terus menunda."
    show kevin kos kesel at pos_center with dissolve
    k "Astaga, baru juga bangun."
    show kevin kos at pos_center with dissolve
    k_chat "Baik, Pak. Akan segera saya kerjakan."

    # SCENE 3 — CHAT ALYA
    scene bg kamar_siang with dissolve
    show kevin kos at pos_center with dissolve
    play sound sfx_notif
    "Kevin menerima pesan dari Alya."
    a_chat "Pagiii, Bub! Udah bangun belum?"
    k_chat "Udah. Kenapa?"
    a_chat "Wkwk, tumben pagi-pagi udah bangun."
    a_chat "Jangan lupa sarapan ya, Bub. Jangan cuma mikirin skripsi terus."
    k_chat "Iya, nanti aku cari makan."
    a_chat "Semangat yaaa, Bub. Aku percaya kamu bisa!"
    show kevin kos senyum at pos_center with dissolve
    k_chat "Makasih."
    "Kevin meletakkan ponselnya dan bersiap menjalani hari."

    # SCENE 4 — DEPAN KOS (BERTEMU RADIT)
    scene bg lorong_siang with dissolve
    play sound sfx_door
    show kevin kos at pos_left with dissolve
    show radit nyengir at pos_right with dissolve

    "Kevin keluar kamar dan bertemu Radit, tetangga kosnya yang sedang bernyanyi."
    r "WOOO... hidup mahasiswa!"
    show kevin kos kesel at pos_left with dissolve
    k "Berisik banget, Dit. Pagi-pagi udah konser aja."
    show radit ketawa at pos_right with dissolve
    r "Wkwkwk, biar hidup lu nggak suram-suram amat, Vin."
    show kevin kos at pos_left with dissolve
    k "Emang hidup gue kenapa?"
    show radit nyengir at pos_right with dissolve
    r "Semester 14, bro. Skripsi kapan kelar?"
    k "Iyee, ntar gue kelarin."
    show radit ketawa at pos_right with dissolve
    r "Wkwkwk, yaudah. Semangat, calon sarjana!"
    show kevin kos senyum at pos_left with dissolve
    k "Iye, iye."

    # SCENE 5 — TUTORIAL AKTIVITAS
    scene bg kamar_siang with dissolve
    show kevin kos at pos_center with dissolve
    "Sebagai mahasiswa semester 14 yang harus menyelesaikan skripsi (100%%), mengumpulkan minimal Rp400.000 untuk biaya kos dan sidang, serta menjaga hubungannya dengan Alya, Kevin harus mengatur waktunya dengan baik."
    "Setiap hari (Day 1–Day 6), Kevin memiliki dua slot aktivitas: Slot 1 (pagi hingga siang) dan Slot 2 (sore hingga malam). Aktivitas yang sama boleh dipilih kembali di kedua slot."
    "Warnet hanya tersedia di Slot 1 (-Rp30.000), sedangkan Karaoke hanya di Slot 2 (gratis, tetapi membuat Slot 1 besok hangus karena bangun kesiangan)."
    return


## =============================================================================
## DAY 1 — SCENE 8 (PENUTUP DAY 1: CHAT ALYA MALAM)
## =============================================================================

label event_day1_night:
    play music bgm_night fadein 1.2
    scene bg kamar_malam with dissolve
    show kevin kos at pos_center with dissolve
    play sound sfx_notif

    "Setelah menyelesaikan dua aktivitasnya, Kevin kembali ke kamar kos. Ia melihat ponselnya dan menemukan sebuah pesan dari Alya."
    a_chat "Bub, hari ini gimana? Capek?"
    k_chat "Lumayan. Biasa aja."
    a_chat "Jangan terlalu dipaksain ya, Bub. Istirahat yang cukup."
    k_chat "Iya. Kamu juga jangan tidur terlalu malam."
    a_chat "Hehe, iya. Good night, Bub!"
    show kevin kos senyum at pos_center with dissolve
    k_chat "Good night."

    show kevin kos at pos_center with dissolve
    "Kevin meletakkan ponselnya dan kembali melihat laptop yang masih berada di atas meja."
    k "Besok masih banyak yang harus gue kerjain."
    "Dengan segala tanggung jawab yang harus diselesaikan, Kevin akhirnya memejamkan matanya."
    return


## =============================================================================
## DAY 2 — SCENE 2 (CHAT ALYA PAGI: AJAKAN DATE PERTAMA)
## =============================================================================

label event_day2_invite:
    play music bgm_daily fadein 1.0
    scene bg kamar_siang with dissolve
    show kevin kos at pos_center with dissolve
    play sound sfx_notif

    "Ponsel Kevin berbunyi. Ada pesan masuk dari Alya."
    a_chat "Pagiii, Bub!"
    k_chat "Pagi."
    a_chat "Kamu hari ini sibuk nggak?"
    k_chat "Kenapa emangnya?"
    a_chat "Aku pengen ngajak kamu keluar, Bub."
    k_chat "Ke mana?"
    a_chat "Makan bareng aja. Udah lama banget kita nggak punya waktu berdua."
    a_chat "Kamu mau nggak?"

    if not can_afford(COST_DATE):
        show kevin kos kesel at pos_center with dissolve
        k "Aduh... uangku sekarang cuma [format_rupiah(money)], belum cukup Rp30.000 buat biaya date..."

    menu:
        "Bagaimana jawabanmu untuk ajakan Date Alya? (Uang saat ini: [format_rupiah(money)])"

        "Menerima ajakan Alya (-Rp30.000 saat Date di Slot 2, +30% Love Meter)" if can_afford(COST_DATE):
            $ date1_accepted = True
            $ date_scheduled_today = True
            show kevin kos senyum at pos_center with dissolve
            k_chat "Boleh. Nanti sore ya?"
            play sound sfx_notif
            a_chat "Serius? Hehehe, oke, Bub!"
            a_chat "Kalau gitu nanti aku kabarin lagi."
            k_chat "Iya."

            $ add_love(REWARD_DATE_LOVE)
            $ show_toast("Ajakan Date 1 Diterima! • +30% Love Meter (Slot 2 untuk Date)", "#fb7185")
            pause 0.8
            return

        "Menolak ajakan Alya — Fokus aktivitas lain (-20% Love Meter)":
            $ date1_accepted = False
            $ date_scheduled_today = False
            play music bgm_drama fadein 0.8
            show kevin kos at pos_center with dissolve
            k_chat "Maaf ya, hari ini kayaknya aku masih ada kerjaan."
            play sound sfx_notif
            a_chat "Ohh, nggak apa-apa kok, Bub."
            a_chat "Semangat ya buat kerjaannya!"
            k_chat "Iya, makasih."

            $ add_love(PENALTY_DATE_LOVE)
            $ show_toast("Ajakan Date Ditolak • -20% Love Meter (Slot 2 tetap bebas)", "#f87171")
            pause 0.8
            return


## =============================================================================
## DAY 2 — SCENE 4 (DATE 1 BERSAMA ALYA DI SLOT 2)
## =============================================================================

label event_day2_date1:
    play music bgm_romance fadein 1.2
    scene bg dating with dissolve
    show kevin date at pos_left with dissolve
    show alya tawa at pos_right with dissolve

    "Sore itu Kevin bertemu Alya di sebuah kafe di sekitar Bojongsoang."
    a "Haloo, Bub!"
    show kevin date senyum at pos_left with dissolve
    k "Halo. Udah lama nunggu?"
    show alya senyum at pos_right with dissolve
    a "Enggak kok, aku baru sampai."
    show kevin date at pos_left with dissolve
    k "Mau pesan apa?"
    show alya at pos_right with dissolve
    a "Hmm... kayaknya aku mau pesan ini aja."

    "Mereka memesan makanan dan mulai mengobrol sambil menunggu pesanan datang."
    a "Ngomong-ngomong, skripsi kamu gimana, Bub?"
    k "Masih banyak revisi."
    show alya senyum at pos_right with dissolve
    a "Semangat ya, Bub. Aku tahu kamu pasti bisa."
    show kevin date senyum at pos_left with dissolve
    k "Iya, aku usahain."
    show alya at pos_right with dissolve
    a "Jangan lupa jaga kesehatan juga. Aku nggak mau kamu sampai sakit gara-gara terlalu sibuk."
    show kevin date teasing at pos_left with dissolve
    k "Iya, bawel."
    show alya tawa at pos_right with dissolve
    a "Hahaha! Aku kan cuma perhatian."

    show kevin date senyum at pos_left with dissolve
    show alya senyum at pos_right with dissolve
    "Sore itu mereka menghabiskan waktu bersama. Untuk sementara, Kevin bisa melupakan kesibukannya dan menikmati waktu bersama Alya."

    $ add_money(-COST_DATE)
    play sound sfx_cash
    $ show_toast("Date 1 Selesai! • Biaya -Rp30.000  (Love Meter: [love]%)", "#fb7185")
    pause 0.9
    return


## =============================================================================
## DAY 2 — SCENE 5 (PENUTUP DAY 2: CHAT ALYA MALAM)
## =============================================================================

label event_day2_night:
    play music bgm_night fadein 1.2
    scene bg kamar_malam with dissolve
    show kevin kos at pos_center with dissolve

    "Setelah menjalani aktivitasnya hari ini, Kevin kembali ke kamar kos dan merebahkan tubuhnya di atas kasur."
    play sound sfx_notif

    if date1_accepted:
        a_chat "Makasih ya, Bub, udah mau luangin waktu hari ini."
        k_chat "Iya, sama-sama."
        a_chat "Aku seneng bisa jalan sama kamu lagi."
        show kevin kos senyum at pos_center with dissolve
        k_chat "Hehe, aku juga."
        a_chat "Good night, Bub!"
        k_chat "Good night."
    else:
        a_chat "Jangan lupa istirahat ya, Bub."
        k_chat "Iya, kamu juga."
        a_chat "Semangat terus buat besok!"
        k_chat "Makasih."

    show kevin kos at pos_center with dissolve
    "Kevin meletakkan ponselnya di atas meja. Ia kembali melihat laptop dan berkas skripsi yang masih harus diselesaikan."
    k "Besok harus lebih produktif lagi."
    "Kevin akhirnya memejamkan matanya dan mengakhiri hari keduanya."
    return


## =============================================================================
## DAY 3 — SCENE 2-3 (CHAT DOSEN PEMBIMBING & CHAT ALYA PAGI)
## =============================================================================

label event_day3_morning:
    # SCENE 2 — PESAN DOSEN PEMBIMBING
    play music bgm_daily fadein 1.0
    scene bg belajar_siang with dissolve
    show kevin kos at pos_center with dissolve
    play sound sfx_notif

    "Notifikasi pesan masuk dari dosen pembimbing."
    d_chat "Kevin, bagaimana perkembangan revisi skripsi kamu?"
    d_chat "Kalau hari ini kamu ada waktu, silakan datang ke kampus. Saya ingin melihat perkembangan skripsi kamu secara langsung."
    k_chat "Baik, Pak. Terima kasih. Saya akan mengusahakan untuk datang."
    "Kevin kembali melihat laptopnya. Dia sadar bahwa skripsinya tidak bisa terus ditunda."

    # SCENE 3 — CHAT ALYA
    scene bg kamar_siang with dissolve
    show kevin kos at pos_center with dissolve
    play sound sfx_notif

    "Kevin menerima pesan dari Alya."
    a_chat "Pagi, Bub! Udah bangun belum?"
    k_chat "Udah."
    a_chat "Jangan lupa sarapan, ya, Bub. Kamu jangan sampai lupa makan gara-gara skripsi terus."
    k_chat "Iya, nanti aku makan."
    a_chat "Semangat ya, Bub! Aku yakin kamu bisa nyelesain semuanya."
    k_chat "Makasih."
    a_chat "Jangan terlalu dipaksain juga. Kalau capek, istirahat dulu."
    show kevin kos senyum at pos_center with dissolve
    "Kevin tersenyum kecil membaca pesan dari Alya. Setidaknya, masih ada seseorang yang selalu mengingatkannya untuk menjaga diri."
    return


## =============================================================================
## DAY 3 — SCENE 6 (PENUTUP DAY 3: CHAT ALYA MALAM)
## =============================================================================

label event_day3_night:
    play music bgm_night fadein 1.2
    scene bg kamar_malam with dissolve
    show kevin kos at pos_center with dissolve
    play sound sfx_notif

    "Kevin sedang berbaring di tempat tidur. Ponselnya berbunyi dan muncul pesan dari Alya."
    a_chat "Bub, hari ini gimana? Sibuk banget nggak?"
    k_chat "Lumayan. Banyak yang harus dikerjain."
    a_chat "Jangan lupa istirahat, ya, Bub. Kamu juga harus jaga kesehatan."
    k_chat "Iya, kamu juga."
    a_chat "Good night, Bub. Semangat terus buat besok!"
    show kevin kos senyum at pos_center with dissolve
    k_chat "Good night."

    show kevin kos at pos_center with dissolve
    "Kevin meletakkan ponselnya dan kembali memikirkan semua hal yang masih harus dia selesaikan."
    k "Masih banyak yang harus gue kejar. Semoga besok bisa lebih baik."
    "Layar perlahan meredup saat Kevin memejamkan matanya."
    return


## =============================================================================
## DAY 4 — PAGI (CHAT ALYA) & SPECIAL HORROR EVENT (MALAM DI JALAN BOJONGSOANG)
## =============================================================================

label event_day4_morning:
    play music bgm_daily fadein 1.0
    scene bg kamar_siang with dissolve
    show kevin kos at pos_center with dissolve
    play sound sfx_notif

    "Ponsel Kevin berbunyi di pagi Hari ke-4."
    a_chat "Pagi, Bub! Udah masuk pertengahan minggu nih, semangat terus ya!"
    k_chat "Pagi. Iya, ini lagi cek jadwal hari ini."
    a_chat "Jangan lupa makan siang nanti, Bub!"
    show kevin kos senyum at pos_center with dissolve
    k_chat "Siap, makasih."
    show kevin kos at pos_center with dissolve
    k "Progres skripsi sekarang [thesis] persen, tabungan [format_rupiah(money)]. Ayo atur langkah dengan cermat hari ini."
    return


label event_day4_horror:
    $ day4_horror_done = True
    stop music fadeout 1.2
    scene bg black with fade
    pause 0.5

    # Transisi khusus sesuai GDD v1.1 & Master Notes jika Aktivitas 2 dilakukan di kos
    if last_slot2_activity in ("skripsi", "karaoke"):
        scene bg kamar_malam with dissolve
        show kevin kos at pos_center with dissolve
        "Setelah menyelesaikan aktivitas di kos, perut Kevin terasa lapar. Ia pun memakai hoodie dan keluar sebentar membeli makan ke warung dekat gang."
        scene bg black with fade
        pause 0.3

    play music bgm_horror fadein 1.5
    scene bg jalan_malam_horror with dissolve
    show kevin at pos_center with dissolve

    "Jam sudah menunjukkan larut malam saat Kevin berjalan kaki pulang menuju kos."
    "Suasana jalanan kecil di sudut Bojongsoang malam ini terasa sangat sepi. Semua warung sudah tutup, hanya angin malam dan lampu jalan yang redup menemani langkahnya."

    play sound sfx_footstep
    k "Tumben banget jalanan sepi begini..."

    "Angin dingin tiba-tiba berembus dari belakang."
    play sound sfx_laugh
    h "Hihihihi... Hihihihihi..."

    show kevin kesel at pos_center with dissolve
    play sound sfx_heartbeat
    "Kevin mendengar suara tawa perempuan samar dari arah belakang. Ia langsung menoleh, tetapi jalanan di belakangnya kosong tak berpenghuni."
    k "S-siapa tuh?! ...Nggak ada siapa-siapa?"

    "Dengan perasaan tidak enak, Kevin mempercepat langkahnya ke depan."
    show kuntilanak at ghost_far
    "Dari kejauhan di bawah lampu jalan yang berkedip, Kevin melihat sesosok perempuan berambut panjang dan berpakaian putih berdiri diam menghadap ke arahnya."
    k "Eh... itu siapa malam-malam berdiri di tengah jalan?!"

    "Kevin menyipitkan mata, mencoba memastikan apa yang dilihatnya..."
    play sound sfx_stinger
    scene bg jalan_malam_horror with flash_red
    show kuntilanak at ghost_float
    with horror_flash
    show kevin kesel at pos_left with dissolve

    "Ketika Kevin berkedip, sosok itu mendadak sudah berada jauh lebih dekat—melayang beberapa sentimeter di atas aspal!"
    h "Mau... pulang ke mana, Mas...?"

    play sound sfx_heartbeat
    k "ASTAGHFIRULLAH!! KUNTILANAK!!"

    menu:
        "Kevin panik setengah mati!"

        "Langsung berlari sekuat tenaga menuju kos!":
            play sound sfx_footstep
            k "PERMISI MAAF NUMPANG LEWAT!!"
            "Kevin langsung memutar badan dan berlari sekencang mungkin tanpa berani menoleh lagi!"

        "Baca doa dan langsung lari menuju gang kos!":
            play sound sfx_footstep
            k "Bismillah... Bismillah... Ya Allah lindungi hamba..."
            "Dengan suara gemetar, Kevin langsung berlari kencang menuju gang kosan!"

    play sound sfx_laugh
    scene bg lorong_malam with dissolve
    show kevin kesel at pos_center with dissolve
    play sound sfx_footstep
    "Dengan napas terengah-engah, Kevin akhirnya sampai di depan kos. Ia sempat menoleh ke belakang—jalanan sudah kembali sepi dan sosok putih itu menghilang entah ke mana."

    play sound sfx_door
    scene bg kamar_malam with dissolve
    show kevin kos kaget at pos_center with dissolve
    stop music fadeout 1.5
    play music bgm_night fadein 1.5

    "KLIK! Kevin segera masuk ke kamar, mengunci pintu rapat-rapat, dan bersandar sambil mengatur napasnya."
    k "Hah... hah... Gila... Bojongsoang malam-malam emang nggak bisa diremehkan..."
    show kevin kos at pos_center with dissolve
    k "Untung gue selamat sampai kamar... Mending langsung tidur dan jangan keluar larut malam lagi."
    pause 0.5
    return


## =============================================================================
## DAY 5 — AJAKAN DATE 2 (PAGI), DATE 2 (SLOT 2), DAN PENUTUP MALAM
## =============================================================================

label event_day5_invite:
    play music bgm_daily fadein 1.0
    scene bg kamar_siang with dissolve
    show kevin kos at pos_center with dissolve

    k "Kejadian semalam masih bikin merinding kalau diingat... Tapi hari terus berjalan, tinggal dua hari lagi menuju Hari ke-7."

    play sound sfx_notif
    "Ponsel Kevin berbunyi. Ada pesan masuk dari Alya."
    if date1_accepted:
        a_chat "Pagi, Bub! Sore ini temenin aku ke toko bunga baru di dekat Bojongsoang yuk, habis itu kita nongkrong bareng! Aku pengen ngobrol sesuatu sama kamu."
    else:
        a_chat "Pagi, Bub... kemarin kan kamu lagi sibuk banget. Sore ini bisa nggak luangin waktu sebentar buat aku? Kita jalan ke toko bunga terus makan bareng yuk... aku beneran pengen ketemu."

    if not can_afford(COST_DATE):
        show kevin kos kesel at pos_center with dissolve
        k "Dompetku cuma ada [format_rupiah(money)] sekarang... nggak cukup Rp30.000 buat date. Maaf banget, Al..."

    menu:
        "Bagaimana jawabanmu untuk ajakan Date kedua Alya? (Uang saat ini: [format_rupiah(money)])"

        "Menerima ajakan Alya (-Rp30.000 saat Date di Slot 2, +30% Love Meter)" if can_afford(COST_DATE):
            $ date2_accepted = True
            $ date_scheduled_today = True
            show kevin kos senyum at pos_center with dissolve
            k_chat "Boleh, Al. Sore ini ketemu di depan toko bunga ya."
            play sound sfx_notif
            a_chat "Yeyyy!! Makasih ya, Bub! Sampai ketemu nanti sore!"

            $ add_love(REWARD_DATE_LOVE)
            $ show_toast("Ajakan Date 2 Diterima! • +30% Love Meter (Slot 2 untuk Date)", "#fb7185")
            pause 0.8
            return

        "Menolak ajakan Alya — Fokus aktivitas lain (-20% Love Meter)":
            $ date2_accepted = False
            $ date_scheduled_today = False
            play music bgm_drama fadein 0.8
            show kevin kos at pos_center with dissolve
            k_chat "Maaf banget, Al. Sore ini aku masih belum bisa ketemu, harus beresin target dulu."
            play sound sfx_notif
            if not date1_accepted:
                a_chat "Dua kali berturut-turut ya, Bub... Aku ngerti kamu sibuk, tapi rasanya aku udah nggak jadi prioritas kamu. Ya udah, terserah kamu aja."
            else:
                a_chat "Oh... ya udah deh, Bub. Maaf ya kalau aku ganggu waktu kamu. Semangat terus."

            "Layar ponsel meredup. Kevin menatap pesan terakhir itu dengan perasaan campur aduk."
            $ add_love(PENALTY_DATE_LOVE)
            $ show_toast("Ajakan Date 2 Ditolak • -20% Love Meter (Slot 2 tetap bebas)", "#f87171")
            pause 0.8
            return


label event_day5_date2:
    play music bgm_romance fadein 1.2
    scene bg toko_bunga_depan with dissolve
    show kevin date at pos_left with dissolve
    show alya tawa at pos_right with dissolve

    a "Bub!! Lihat deh depannya lucu banget kan? Ayo masuk ke dalam!"
    show kevin date senyum at pos_left with dissolve
    k "Iya, tempatnya rapi banget. Ayo masuk."

    scene bg toko_bunga_dalam with dissolve
    show kevin date at pos_left with dissolve
    show alya senyum at pos_right with dissolve

    "Aroma segar bunga mawar, baby's breath, dan matahari menyambut mereka begitu pintu kaca toko bunga terbuka."
    a "Aku suka banget warna bunga-bunga di sini, terutama yang putih sama peach... rasanya damai banget lihatnya."
    show kevin date teasing at pos_left with dissolve
    k "Catat nih, berarti kamu paling suka buket bunga warna putih dan peach ya."

    show alya tawa at pos_right with dissolve
    a "Ih, kok dicatat segala sih, Bub? Emang mau ngasih aku bunga kapan?"
    show kevin date senyum at pos_left with dissolve
    k "Nanti, pas aku udah beresin semua perjuanganku di sini. Tungguin aku ya, Al."

    scene bg dating with dissolve
    show kevin date senyum at pos_left with dissolve
    show alya senyum at pos_right with dissolve
    "Mereka menutup sore dengan secangkir teh hangat dan obrolan panjang tentang mimpi setelah lulus kuliah."
    a "Aku selalu percaya sama kamu, Bub. Apa pun yang terjadi di Hari ke-7 nanti, aku bangga sama usaha kamu."

    $ add_money(-COST_DATE)
    play sound sfx_cash
    $ show_toast("Date 2 Selesai! • Biaya -Rp30.000  (Love Meter: [love]%)", "#fb7185")
    pause 0.9
    return


label event_day5_night:
    play music bgm_night fadein 1.2
    scene bg kamar_malam with dissolve
    show kevin kos at pos_center with dissolve

    if date2_accepted:
        play sound sfx_notif
        a_chat "Makasih buat sore ini ya, Bub! Aku seneng banget bisa jalan bareng kamu ke toko bunga tadi."
        show kevin kos senyum at pos_center with dissolve
        k_chat "Sama-sama, Al. Besok hari terakhir sebelum penentuan, aku bakal maksimalin semuanya."
        a_chat "Semangat, Bub! Good night!"
        k_chat "Good night."
    else:
        "Kamar kos terasa lebih sunyi dari biasanya malam ini. Tidak ada pesan baru di layar ponsel Kevin."
        k "Tinggal besok hari terakhir aktivitas. Aku harus benar-benar memaksimalkan waktu yang tersisa."
    return


## =============================================================================
## DAY 6 — HARI TERAKHIR AKTIVITAS (PAGI & MALAM)
## =============================================================================

label event_day6_morning:
    play music bgm_daily fadein 1.0
    scene bg kamar_siang with dissolve
    show kevin kos at pos_center with dissolve
    k "Hari ke-6—hari terakhir untuk menyiapkan segalanya sebelum besok menghadapi Hari ke-7!"
    k "Status saat ini: Uang [format_rupiah(money)] (target Rp400.000), Skripsi [thesis]%% (target 100%%), dan Love Meter [love]%%."
    k "Tidak boleh ada langkah yang sia-sia hari ini."
    return


label event_day6_night:
    play music bgm_night fadein 1.2
    scene bg kamar_malam with dissolve
    show kevin kos at pos_center with dissolve
    "Hari ke-6 resmi berakhir. Kevin menatap layar laptop dan catatan keuangannya dengan napas panjang."
    k "Semuanya sudah gue usahakan selama enam hari ini. Besok... Hari ke-7 akan menentukan akhir perjalanan semester 14 gue."
    "Kevin mematikan lampu kamar dan mencoba beristirahat menjelang hari penentuan."
    return
