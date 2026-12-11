## Bojongsoang Story — Story & Special Events (Day 1 - Day 6)
## Synchronized with GDD v1.1, Master Notes, Script Day 1-6, and all new outfits/props.
## Note: Alya consistently calls Kevin "Bub" per GDD & Master Notes rules.

## =============================================================================
## DAY 1 — SCENE 1-5 (PAGI: KAMAR KOS, CHAT DOSEN, CHAT ALYA, RADIT, TUTORIAL)
## =============================================================================

label event_day1_morning:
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
## DAY 3 — SCENE 2-3 & PENUTUP MALAM
## =============================================================================

label event_day3_morning:
    play music bgm_daily fadein 1.0
    scene bg belajar_siang with dissolve
    show kevin kos at pos_center with dissolve
    play sound sfx_notif

    "Notifikasi pesan masuk dari dosen pembimbing."
    d_chat "Kevin, bagaimana perkembangan revisi skripsi kamu?"
    d_chat "Kalau hari ini kamu ada waktu, silakan datang ke kampus. Saya ingin melihat perkembangan skripsi kamu secara langsung."
    k_chat "Baik, Pak. Terima kasih. Saya akan mengusahakan untuk datang."
    "Kevin kembali melihat laptopnya. Dia sadar bahwa skripsinya tidak bisa terus ditunda."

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
## DAY 4 — SCENE 2 (CHAT ALYA PAGI) & SCENE 5-7 (SPECIAL HORROR EVENT)
## =============================================================================

label event_day4_morning:
    play music bgm_daily fadein 1.0
    scene bg kamar_siang with dissolve
    show kevin kos at pos_center with dissolve
    play sound sfx_notif

    "Ponsel Kevin berbunyi. Ada pesan masuk dari Alya."
    a_chat "Pagi, Bub! Udah bangun belum?"
    k_chat "Udah."
    a_chat "Tumben jawabnya singkat banget wkwk."
    k_chat "Emang kenapa?"
    a_chat "Nggak kenapa-kenapa. Cuma mau ngingetin jangan lupa sarapan."
    a_chat "Terus jangan terlalu dipaksain juga ya, Bub. Pelan-pelan aja, yang penting kelar."
    k_chat "Iya, iya. Kamu juga jangan lupa makan."
    a_chat "Siap, Bub! Semangat buat hari ini yaa."
    show kevin kos senyum at pos_center with dissolve
    k_chat "Makasih."
    "Setelah membaca pesan dari Alya, Kevin meletakkan ponselnya dan bersiap menjalani hari keempatnya."
    return


