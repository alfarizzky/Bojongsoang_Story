using System.Collections;

namespace BojongsoangStory
{
    public partial class VNStoryRunner
    {
        private IEnumerator RunActivity(ActivityType activity)
        {
            if (state.currentSlot == 2)
            {
                state.lastSlot2Activity = activity.ToString().ToLowerInvariant();
            }

            switch (activity)
            {
                case ActivityType.Skripsi:
                    yield return ActivitySkripsi();
                    break;
                case ActivityType.Kurir:
                    yield return ActivityKurir();
                    break;
                case ActivityType.Barista:
                    yield return ActivityBarista();
                    break;
                case ActivityType.Warnet:
                    yield return ActivityWarnet();
                    break;
                case ActivityType.Karaoke:
                    yield return ActivityKaraoke();
                    break;
            }
        }

        // =====================================================================
        // 1. PROGRES SKRIPSI (+18%, MAX 100%)
        // =====================================================================

        private IEnumerator ActivitySkripsi()
        {
            state.thesisCount++;
            Bgm("campus", 1.0f);

            if (state.thesis >= 100)
            {
                Scene(state.currentSlot == 1 ? "belajar_siang" : "belajar_malam");
                Show("kevin_kos", StageSlot.Center, CharacterId.Kevin);
                Sfx("typing");
                yield return Narrate("Kevin memeriksa kembali seluruh halaman draf skripsinya yang sudah selesai seratus persen.");
                Show("kevin_kos_senyum", StageSlot.Center, CharacterId.Kevin);
                yield return Say(CharacterId.Kevin, "Margin aman, sitasi rapi, slide presentasi juga sudah siap. Tinggal fokus jaga hal lain sebelum Hari ke-7.");
                Toast("Skripsi sudah 100% — Siap Sidang!", VNTheme.AccentEmerald);
                yield return Wait(0.6f);
                yield break;
            }

            // DAY 3 SLOT 1 — Bimbingan Skripsi khusus sesuai Script Day 3
            if (state.day == 3 && state.currentSlot == 1)
            {
                Scene("kampus");
                Sfx("door");
                Show("dosen", StageSlot.Right, CharacterId.Dosen);
                Show("kevin_skripsi_fokus", StageSlot.Left, CharacterId.Kevin);

                yield return Narrate("Kevin tiba di kampus dan menuju ruangan dosen pembimbingnya.");
                yield return Say(CharacterId.Kevin, "Permisi, Pak. Saya Kevin.");
                yield return Say(CharacterId.Dosen, "Oh, Kevin. Silakan masuk.");
                yield return Narrate("Kevin duduk dan membuka laptopnya untuk menunjukkan perkembangan skripsi.");
                Show("dosen_kesel", StageSlot.Right, CharacterId.Dosen);
                yield return Say(CharacterId.Dosen, "Saya sudah melihat perkembangan skripsi kamu sebelumnya. Tapi masih ada beberapa bagian yang perlu diperbaiki.");
                yield return Say(CharacterId.Kevin, "Bagian mana saja, Pak?");
                yield return Say(CharacterId.Dosen, "Terutama bagian metodologi penelitian. Kamu harus bisa menjelaskan alasan memilih metode tersebut. Jangan hanya menuliskan langkah-langkahnya.");
                yield return Say(CharacterId.Kevin, "Baik, Pak. Nanti saya perbaiki.");
                Show("dosen", StageSlot.Right, CharacterId.Dosen);
                yield return Say(CharacterId.Dosen, "Perhatikan juga bagian analisisnya. Pastikan semuanya sesuai dengan tujuan penelitian kamu.");
                Show("kevin_skripsi", StageSlot.Left, CharacterId.Kevin);
                yield return Say(CharacterId.Kevin, "Baik, Pak. Terima kasih atas masukannya.");
                yield return Narrate("Setelah bimbingan selesai, Kevin mencatat semua masukan dari dosen pembimbingnya. Setidaknya, sekarang dia tahu bagian mana yang harus diperbaiki.");
            }
            // DAY 3 SLOT 2 — Mengerjakan Revisi Skripsi sesuai Script Day 3
            else if (state.day == 3 && state.currentSlot == 2)
            {
                Scene("belajar_malam");
                Show("kevin_kos", StageSlot.Center, CharacterId.Kevin);
                yield return Narrate("Di kamar kos, Kevin membuka laptopnya dan mulai mengerjakan revisi berdasarkan catatan dari dosen pembimbingnya.");
                yield return Say(CharacterId.Kevin, "Metodologi... bagian ini memang harus gue perjelas lagi.");
                Sfx("typing");
                yield return Narrate("Kevin mulai mengetik dan memperbaiki beberapa bagian skripsinya.");
                yield return Say(CharacterId.Kevin, "Alasan pemilihan metode penelitian... harus dijelasin lebih detail.");
                yield return Narrate("Waktu berlalu tanpa terasa. Kevin terus memperbaiki skripsinya hingga beberapa bagian berhasil diselesaikan.");
                Show("kevin_kos_senyum", StageSlot.Center, CharacterId.Kevin);
                yield return Say(CharacterId.Kevin, "Setidaknya ada yang selesai hari ini.");
            }
            // DAY 1 — Script Day 1
            else if (state.day == 1)
            {
                if (state.currentSlot == 1)
                {
                    Scene("belajar_siang");
                    Show("kevin_kos", StageSlot.Center, CharacterId.Kevin);
                    Sfx("typing");
                    yield return Narrate("Kevin membuka laptop dan mulai mengerjakan revisi skripsinya.");
                    yield return Say(CharacterId.Kevin, "Oke, fokus dulu. Setidaknya hari ini harus ada yang selesai.");
                    yield return Narrate("Kevin menghabiskan waktunya membaca referensi dan memperbaiki beberapa bagian skripsinya.");
                    Show("kevin_kos_senyum", StageSlot.Center, CharacterId.Kevin);
                }
                else
                {
                    Scene("belajar_malam");
                    Show("kevin_kos", StageSlot.Center, CharacterId.Kevin);
                    Sfx("typing");
                    yield return Narrate("Kevin kembali membuka laptopnya. Ia mencoba melanjutkan pekerjaan yang belum selesai.");
                    yield return Narrate("Kevin melanjutkan revisi skripsinya hingga aktivitas tersebut selesai.");
                    Show("kevin_kos_senyum", StageSlot.Center, CharacterId.Kevin);
                }
            }
            // DAY 2 — Script Day 2
            else if (state.day == 2)
            {
                if (state.currentSlot == 1)
                {
                    Scene("belajar_siang");
                    Show("kevin_kos", StageSlot.Center, CharacterId.Kevin);
                    Sfx("typing");
                    yield return Narrate("Kevin membuka laptop dan kembali mengerjakan revisi skripsinya.");
                    Show("kevin_kos_kesel", StageSlot.Center, CharacterId.Kevin);
                    yield return Say(CharacterId.Kevin, "Bab tiga ini masih banyak yang harus dibenerin.");
                    Show("kevin_kos", StageSlot.Center, CharacterId.Kevin);
                    yield return Narrate("Kevin mulai membaca referensi dan memperbaiki beberapa bagian skripsinya.");
                }
                else
                {
                    Scene("belajar_malam");
                    Show("kevin_kos", StageSlot.Center, CharacterId.Kevin);
                    Sfx("typing");
                    yield return Narrate("Kevin kembali duduk di depan laptopnya dan mencoba menyelesaikan revisi skripsi.");
                    yield return Say(CharacterId.Kevin, "Daripada waktunya kebuang, mending gue lanjutin aja.");
                    yield return Narrate("Kevin menghabiskan waktunya untuk membaca dan memperbaiki skripsinya.");
                    Show("kevin_kos_senyum", StageSlot.Center, CharacterId.Kevin);
                }
            }
            // Sesi Final mencapai 100% ACC di Kampus
            else if (state.thesis + GameConfig.RewardThesis >= 100)
            {
                Scene("kampus");
                Sfx("door");
                Show("dosen", StageSlot.Right, CharacterId.Dosen);
                Show("kevin_skripsi_fokus", StageSlot.Left, CharacterId.Kevin);
                yield return Say(CharacterId.Dosen, "Kevin... saya sudah baca seluruh naskah revisimu dari halaman pertama sampai lampiran.");
                yield return Say(CharacterId.Kevin, "Bagaimana, Pak? Masih ada yang perlu saya perbaiki?");
                yield return Say(CharacterId.Dosen, "Semua catatan revisi sudah terpenuhi dengan baik. Saya ACC naskahmu untuk maju sidang!");
                Show("kevin_skripsi", StageSlot.Left, CharacterId.Kevin);
                yield return Say(CharacterId.Kevin, "Beneran, Pak?! Alhamdulillah... Terima kasih banyak, Pak!");
                yield return Narrate("Untuk pertama kalinya dalam berbulan-bulan, dada Kevin terasa lega luar biasa.");
            }
            // Day 4-6 Bimbingan Kampus (Slot 1)
            else if (state.currentSlot == 1)
            {
                Scene("kampus");
                Sfx("footstep");
                Show("dosen", StageSlot.Right, CharacterId.Dosen);
                Show("kevin_skripsi_fokus", StageSlot.Left, CharacterId.Kevin);
                if (state.thesis < 50)
                {
                    Show("dosen_kesel", StageSlot.Right, CharacterId.Dosen);
                    yield return Say(CharacterId.Dosen, $"Progres kamu masih {state.thesis} persen, Kevin. Waktu menuju batas sidang semakin sempit.");
                    yield return Say(CharacterId.Kevin, "Maaf, Pak. Hari ini saya sudah selesaikan perbaikan struktur Bab dan pengujian utamanya.");
                    Show("dosen", StageSlot.Right, CharacterId.Dosen);
                    yield return Say(CharacterId.Dosen, "Baik, saya lihat ada peningkatan. Segera lanjutkan revisi bagian analisisnya tanpa menunda lagi.");
                    Show("kevin_skripsi", StageSlot.Left, CharacterId.Kevin);
                    yield return Say(CharacterId.Kevin, "Siap, Pak. Terima kasih banyak arahannya.");
                }
                else
                {
                    yield return Say(CharacterId.Dosen, "Progres implementasi dan analisis kamu sudah jauh lebih rapi, Kevin.");
                    Show("kevin_skripsi", StageSlot.Left, CharacterId.Kevin);
                    yield return Say(CharacterId.Kevin, "Saya kebut tiap ada waktu luang, Pak. Hasil evaluasi dan daftar pustakanya juga sudah saya cek ulang.");
                    yield return Say(CharacterId.Dosen, "Bagus. Pertahankan ritme ini, tinggal sedikit lagi sampai naskahmu siap disidangkan.");
                    yield return Say(CharacterId.Kevin, "Baik, Pak! Akan saya tuntaskan secepatnya.");
                }
            }
            // Day 4-6 Revisi Mandiri di Kos (Slot 2)
            else
            {
                Scene("belajar_malam");
                Show("kevin_kos", StageSlot.Center, CharacterId.Kevin);
                Sfx("typing");
                yield return Narrate("Suara ketikan keyboard memenuhi kamar kos yang sunyi. Kevin meninjau ulang hasil pengujian dan merapikan catatan revisi dari dosen pembimbing.");
                yield return Say(CharacterId.Kevin, "Oke, satu bagian lagi selesai... Jangan kendor, semester 14 harus jadi yang terakhir.");
                Show("kevin_kos_senyum", StageSlot.Center, CharacterId.Kevin);
                yield return Narrate("Pelan tapi pasti, draf skripsinya semakin mendekati kata selesai.");
            }

            int gained = state.AddThesis(GameConfig.RewardThesis);
            Sfx("cash");
            Toast($"Progres Skripsi +{gained}%  (Sekarang: {state.thesis}%)", VNTheme.AccentSky);
            yield return Wait(0.7f);
        }