label event_day4_horror:
    $ day4_horror_done = True
    stop music fadeout 1.0
    scene bg black with fade
    pause 0.35

    # Transisi otomatis sesuai Script Day 4 Scene 5
    if last_slot2_activity in ("skripsi", "karaoke"):
        scene bg kamar_malam with dissolve
        show kevin kos at pos_center with dissolve
        "Karena perutnya mulai lapar setelah aktivitas malam itu, Kevin keluar sebentar berjalan kaki membeli makan di warung dekat gang. Usai membeli makan, ia berjalan pulang menyusuri jalanan sepi menuju kos."
        scene bg black with fade
        pause 0.3
    else:
        "Setelah menyelesaikan pekerjaannya malam itu, Kevin berjalan kaki menyusuri jalanan sepi Bojongsoang untuk pulang menuju kos."

    # SCENE 5 — PULANG MALAM DI JALANAN
    play music bgm_night fadein 1.2
    scene bg jalan_malam_horror with dissolve
    show kevin at pos_center with dissolve

    "Malam sudah semakin larut. Jalanan sekitar Bojongsoang yang biasanya ramai kini terasa lengang dan gelap. Lampu jalan hanya menyala redup di beberapa titik."
    "Kevin berjalan sendirian sambil sesekali melihat layar ponselnya."
    k "Sepi banget malam ini... besok masih harus lanjut revisi lagi."

    play sound sfx_laugh
    "Tiba-tiba terdengar suara tawa perempuan yang lirih dari arah belakang."
    show kevin kesel at pos_center with dissolve
    k "..."
    "Langkah Kevin terhenti seketika."
    k "Siapa itu?"
    "Kevin menoleh ke belakang. Jalanan kosong. Tidak ada satu pun orang yang lewat."
    show kevin at pos_center with dissolve
    k "Perasaan gue aja kali. Udah malem, capek."

    play sound sfx_footstep
    "Kevin mempercepat langkahnya. Namun baru beberapa langkah, suara angin terasa makin dingin."
    play sound sfx_laugh
    "Suara tawa itu terdengar lagi—kali ini lebih jelas dan lebih dekat dari sebelumnya."
    show kevin kesel at pos_center with dissolve
    k "Hah?!"

    play music bgm_horror fadein 1.0
    show kuntilanak at ghost_far
    "Kevin perlahan menoleh ke depan dan menyipitkan matanya ke arah bawah lampu jalan yang berkedip redup."
    "Di kejauhan, tepat di bawah tiang lampu jalan, terlihat sosok perempuan berdiri diam menghadap ke arahnya. Rambutnya panjang terurai menutupi sebagian wajahnya, mengenakan pakaian putih panjang yang tampak lusuh."
    "Sosok itu sama sekali tidak bergerak."
    k "..."
    k "Mbak...?"
    play sound sfx_heartbeat
    "Tidak ada jawaban. Hanya suara angin malam dan detak jantung Kevin yang mulai berpacu kencang."
    k "Oke... nggak lucu. Mending gue langsung lewat."
    "Kevin menunduk dan berusaha terus berjalan, mencoba meyakinkan dirinya bahwa itu hanya orang biasa."

    play sound sfx_footstep
    "Beberapa detik kemudian, Kevin memberanikan diri mengangkat kepala dan melihat sekali lagi."
    play sound sfx_stinger
    scene bg jalan_malam_horror with flash_red
    show kuntilanak at ghost_float
    with horror_flash
    show kevin kesel at pos_left with dissolve

    "Sosok kuntilanak itu kini sudah berdiri jauh lebih dekat tepat di hadapannya—tanpa pernah terdengar melangkah sedikit pun."
    k "ANJING!!"

    play sound sfx_footstep
    "Kevin langsung berbalik dan berlari sekuat tenaga menuju arah kosnya."
    "Kevin tidak lagi memikirkan apa pun selain mencapai gerbang kos secepat mungkin."
    k "Sial! Sial! Sial! Jangan noleh, jangan noleh!"
    "Kevin terus berlari menembus jalanan gelap tanpa berani menoleh ke belakang."

    # SCENE 6 — DEPAN KOS (MALAM)
    scene bg black with fade
    scene bg lorong_malam with dissolve
    show kevin kesel at pos_center with dissolve
    play sound sfx_heartbeat

    "Kevin akhirnya sampai di depan kosnya. Ia berhenti sejenak dengan napas terengah-engah."
    k "Hah... hah..."
    k "Apa-apaan tadi..."
    "Dengan ragu, Kevin perlahan menoleh ke arah jalanan gelap yang baru saja ia lewati."
    "Jalanan tampak benar-benar kosong. Tidak ada siapa pun di sana. Sosok berpakaian putih itu telah menghilang begitu saja."
    k "Gue... nggak mungkin salah lihat, kan?"
    "Tanpa berpikir panjang, Kevin langsung bergegas masuk ke dalam kos."

    # SCENE 7 — PENUTUP DAY 4 (KAMAR KOS LARUT MALAM)
    scene bg black with fade
    play sound sfx_door
    scene bg kamar_malam with dissolve
    show kevin kos kaget at pos_center with dissolve
    stop music fadeout 1.2
    play music bgm_night fadein 1.2

    "Kevin masuk ke kamar, langsung mengunci pintu, dan duduk di tepi kasur sambil mengatur napas."
    "Jantungnya masih berdetak cepat. Ia mencoba menenangkan dirinya sendiri."
    show kevin kos at pos_center with dissolve
    k "Capek banget kayaknya gue."
    k "Mungkin cuma halusinasi gara-gara kurang tidur."

    play sound sfx_notif
    "Ponsel Kevin berbunyi. Ada pesan masuk dari Alya."
    a_chat "Bub, udah pulang?"
    a_chat "Jangan tidur terlalu malam ya."
    k_chat "Udah."
    a_chat "Okeee. Istirahat yang cukup ya, Bub."
    a_chat "Good night!"
    show kevin kos senyum at pos_center with dissolve
    k_chat "Good night."

    show kevin kos at pos_center with dissolve
    "Kevin meletakkan ponselnya di atas meja. Ia berusaha memejamkan mata, tetapi bayangan sosok di jalanan tadi masih terus terlintas di kepalanya."
    scene bg black with fade
    play sound sfx_laugh
    pause 0.35
    play sound sfx_stinger
    "Malam keempat berakhir dengan cara yang tak pernah ia duga. Namun, Kevin tahu besok ia tetap harus bangkit dan melanjutkan perjuangannya."
    return