        // =====================================================================
        // 2. KERJA – KURIR (+Rp75.000) — Outfit: kevin_kurir
        // =====================================================================

        private IEnumerator ActivityKurir()
        {
            state.kurirCount++;
            Bgm("campus", 1.0f);
            Scene("jalan_kurir");
            Show("kevin_kurir", StageSlot.Center, CharacterId.Kevin);

            if (state.day == 1 && state.currentSlot == 1)
            {
                yield return Narrate("Kevin mengambil pesanan dan mulai mengantarkannya ke beberapa pelanggan.");
                yield return Narrate("Di bawah terik matahari Bojongsoang, Kevin menyelesaikan beberapa pengantaran.");
            }
            else if (state.day == 1 && state.currentSlot == 2)
            {
                yield return Narrate("Kevin kembali mengambil pesanan untuk diantarkan kepada pelanggan di jalanan Bojongsoang pada sore hari.");
                yield return Narrate("Kevin menyelesaikan pekerjaannya sebelum hari semakin malam.");
            }
            else if (state.day == 2)
            {
                if (state.currentSlot == 1)
                {
                    yield return Narrate("Kevin mulai mengambil pesanan dan mengantarkannya kepada pelanggan.");
                    yield return Narrate("Setelah menyelesaikan beberapa pengantaran, Kevin akhirnya menyelesaikan pekerjaannya.");
                }
                else
                {
                    yield return Narrate("Kevin kembali mengambil pesanan untuk diantarkan kepada pelanggan.");
                    yield return Narrate("Ia menyelesaikan beberapa pengantaran sebelum hari semakin malam.");
                }
            }
            else if (state.day == 3)
            {
                if (state.currentSlot == 1)
                {
                    yield return Narrate("Kevin menghabiskan waktunya mengantarkan pesanan ke beberapa lokasi. Walaupun melelahkan, pekerjaan ini cukup membantu keuangannya.");
                    yield return Say(CharacterId.Kevin, "Akhirnya selesai juga. Lumayan buat nambah uang.");
                }
                else
                {
                    yield return Narrate("Kevin kembali mengambil pekerjaan sebagai kurir. Kali ini dia harus mengantarkan beberapa pesanan sebelum hari berakhir.");
                    yield return Say(CharacterId.Kevin, "Capek juga, tapi lumayan buat tabungan.");
                }
            }
            else if (state.kurirCount % 2 == 1)
            {
                yield return Narrate("Antrean jalanan Bojongsoang sempat menguji kesabaran, tapi Kevin sudah hafal setiap jalan tikus menuju kosan pelanggan.");
                yield return Say(CharacterId.Customer, "Makasih ya Mas, cepat banget sampainya!");
                yield return Say(CharacterId.Kevin, "Sama-sama, Kak. Hati-hati makanannya masih panas.");
            }
            else
            {
                yield return Narrate("Beberapa jam Kevin bolak-balik mengantar pesanan makanan dan paket kecil milik anak kos di sekitar kampus.");
                yield return Say(CharacterId.Kevin, "Punggung agak pegal, tapi lumayan banget buat nambah tabungan kos dan sidang.");
            }

            state.AddMoney(GameConfig.RewardKurir);
            Sfx("cash");
            Toast($"Kerja Kurir Selesai • +Rp75.000  (Saldo: {GameState.FormatRupiah(state.money)})", VNTheme.AccentEmerald);
            yield return Wait(0.7f);
        }

        // =====================================================================
        // 3. KERJA – BARISTA (+Rp75.000) — Outfit: kevin_barista
        // =====================================================================

        private IEnumerator ActivityBarista()
        {
            state.baristaCount++;
            Bgm("campus", 1.0f);
            Scene("kafe_barista");
            Show("kevin_barista", StageSlot.Center, CharacterId.Kevin);

            if (state.day == 1 && state.currentSlot == 1)
            {
                yield return Narrate("Kevin mulai bekerja di kafe tempat ia mengambil pekerjaan paruh waktu.");
                yield return Narrate("Kevin melayani pelanggan dan membuat beberapa minuman hingga waktu kerjanya selesai.");
            }
            else if (state.day == 1 && state.currentSlot == 2)
            {
                Scene("kafe_ruang");
                Show("kevin_barista", StageSlot.Center, CharacterId.Kevin);
                yield return Narrate("Kevin kembali membantu pekerjaan shift sore di kafe.");
                Scene("kafe_barista");
                Show("kevin_barista", StageSlot.Center, CharacterId.Kevin);
                yield return Narrate("Kevin menyelesaikan pesanan pelanggan hingga waktu kerjanya berakhir.");
            }
            else if (state.day == 2)
            {
                if (state.currentSlot == 1)
                {
                    yield return Narrate("Kevin mulai bekerja di kafe tempat ia mengambil pekerjaan paruh waktu.");
                    yield return Narrate("Kevin melayani pelanggan dan membuat beberapa minuman hingga waktu kerjanya selesai.");
                }
                else
                {
                    yield return Narrate("Kevin kembali membantu pekerjaan di kafe.");
                    yield return Narrate("Kevin melayani pelanggan hingga waktu kerjanya selesai.");
                }
            }
            else if (state.day == 3)
            {
                if (state.currentSlot == 1)
                {
                    yield return Narrate("Kevin menjalani shift-nya di sebuah kafe. Dia sibuk melayani pelanggan dan menyiapkan pesanan.");
                    yield return Say(CharacterId.Kevin, "Pesanan terakhir akhirnya selesai juga.");
                    yield return Narrate("Setelah menyelesaikan pekerjaannya, Kevin menerima upah dari shift hari ini.");
                }
                else
                {
                    yield return Narrate("Kevin menjalani shift sore di kafe. Beberapa pelanggan datang silih berganti hingga akhirnya waktu kerja selesai.");
                    yield return Say(CharacterId.Kevin, "Untungnya hari ini nggak terlalu ramai.");
                }
            }
            else if (state.baristaCount % 2 == 1)
            {
                yield return Narrate("Aroma biji kopi yang baru digiling menyambut Kevin di balik meja bar kafe.");
                yield return Say(CharacterId.Customer, "Mas, pesan es kopi susu gula aren satu sama matcha latte less sugar ya!");
                yield return Say(CharacterId.Kevin, "Siap, ditunggu sebentar ya Kak.");
                yield return Narrate("Tangan Kevin bergerak cekatan menyiapkan pesanan hingga shift berakhir dengan lancar.");
            }
            else
            {
                Scene("kafe_ruang");
                Show("kevin_barista", StageSlot.Center, CharacterId.Kevin);
                yield return Narrate("Ruang kafe sore ini dipenuhi mahasiswa yang sibuk dengan laptop masing-masing.");
                Scene("kafe_barista");
                Show("kevin_barista", StageSlot.Center, CharacterId.Kevin);
                yield return Say(CharacterId.Kevin, "Kadang kalau lagi ramai begini, gue hampir lupa kalau skripsi sendiri juga lagi nungguin di kos.");
                yield return Narrate("Shift selesai tepat waktu, dan upah kerja hari ini langsung cair.");
            }

            state.AddMoney(GameConfig.RewardBarista);
            Sfx("cash");
            Toast($"Shift Barista Selesai • +Rp75.000  (Saldo: {GameState.FormatRupiah(state.money)})", VNTheme.AccentEmerald);
            yield return Wait(0.7f);
        }