## =============================================================================
## DAY 5 — SCENE 2 (AJAKAN DATE 2), SCENE 4 (DATE TOKO BUNGA), SCENE 5 (MALAM)
## =============================================================================

label event_day5_invite:
    play music bgm_daily fadein 1.0
    scene bg kamar_siang with dissolve
    show kevin kos at pos_center with dissolve
    play sound sfx_notif

    "Ponsel Kevin berbunyi. Ada pesan masuk dari Alya."
    a_chat "Pagi, Bub! Semalam tidurnya nyenyak nggak?"
    k_chat "Lumayan."
    a_chat "Syukurlah. Oh iya, Bub, hari ini aku ada kerjaan sampai sore."
    a_chat "Nanti habis aku pulang kerja, temenin aku jalan ke toko bunga yuk?"
    k_chat "Ke toko bunga? Buat apa?"
    a_chat "Lagi pengen lihat-lihat bunga aja, sekalian refreshing berdua. Kamu mau nggak, Bub?"

    if not can_afford(COST_DATE):
        show kevin kos kesel at pos_center with dissolve
        k "Dompetku cuma ada [format_rupiah(money)] sekarang... nggak cukup Rp30.000 buat date. Maaf banget, Al..."

    menu:
        "Bagaimana jawabanmu untuk ajakan Date kedua Alya? (Uang saat ini: [format_rupiah(money)])"

        "Menerima ajakan Alya (-Rp30.000 saat Date di Slot 2, +30% Love Meter)" if can_afford(COST_DATE):
            $ date2_accepted = True
            $ date_scheduled_today = True
            show kevin kos senyum at pos_center with dissolve
            k_chat "Boleh. Nanti sore kabarin aja kalau udah beres kerja."
            play sound sfx_notif
            a_chat "Yeyyy! Makasih ya, Bub!"
            a_chat "Nanti aku langsung nyusul dari tempat kerja, jadi maaf ya kalau masih pakai baju kerja hehehe."
            k_chat "Iya, santai aja."

            $ add_love(REWARD_DATE_LOVE)
            $ show_toast("Ajakan Date 2 Diterima! • +30% Love Meter (Slot 2 untuk Date)", "#fb7185")
            pause 0.8
            return

        "Menolak ajakan Alya — Fokus aktivitas lain (-20% Love Meter)":
            $ date2_accepted = False
            $ date_scheduled_today = False
            play music bgm_drama fadein 0.8
            show kevin kos at pos_center with dissolve
            k_chat "Maaf ya, hari ini aku masih harus ngejar urusan lain. Waktunya udah mepet banget."
            play sound sfx_notif
            a_chat "Oh... gitu ya."
            a_chat "Yaudah deh, nggak apa-apa. Semangat ya."
            k_chat "Iya, maaf ya."

            $ add_love(PENALTY_DATE_LOVE)
            $ show_toast("Ajakan Date 2 Ditolak • -20% Love Meter (Slot 2 tetap bebas)", "#f87171")
            pause 0.8
            return