        // =====================================================================
        // 4. HANGOUT – WARNET (-Rp30.000, SLOT 1 ONLY)
        // =====================================================================

        private IEnumerator ActivityWarnet()
        {
            state.warnetCount++;

            // Tahap 1: Chat Jonathan di kamar kos (Outfit: kevin_kos + Phone UI)
            Bgm("daily", 0.8f);
            Scene("kamar_siang");
            Show("kevin_kos", StageSlot.Left, CharacterId.Kevin);
            Sfx("notif");

            if (state.day == 1)
            {
                yield return Narrate("Kevin mendapat pesan dari Jonathan yang mengajaknya bermain game di warnet.");
                yield return Chat(CharacterId.Jonathan, "Vin, lu lagi ngapain?");
                yield return Chat(CharacterId.Kevin, "Di kos. Kenapa?");
                yield return Chat(CharacterId.Jonathan, "Ke warnet yuk. Gue udah bosen di rumah.");
                yield return Chat(CharacterId.Kevin, "Main apaan?");
                yield return Chat(CharacterId.Jonathan, "Udah, ikut aja dulu. Sekalian refreshing.");
                yield return Chat(CharacterId.Kevin, "Yaudah, tunggu.");
            }
            else if (state.day == 2)
            {
                yield return Narrate("Saat sedang berada di kamar, Kevin menerima pesan dari Jonathan.");
                yield return Chat(CharacterId.Jonathan, "Vin, lu hari ini kosong nggak?");
                yield return Chat(CharacterId.Kevin, "Kenapa?");
                yield return Chat(CharacterId.Jonathan, "Ke warnet lagi yuk.");
                yield return Chat(CharacterId.Kevin, "Lu nggak bosen apa ke warnet terus?");
                yield return Chat(CharacterId.Jonathan, "Daripada gabut di rumah.");
                yield return Chat(CharacterId.Kevin, "Yaudah, tunggu.");
            }
            else if (state.day == 3)
            {
                yield return Narrate("Kevin menerima pesan dari Jonathan.");
                yield return Chat(CharacterId.Jonathan, "Vin, lu lagi ngapain?");
                yield return Chat(CharacterId.Kevin, "Di kos. Kenapa?");
                yield return Chat(CharacterId.Jonathan, "Ke warnet, yuk. Gue udah bosen di kos.");
                yield return Chat(CharacterId.Kevin, "Yaudah, bentar.");
            }
            else
            {
                yield return Narrate("Ponsel Kevin bergetar. Pesan masuk dari Jonathan.");
                yield return Chat(CharacterId.Jonathan, "Vin! Gas warnet yuk, gue butuh temen mabar nih.");
                yield return Chat(CharacterId.Kevin, "Boleh lah, bentar gue ganti baju dulu.");
            }

            EndChat();
            yield return stage.FadeBlack(true, 0.35f);
            Bgm("casual", 1.0f);
            Scene("warnet", 0.1f);
            Show("kevin", StageSlot.Left, CharacterId.Kevin);
            Show("jonathan_senyum", StageSlot.Right, CharacterId.Jonathan);
            yield return stage.FadeBlack(false, 0.35f);

            if (state.day == 1)
            {
                yield return Say(CharacterId.Jonathan, "Wih, akhirnya keluar juga lu dari kandang, Vin.");
                Show("kevin_kesel", StageSlot.Left, CharacterId.Kevin);
                yield return Say(CharacterId.Kevin, "Berisik. Gue juga manusia, butuh hiburan.");
                Show("jonathan_ketawa", StageSlot.Right, CharacterId.Jonathan);
                yield return Say(CharacterId.Jonathan, "Hahaha, tumben sadar.");
                Show("kevin", StageSlot.Left, CharacterId.Kevin);
                yield return Say(CharacterId.Kevin, "Udah, mau main apa?");
                Show("jonathan_serius", StageSlot.Right, CharacterId.Jonathan);
                yield return Say(CharacterId.Jonathan, "Gas palo, kita main beberapa match.");
                Sfx("typing");
                yield return Narrate("Kevin dan Jonathan menghabiskan waktu bermain game bersama. Untuk sementara, Kevin bisa melupakan skripsinya.");
            }
            else if (state.day == 2)
            {
                Show("jonathan_ketawa", StageSlot.Right, CharacterId.Jonathan);
                yield return Say(CharacterId.Jonathan, "HAHAHA! Kalah lagi lu, Vin!");
                Show("kevin_kesel", StageSlot.Left, CharacterId.Kevin);
                yield return Say(CharacterId.Kevin, "Servernya yang nggak bener.");
                Show("jonathan_senyum", StageSlot.Right, CharacterId.Jonathan);
                yield return Say(CharacterId.Jonathan, "Alasan mulu lu.");
                Show("kevin", StageSlot.Left, CharacterId.Kevin);
                yield return Say(CharacterId.Kevin, "Udah, rematch.");
                Show("jonathan_serius", StageSlot.Right, CharacterId.Jonathan);
                yield return Say(CharacterId.Jonathan, "Gas!");
                Sfx("typing");
                yield return Narrate("Kevin dan Jonathan menghabiskan waktu bermain game bersama. Sesekali mereka bercanda dan membicarakan kehidupan kampus.");
            }
            else if (state.day == 3)
            {
                yield return Narrate("Kevin akhirnya pergi ke warnet bersama Jonathan. Mereka menghabiskan waktu dengan bermain game.");
                Show("jonathan_serius", StageSlot.Right, CharacterId.Jonathan);
                yield return Say(CharacterId.Jonathan, "WOI, VIN! Kiri, kiri! Ada musuh!");
                Show("kevin_kesel", StageSlot.Left, CharacterId.Kevin);
                yield return Say(CharacterId.Kevin, "Berisik banget lu. Gue juga lagi lihat.");
                Show("jonathan", StageSlot.Right, CharacterId.Jonathan);
                yield return Say(CharacterId.Jonathan, "Anjir, mati lagi gue.");
                Show("kevin", StageSlot.Left, CharacterId.Kevin);
                yield return Say(CharacterId.Kevin, "Makanya jangan maju sendirian.");
                Show("jonathan_senyum", StageSlot.Right, CharacterId.Jonathan);
                yield return Say(CharacterId.Jonathan, "Udah, satu match lagi.");
                Show("kevin_kesel", StageSlot.Left, CharacterId.Kevin);
                yield return Say(CharacterId.Kevin, "Katanya satu match, dari tadi juga begitu.");
                Sfx("typing");
                yield return Narrate("Setelah beberapa pertandingan, Kevin memutuskan untuk pulang.");
            }
            else
            {
                yield return Say(CharacterId.Jonathan, "Duduk sebelah gue, Vin! Tim musuh tadi sombong banget, bantu gue ratain!");
                Show("kevin_senyum", StageSlot.Left, CharacterId.Kevin);
                yield return Say(CharacterId.Kevin, "Santai, Jo. Gue ambil role support aja, lagi males mikir keras.");
                Show("jonathan_serius", StageSlot.Right, CharacterId.Jonathan);
                Sfx("typing");
                yield return Narrate("Beberapa jam berlalu cepat dipenuhi suara klik mouse, kalah-menang, dan obrolan santai tentang masa kuliah.");
                Show("jonathan_ketawa", StageSlot.Right, CharacterId.Jonathan);
                yield return Say(CharacterId.Jonathan, "NICE!! Masih jago ternyata lu, Vin! Semangat terus skripsinya ya!");
                Show("kevin", StageSlot.Left, CharacterId.Kevin);
                yield return Say(CharacterId.Kevin, "Iya, makasih Jo.");
            }

            state.AddMoney(-GameConfig.CostWarnet);
            Toast($"Hangout Warnet • -Rp30.000  (Saldo: {GameState.FormatRupiah(state.money)})", VNTheme.AccentViolet);
            yield return Wait(0.7f);
        }