label event_day5_date2:
    scene bg black with fade
    play music bgm_dating2 fadein 1.2
    scene bg toko_bunga_depan with dissolve
    show kevin bunga at pos_left with dissolve
    show alya kerja senyum at pos_right with dissolve

    "Sore itu Kevin menunggu di depan sebuah toko bunga yang hangat dan harum di sekitar Bojongsoang. Tak lama kemudian, Alya datang tergesa-gesa masih mengenakan pakaian kerjanya."
    a "Haloo, Bub! Maaf ya aku agak telat, tadi baru banget selesai kerja langsung ke sini."
    show kevin bunga senyum at pos_left with dissolve
    k "Nggak apa-apa. Kamu kelihatan capek banget."
    show alya kerja at pos_right with dissolve
    a "Hehe, lumayan sih. Tapi begitu lihat kamu sama bunga-bunga di sini langsung seger lagi kok!"

    scene bg toko_bunga_dalam with dissolve
    show kevin bunga at pos_left with dissolve
    show alya kerja senyum at pos_right with dissolve
    "Mereka berdua masuk dan berjalan perlahan menyusuri deretan bunga warna-warni yang tersusun rapi di dalam toko."
    a "Lucu-lucu banget nggak sih bunganya, Bub? Kalau lagi capek, lihat bunga tuh rasanya tenang aja."
    show kevin bunga senyum at pos_left with dissolve
    k "Iya, lumayan adem di sini."

    show alya kerja at pos_right with dissolve
    a "Eh iya, dari tadi aku perhatiin kamu agak melamun. Kenapa, Bub? Skripsi lagi bikin pusing?"
    show kevin bunga at pos_left with dissolve
    k "Bukan cuma skripsi sih... semalam pas pulang malam, gue—eh, aku kayak lihat sosok aneh di jalanan dekat kos."
    show alya kerja shock at pos_right with dissolve
    a "Hah?! Seriusan, Bub?! Kamu nggak kenapa-kenapa, kan?"
    k "Aman kok. Langsung lari balik ke kos. Mungkin juga cuma efek capek."
    show alya kerja at pos_right with dissolve
    a "Tetep aja serem! Lain kali jangan pulang terlalu malam sendirian ya, Bub. Kalau ada apa-apa kabarin aku."

    show kevin bunga nyengir at pos_left with dissolve
    k "Iya, bawel. Nih, kamu mau bunga yang mana? Biar aku beliin."
    show alya kerja shock at pos_right with dissolve
    a "Eh, beneran? Nggak usah yang mahal-mahal, Bub, yang kecil ini aja udah cantik banget."

    show prop bunga_alya at pos_prop_center
    play sound sfx_cash
    "Kevin membayar seikat bunga sederhana untuk Alya. Alya menerimanya sambil tersenyum lebar."
    show alya kerja senyum at pos_right with dissolve
    a "Makasih banyak ya, Bub. Aku suka banget. Makasih juga udah selalu nyempetin waktu buat aku walau kamu lagi sibuk banget."
    hide prop bunga_alya with dissolve

    show kevin bunga senyum at pos_left with dissolve
    k "Iya, sama-sama. Maaf juga kalau selama ini aku sering cuek."
    a "Nggak apa-apa, Bub. Aku tahu kamu lagi berjuang keras. Aku bakal terus dukung kamu sampai selesai."
    "Sore itu terasa jauh lebih hangat dari biasanya. Di tengah tekanan semester akhir dan kejadian mencekam semalam, kehadiran Alya membuat Kevin merasa tidak sendirian."

    $ add_money(-COST_DATE)
    $ show_toast("Date 2 Selesai! • Biaya -Rp30.000  (Love Meter: [love]%)", "#fb7185")
    pause 0.9
    return


label event_day5_night:
    scene bg black with fade
    play music bgm_night fadein 1.2
    scene bg kamar_malam with dissolve
    show kevin kos at pos_center with dissolve

    "Malam hari, Kevin kembali ke kamar kosnya dan merebahkan diri di kasur."

    if date2_accepted:
        play sound sfx_notif
        a_chat "Bub, makasih banget ya buat hari ini. Bunganya udah aku taruh di meja kamar."
        show kevin kos senyum at pos_center with dissolve
        k_chat "Iya, sama-sama. Istirahat ya, kamu tadi habis kerja."
        a_chat "Siap, Bub! Semangat buat besok, bentar lagi semuanya beres. Good night, Bub!"
        k_chat "Good night."
    elif love >= TARGET_LOVE_GOOD:
        play sound sfx_notif
        a_chat "Jangan lupa istirahat ya, Bub. Semoga besok semua urusan kamu lancar."
        k_chat "Iya, makasih. Maaf soal hari ini."
        a_chat "Iya, nggak apa-apa. Good night, Bub."
        k_chat "Good night."
    else:
        "Kevin sempat melirik layar ponselnya yang tetap sunyi. Tidak ada pesan masuk dari Alya malam itu. Tanpa perlu ada kata-kata lagi, Kevin bisa merasakan jarak di antara mereka semakin melebar."

    show kevin kos at pos_center with dissolve
    "Kevin menatap kalender dan laptop di atas mejanya. Besok adalah hari keenam—kesempatan terakhirnya sebelum batas waktu semester 14 benar-benar tiba."
    k "Tinggal besok... nggak boleh ada yang meleset lagi."
    "Kevin memejamkan matanya, menutup hari kelima dengan penuh tekad."
    return


## =============================================================================
## DAY 6 — SCENE 2-3 (PESAN DOSEN & CHAT ALYA KONDISIONAL) & SCENE 6 (PENUTUP)
## =============================================================================

label event_day6_morning:
    play music bgm_daily fadein 1.0
    scene bg belajar_siang with dissolve
    show kevin kos at pos_center with dissolve
    play sound sfx_notif

    "Ponsel Kevin berbunyi. Ada pesan penting dari dosen pembimbing."
    d_chat "Kevin, saya ingatkan sekali lagi. Besok adalah batas akhir pengumpulan final skripsi untuk mahasiswa semester 14."
    d_chat "Tidak ada perpanjangan waktu lagi. Pastikan seluruh revisi kamu sudah selesai 100%% hari ini."
    k_chat "Baik, Pak. Akan saya pastikan semuanya selesai hari ini."
    "Kevin menatap layar ponselnya cukup lama. Pesan itu menjadi penegas bahwa pilihan aktivitasnya hari ini akan menentukan masa depannya."

    # SCENE 3 — CHAT ALYA (KONDISIONAL)
    scene bg kamar_siang with dissolve
    show kevin kos at pos_center with dissolve

    if love >= TARGET_LOVE_GOOD:
        play sound sfx_notif
        "Tak lama kemudian, masuk pesan penyemangat dari Alya."
        a_chat "Pagi, Bub! Hari ini hari terakhir kamu ngejar semuanya, kan?"
        k_chat "Iya, doain aja biar lancar."
        a_chat "Pasti aku doain terus kok, Bub! Jangan lupa makan, semangat buat hari terakhir ini ya!"
        show kevin kos senyum at pos_center with dissolve
        k_chat "Makasih banyak ya."
        "Kevin menghela napas lega. Dukungan sederhana dari Alya membuatnya sedikit lebih tenang menghadapi hari penentuan ini."
    else:
        "Kevin sempat menunggu sejenak, tetapi layar ponselnya tetap hening. Tidak ada pesan masuk dari Alya pagi itu. Ia akhirnya meletakkan ponselnya dan memilih fokus pada apa yang masih tersisa hari ini."
    return


label event_day6_night:
    scene bg black with fade
    play music bgm_night fadein 1.2
    scene bg kamar_malam with dissolve
    show kevin kos at pos_center with dissolve

    "Malam keenam akhirnya tiba. Kevin duduk diam di tepi kasur, menatap laptop di atas meja belajarnya, dompetnya, dan ponsel di genggamannya."
    k "Enam hari akhirnya lewat juga."
    k "Semua yang udah gue pilih selama seminggu ini... hasilnya bakal kebuka sebentar lagi."
    "Kevin menarik napas panjang, mematikan lampu kamar, dan memejamkan matanya. Esok hari adalah titik balik dari seluruh perjuangannya di Bojongsoang."
    return