        // =====================================================================
        // 5. HANGOUT – KARAOKE (Rp0, SLOT 2 ONLY -> SKIP NEXT MORNING SLOT 1)
        // =====================================================================

        private IEnumerator ActivityKaraoke()
        {
            state.karaokeCount++;

            if (state.day == 1)
            {
                Bgm("casual", 1.0f);
                Scene("kos_radit");
                Show("kevin_kos", StageSlot.Left, CharacterId.Kevin);
                Show("radit", StageSlot.Right, CharacterId.Radit);
                yield return Narrate("Saat malam hari, Radit mengajak Kevin karaoke bersama di kos.");
                yield return Say(CharacterId.Radit, "Vin! Malam ini kosong nggak?");
                yield return Say(CharacterId.Kevin, "Kenapa lagi?");
                Show("radit_nyengir", StageSlot.Right, CharacterId.Radit);
                yield return Say(CharacterId.Radit, "Karaoke, bro! Gue udah siapin playlist.");
                yield return Say(CharacterId.Kevin, "Yaudah, ayok.");
                Show("radit_ketawa", StageSlot.Right, CharacterId.Radit);
                yield return Say(CharacterId.Radit, "HAHAHA! Okee.");
                Sfx("karaoke");
                yield return Narrate("Radit menyalakan speaker dan mulai bernyanyi dengan penuh semangat.");
                Show("radit_nyengir", StageSlot.Right, CharacterId.Radit);
                yield return Say(CharacterId.Radit, "OKE! Lagu pertama, kita mulai!");
                Show("kevin_kos_kesel", StageSlot.Left, CharacterId.Kevin);
                yield return Say(CharacterId.Kevin, "Jangan teriak-teriak, Dit. Ini kos.");
                Show("radit_ketawa", StageSlot.Right, CharacterId.Radit);
                yield return Say(CharacterId.Radit, "Namanya juga menghayati lagu!");
                yield return Say(CharacterId.Kevin, "Yang punya kos bisa ikut menghayati nanti.");
                yield return Say(CharacterId.Radit, "Hahaha! Udah, giliran lu sekarang, Vin.");
                Show("kevin_kos", StageSlot.Left, CharacterId.Kevin);
                yield return Narrate("Kevin mengambil mikrofon dan ikut menyanyi sebentar dengan nada datar.");
                yield return Say(CharacterId.Kevin, "Yaudah, iya.");
                Show("radit_nyengir", StageSlot.Right, CharacterId.Radit);
                yield return Say(CharacterId.Radit, "Let's go, lanjut lagi!");
                yield return Narrate("Malam itu Kevin dan Radit menghabiskan waktu dengan bernyanyi bersama. Tanpa terasa, waktu sudah semakin larut.");
            }
            else if (state.day == 2)
            {
                Bgm("daily", 0.8f);
                Scene("kamar_siang");
                Show("kevin_kos", StageSlot.Left, CharacterId.Kevin);
                Sfx("notif");
                yield return Narrate("Saat Kevin sedang berada di kamar, Radit mengirim pesan untuk mengajaknya karaoke bersama di kos.");
                yield return Chat(CharacterId.Radit, "Vin, malam ini karaoke lagi yuk!");
                yield return Chat(CharacterId.Kevin, "Lu nggak bosen nyanyi terus?");
                yield return Chat(CharacterId.Radit, "Mana ada bosen kalau soal nyanyi!");
                yield return Chat(CharacterId.Kevin, "Yaudah, ayok.");
                yield return Chat(CharacterId.Radit, "NAH GITU DONG!");
                EndChat();

                yield return stage.FadeBlack(true, 0.35f);
                Bgm("casual", 1.0f);
                Scene("kos_radit", 0.1f);
                Show("kevin_kos", StageSlot.Left, CharacterId.Kevin);
                Show("radit_nyengir", StageSlot.Right, CharacterId.Radit);
                yield return stage.FadeBlack(false, 0.35f);

                yield return Say(CharacterId.Radit, "OKE! Malam ini kita gas sampai puas!");
                Show("kevin_kos_kesel", StageSlot.Left, CharacterId.Kevin);
                yield return Say(CharacterId.Kevin, "Jangan terlalu berisik, Dit.");
                Show("radit", StageSlot.Right, CharacterId.Radit);
                yield return Say(CharacterId.Radit, "Tenang aja, gue udah siapin playlist terbaik.");
                yield return Narrate("Radit mulai memilih lagu dari playlist yang sudah disiapkannya.");
                Show("radit_nyengir", StageSlot.Right, CharacterId.Radit);
                yield return Say(CharacterId.Radit, "Ini lagu favorit gue!");
                Sfx("karaoke");
                yield return Narrate("Radit mulai bernyanyi.");
                Show("kevin_kos", StageSlot.Left, CharacterId.Kevin);
                yield return Say(CharacterId.Kevin, "Wah, pede banget lu.");
                Show("radit_ketawa", StageSlot.Right, CharacterId.Radit);
                yield return Say(CharacterId.Radit, "Ya iyalah! Sekarang giliran lu, Vin!");
                yield return Say(CharacterId.Kevin, "Yaudah, satu lagu doang.");
                yield return Narrate("Kevin mengambil mikrofon dan mulai bernyanyi.");
                yield return Say(CharacterId.Radit, "HAHAHA! Ternyata suara lu lumayan juga!");
                Show("kevin_kos_senyum", StageSlot.Left, CharacterId.Kevin);
                yield return Say(CharacterId.Kevin, "Udah, jangan banyak komentar.");
                yield return Narrate("Malam semakin larut. Kevin dan Radit masih asyik bernyanyi hingga akhirnya mereka memutuskan untuk berhenti.");
            }
            else if (state.day == 3)
            {
                Bgm("casual", 1.0f);
                Scene("lorong_malam");
                Show("kevin_kos", StageSlot.Left, CharacterId.Kevin);
                Show("radit", StageSlot.Right, CharacterId.Radit);
                yield return Narrate("Radit menghampiri Kevin di depan kamar.");
                yield return Say(CharacterId.Radit, "Vin, lu nggak ada kegiatan lagi?");
                yield return Say(CharacterId.Kevin, "Kenapa?");
                Show("radit_nyengir", StageSlot.Right, CharacterId.Radit);
                yield return Say(CharacterId.Radit, "Karaoke, yuk! Biar nggak stres mikirin skripsi terus.");
                yield return Say(CharacterId.Kevin, "Di kos?");
                Show("radit_ketawa", StageSlot.Right, CharacterId.Radit);
                yield return Say(CharacterId.Radit, "Iya lah. Santai aja, nggak perlu keluar duit.");
                Show("kevin_kos_senyum", StageSlot.Left, CharacterId.Kevin);
                yield return Say(CharacterId.Kevin, "Yaudah, boleh.");

                yield return stage.FadeBlack(true, 0.35f);
                Scene("kos_radit", 0.1f);
                Show("kevin_kos", StageSlot.Left, CharacterId.Kevin);
                Show("radit_nyengir", StageSlot.Right, CharacterId.Radit);
                yield return stage.FadeBlack(false, 0.35f);

                Sfx("karaoke");
                yield return Narrate("Kevin dan Radit mulai karaoke di kos. Suasana yang tadinya sepi berubah menjadi ramai karena suara mereka.");
                yield return Say(CharacterId.Radit, "WOI, VIN! MASA LU CUMA DIEM?");
                Show("kevin_kos_kesel", StageSlot.Left, CharacterId.Kevin);
                yield return Say(CharacterId.Kevin, "Iya, iyaa, ini nyanyi gue.");
                Show("radit_ketawa", StageSlot.Right, CharacterId.Radit);
                yield return Say(CharacterId.Radit, "Nah gitu dong. Sekali-kali nikmatin hidup, Vin!");
                yield return Say(CharacterId.Kevin, "Berisik banget, anjir.");
                yield return Say(CharacterId.Radit, "Hahaha! Udah, lanjut lagu berikutnya!");
                yield return Narrate("Tanpa terasa, waktu sudah semakin malam. Kevin akhirnya memutuskan untuk berhenti dan beristirahat.");
                Show("kevin_kos", StageSlot.Left, CharacterId.Kevin);
                yield return Say(CharacterId.Kevin, "Udah, Dit. Gue tidur dulu. Besok masih ada kerjaan.");
                Show("radit", StageSlot.Right, CharacterId.Radit);
                yield return Say(CharacterId.Radit, "Yah, baru juga seru.");
                yield return Say(CharacterId.Kevin, "Besok aja kalau mau lagi.");
            }
            else
            {
                Bgm("casual", 1.0f);
                Scene("kos_radit");
                Show("kevin_kos", StageSlot.Left, CharacterId.Kevin);
                Show("radit_nyengir", StageSlot.Right, CharacterId.Radit);
                yield return Say(CharacterId.Radit, "Wah, ketagihan konser di kamar kos gue ya, Vin?");
                yield return Say(CharacterId.Kevin, "Butuh pengalihan pikiran sebentar, Dit. Kepala penat banget hari ini.");
                Show("radit_ketawa", StageSlot.Right, CharacterId.Radit);
                yield return Say(CharacterId.Radit, "Siap! Gratis tis, cukup modal suara sama perasaan! Gas terus sampai puas!");
                Sfx("karaoke");
                yield return Narrate("Satu lagu berlanjut ke lagu berikutnya, diselingi cerita-cerita konyol Radit tentang kehidupan anak rantau di Bojongsoang.");
                Show("kevin_kos_senyum", StageSlot.Left, CharacterId.Kevin);
                yield return Narrate("Tak terasa jam dinding kamar Radit sudah menunjukkan lewat tengah malam.");
                Show("kevin_kos", StageSlot.Left, CharacterId.Kevin);
                yield return Say(CharacterId.Kevin, "Waduh, udah larut banget, Dit... Gue balik kamar dulu ya, mata udah berat.");
                Show("radit_nyengir", StageSlot.Right, CharacterId.Radit);
                yield return Say(CharacterId.Radit, "Oke, Vin! Ati-ati besok kesiangan lho!");
            }

            state.skipNextMorning = true;
            Toast("Karaoke Seru (Rp0) • Tidur larut — Slot 1 besok terlewat!", VNTheme.AccentAmber);
            yield return Wait(0.9f);
        }
    }
}
