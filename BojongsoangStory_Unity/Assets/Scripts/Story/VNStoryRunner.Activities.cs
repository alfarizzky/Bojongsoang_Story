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
            else if (state.day == 4)
            {
                if (state.currentSlot == 1)
                {
                    Scene("belajar_siang");
                    Show("kevin_kos", StageSlot.Center, CharacterId.Kevin);
                    yield return Narrate("Kevin membuka laptop dan mulai mengerjakan revisi skripsinya.");
                    yield return Narrate("Kevin kembali menyicil beberapa bagian skripsinya berdasarkan catatan revisi dari dosen pembimbing.");
                    yield return Say(CharacterId.Kevin, "Oke, bagian ini harus gue beresin dulu.");
                    Sfx("typing");
                    yield return Narrate("Kevin mulai mengetik, membaca referensi, dan merapikan isi skripsinya.");
                    Show("kevin_kos_senyum", StageSlot.Center, CharacterId.Kevin);
                }
                else
                {
                    Scene("belajar_malam");
                    Show("kevin_kos", StageSlot.Center, CharacterId.Kevin);
                    yield return Narrate("Kevin kembali duduk di depan laptopnya.");
                    yield return Narrate("Kevin memutuskan untuk melanjutkan pengerjaan skripsinya hingga malam hari.");
                    yield return Say(CharacterId.Kevin, "Sedikit lagi. Gue harus konsisten.");
                    Sfx("typing");
                    yield return Narrate("Kevin mengetik dan merapikan beberapa bagian yang masih tertunda.");
                    Show("kevin_kos_senyum", StageSlot.Center, CharacterId.Kevin);
                }
            }
            else if (state.day == 5)
            {
                if (state.currentSlot == 1)
                {
                    Scene("belajar_siang");
                    Show("kevin_kos", StageSlot.Center, CharacterId.Kevin);
                    Sfx("typing");
                    yield return Narrate("Kevin membuka laptopnya dan kembali fokus mengerjakan bagian akhir revisi skripsinya.");
                    yield return Say(CharacterId.Kevin, "Tinggal dikit lagi. Jangan sampai kendor di akhir-akhir.");
                    yield return Narrate("Kevin memeriksa ulang struktur penulisan, referensi, dan bagian analisisnya dengan teliti.");
                    Show("kevin_kos_senyum", StageSlot.Center, CharacterId.Kevin);
                }
                else
                {
                    Scene("belajar_malam");
                    Show("kevin_kos", StageSlot.Center, CharacterId.Kevin);
                    Sfx("typing");
                    yield return Narrate("Kevin kembali duduk di depan laptopnya untuk mengejar sisa revisi skripsi yang masih tertunda.");
                    Show("kevin_kos_kesel", StageSlot.Center, CharacterId.Kevin);
                    yield return Say(CharacterId.Kevin, "Waktunya tinggal besok. Harus kelar gimana pun caranya.");
                    Show("kevin_kos", StageSlot.Center, CharacterId.Kevin);
                    yield return Narrate("Kevin mengetik hingga malam dengan penuh konsentrasi.");
                }
            }
            else
            {
                if (state.currentSlot == 1)
                {
                    Scene("belajar_siang");
                    Show("kevin_kos", StageSlot.Center, CharacterId.Kevin);
                    Sfx("typing");
                    yield return Narrate("Kevin membuka laptopnya dan mengebut pengerjaan bagian terakhir skripsinya.");
                    yield return Say(CharacterId.Kevin, "Bab akhir, daftar pustaka, format... ayo kelar, ayo kelar.");
                    yield return Narrate("Kevin mencurahkan seluruh fokusnya tanpa jeda, merapikan bagian demi bagian hingga pekerjaannya pada sesi ini tuntas.");
                    Show("kevin_kos_senyum", StageSlot.Center, CharacterId.Kevin);
                }
                else
                {
                    Scene("belajar_malam");
                    Show("kevin_kos", StageSlot.Center, CharacterId.Kevin);
                    Sfx("typing");
                    yield return Narrate("Kevin duduk kembali di depan meja belajarnya dan mengecek ulang dokumen skripsinya untuk terakhir kali.");
                    yield return Say(CharacterId.Kevin, "Oke... ini usaha terakhir gue. Tinggal beresin sisanya sampai tuntas.");
                    yield return Narrate("Hingga malam tiba, Kevin menyelesaikan revisi terakhirnya lalu menyimpan file final skripsinya.");
                    Show("kevin_kos_senyum", StageSlot.Center, CharacterId.Kevin);
                }
            }

            int gained = state.AddThesis(GameConfig.RewardThesis);
            Sfx("cash");
            if (state.IsThesisCompleted())
            {
                Toast("Skripsi 100% Tuntas! Aktivitas Skripsi selesai & terkunci untuk sesi berikutnya.", VNTheme.AccentEmerald);
            }
            else
            {
                Toast($"Progres Skripsi +{gained}%  (Sekarang: {state.thesis}%)", VNTheme.AccentSky);
            }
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
            else if (state.day == 4)
            {
                if (state.currentSlot == 1)
                {
                    yield return Narrate("Siang itu Kevin menghabiskan waktunya mengantarkan beberapa pesanan pelanggan di sekitar Bojongsoang.");
                    yield return Say(CharacterId.Kevin, "Lumayan, kalau begini terus uang kos sama biaya sidang aman.");
                }
                else
                {
                    yield return Narrate("Walaupun sudah cukup lelah, Kevin kembali mengantarkan pesanan pelanggan hingga malam hari.");
                    yield return Say(CharacterId.Kevin, "Yang penting dapet tambahan buat tabungan.");
                }
            }
            else if (state.day == 5)
            {
                if (state.currentSlot == 1)
                {
                    yield return Narrate("Kevin kembali berkeliling Bojongsoang mengantarkan paket dan pesanan pelanggan di bawah terik matahari siang.");
                    yield return Say(CharacterId.Kevin, "Capek sih, tapi uang harus aman sebelum hari ketujuh.");
                }
                else
                {
                    yield return Narrate("Kevin kembali mengambil orderan kurir sore hingga malam demi memastikan uangnya mencukupi.");
                    yield return Say(CharacterId.Kevin, "Sedikit lagi target uang aman.");
                }
            }
            else
            {
                if (state.currentSlot == 1)
                {
                    yield return Narrate("Kevin mengambil shift terakhirnya sebagai kurir minggu ini, mengantarkan pesanan dengan cepat di sepanjang jalanan Bojongsoang.");
                    yield return Say(CharacterId.Kevin, "Semoga tambahan hari ini cukup buat nutup uang kos sama sidang.");
                }
                else
                {
                    yield return Narrate("Di sore terakhir itu, Kevin kembali menyusuri jalanan Bojongsoang untuk menyelesaikan pengantaran terakhirnya.");
                    yield return Say(CharacterId.Kevin, "Beres. Setidaknya gue udah berusaha maksimal buat keuangan minggu ini.");
                }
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
            else if (state.day == 4)
            {
                if (state.currentSlot == 1)
                {
                    yield return Narrate("Kevin bekerja di balik meja barista, melayani pelanggan dan menyiapkan pesanan minuman hingga shift-nya berakhir.");
                    yield return Say(CharacterId.Kevin, "Satu pesanan lagi. Semoga nggak terlalu ramai hari ini.");
                }
                else
                {
                    yield return Narrate("Kevin menjalani shift sore hingga malam di kafe, melayani pelanggan sampai jam tutup.");
                    yield return Say(CharacterId.Kevin, "Akhirnya shift hari ini selesai juga.");
                }
            }
            else if (state.day == 5)
            {
                if (state.currentSlot == 1)
                {
                    yield return Narrate("Kevin menjalani shift paginya di kafe, meracik minuman dan melayani pelanggan yang datang silih berganti.");
                    yield return Say(CharacterId.Kevin, "Oke, satu shift beres. Lumayan buat nambah tabungan.");
                }
                else
                {
                    yield return Narrate("Kevin mengambil shift sore di kafe dan melayani pelanggan hingga jam kerjanya usai.");
                    yield return Say(CharacterId.Kevin, "Lumayan, tambahan lagi buat jaga-jaga.");
                }
            }
            else
            {
                if (state.currentSlot == 1)
                {
                    yield return Narrate("Kevin menjalani shift terakhirnya di kafe dengan penuh semangat, meracik setiap pesanan hingga waktu kerjanya selesai.");
                    yield return Say(CharacterId.Kevin, "Akhirnya beres juga shift hari ini. Lumayan banget buat jaga-jaga.");
                }
                else
                {
                    Scene("kafe_ruang");
                    Show("kevin_barista", StageSlot.Center, CharacterId.Kevin);
                    yield return Narrate("Kevin menyelesaikan shift malam terakhirnya di kafe dengan tenang sambil mengingat semua yang telah ia lalui selama enam hari terakhir.");
                    Scene("kafe_barista");
                    Show("kevin_barista", StageSlot.Center, CharacterId.Kevin);
                    yield return Say(CharacterId.Kevin, "Pesanan terakhir selesai. Waktunya pulang.");
                }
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
            else if (state.day == 4)
            {
                yield return Narrate("Ponsel Kevin berbunyi. Ada pesan dari Jonathan.");
                yield return Chat(CharacterId.Jonathan, "Vin, lu sibuk nggak?");
                yield return Chat(CharacterId.Kevin, "Kenapa?");
                yield return Chat(CharacterId.Jonathan, "Ke warnet yuk. Udah lama nggak mabar.");
                yield return Chat(CharacterId.Kevin, "Sekarang?");
                yield return Chat(CharacterId.Jonathan, "Iya lah. Mumpung masih siang.");
                yield return Chat(CharacterId.Kevin, "Yaudah, tunggu.");
            }
            else if (state.day == 5)
            {
                yield return Narrate("Ponsel Kevin berbunyi. Jonathan kembali mengirim pesan.");
                yield return Chat(CharacterId.Jonathan, "Vin, warnet nggak? Gue lagi butuh duo nih.");
                yield return Chat(CharacterId.Kevin, "Bentar doang tapi ya.");
                yield return Chat(CharacterId.Jonathan, "Aman, gas langsung!");
            }
            else
            {
                yield return Narrate("Jonathan mengirim pesan mengajak Kevin main ke warnet.");
                yield return Chat(CharacterId.Jonathan, "Vin, hari terakhir nih! Mabar dulu bentar yuk biar nggak stres!");
                yield return Chat(CharacterId.Kevin, "Gila lu, lagi mepet gini... yaudah deh, bentar doang.");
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
            else if (state.day == 4)
            {
                yield return Narrate("Kevin dan Jonathan bermain game bersama di warnet.");
                Show("jonathan_serius", StageSlot.Right, CharacterId.Jonathan);
                yield return Say(CharacterId.Jonathan, "WOI, VIN! BELAKANG LU!");
                Show("kevin_kesel", StageSlot.Left, CharacterId.Kevin);
                yield return Say(CharacterId.Kevin, "ANJIR, MANA?!");
                Show("jonathan_ketawa", StageSlot.Right, CharacterId.Jonathan);
                yield return Say(CharacterId.Jonathan, "HAHAHAHA! MATI LU!");
                yield return Say(CharacterId.Kevin, "Bacot banget lu.");
                Show("jonathan_senyum", StageSlot.Right, CharacterId.Jonathan);
                yield return Say(CharacterId.Jonathan, "Wkwkwk. Sekali-sekali refreshing, Vin. Jangan skripsi mulu.");
                Show("kevin", StageSlot.Left, CharacterId.Kevin);
                yield return Say(CharacterId.Kevin, "Iya, iya. Tapi abis ini gue pulang.");
                Show("jonathan_ketawa", StageSlot.Right, CharacterId.Jonathan);
                yield return Say(CharacterId.Jonathan, "Santai aja, semester empat belas.");
                Show("kevin_kesel", StageSlot.Left, CharacterId.Kevin);
                yield return Say(CharacterId.Kevin, "Mulai lagi lu.");
                Sfx("typing");
                yield return Narrate("Setelah beberapa match, Kevin akhirnya memutuskan untuk pulang.");
            }
            else if (state.day == 5)
            {
                Show("jonathan", StageSlot.Right, CharacterId.Jonathan);
                yield return Say(CharacterId.Jonathan, "Muka lu kok agak pucet, Vin? Begadang skripsi?");
                yield return Say(CharacterId.Kevin, "Semalam pas pulang gue kayak lihat sesuatu di jalanan dekat kos.");
                Show("jonathan_serius", StageSlot.Right, CharacterId.Jonathan);
                yield return Say(CharacterId.Jonathan, "Wih, serius lu? Jangan-jangan kuntilanak Bojongsoang tuh!");
                Show("kevin_kesel", StageSlot.Left, CharacterId.Kevin);
                yield return Say(CharacterId.Kevin, "Udah, nggak usah dibahas. Main aja.");
                Show("jonathan_ketawa", StageSlot.Right, CharacterId.Jonathan);
                yield return Say(CharacterId.Jonathan, "Wkwkwk, oke-oke, gas palo!");
                Sfx("typing");
                yield return Narrate("Kevin dan Jonathan bermain beberapa match bersama untuk mengalihkan pikiran sebelum akhirnya Kevin pulang ke kos.");
            }
            else
            {
                Show("jonathan_ketawa", StageSlot.Right, CharacterId.Jonathan);
                yield return Say(CharacterId.Jonathan, "Nah gitu dong, Vin! Santai bentar nggak bakal bikin dunia kiamat.");
                Show("kevin_kesel", StageSlot.Left, CharacterId.Kevin);
                yield return Say(CharacterId.Kevin, "Kalau gue beneran DO, lu yang tanggung jawab ya.");
                Show("jonathan_senyum", StageSlot.Right, CharacterId.Jonathan);
                yield return Say(CharacterId.Jonathan, "Wkwkwk, aman! Gas!");
                Sfx("typing");
                yield return Narrate("Kevin menghabiskan waktunya bermain bersama Jonathan sebelum akhirnya kembali ke kos.");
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
            else if (state.day == 4)
            {
                Bgm("casual", 1.0f);
                Scene("lorong_malam");
                Show("kevin_kos", StageSlot.Left, CharacterId.Kevin);
                Show("radit_nyengir", StageSlot.Right, CharacterId.Radit);
                yield return Narrate("Radit menghampiri Kevin di lorong kos.");
                yield return Say(CharacterId.Radit, "Vin! Keluar lu!");
                yield return Say(CharacterId.Kevin, "Apaan lagi, Dit?");
                yield return Say(CharacterId.Radit, "Karaoke yuk. Gue lagi pengen nyanyi.");
                Show("kevin_kos_kesel", StageSlot.Left, CharacterId.Kevin);
                yield return Say(CharacterId.Kevin, "Lagi?");
                Show("radit_ketawa", StageSlot.Right, CharacterId.Radit);
                yield return Say(CharacterId.Radit, "Yaelah, kapan lagi kita menikmati masa muda?");
                yield return Say(CharacterId.Kevin, "Masa muda lu berisik banget.");
                yield return Say(CharacterId.Radit, "WKWKWK. Udah, ikut aja!");
                Show("kevin_kos", StageSlot.Left, CharacterId.Kevin);
                yield return Say(CharacterId.Kevin, "Yaudah, bentar.");

                yield return stage.FadeBlack(true, 0.35f);
                Scene("kos_radit", 0.1f);
                Show("kevin_kos", StageSlot.Left, CharacterId.Kevin);
                Show("radit_nyengir", StageSlot.Right, CharacterId.Radit);
                yield return stage.FadeBlack(false, 0.35f);

                Sfx("karaoke");
                yield return Narrate("Kevin dan Radit bernyanyi bersama di area kos.");
                yield return Say(CharacterId.Radit, "WOI, VIN! IKUTAN NYANYI!");
                Show("kevin_kos_kesel", StageSlot.Left, CharacterId.Kevin);
                yield return Say(CharacterId.Kevin, "Gue nggak hafal lagunya!");
                Show("radit_ketawa", StageSlot.Right, CharacterId.Radit);
                yield return Say(CharacterId.Radit, "NGGAK ADA ALASAN!");
                yield return Say(CharacterId.Kevin, "Berisik banget lu, Dit!");
                yield return Narrate("Malam itu Kevin menghabiskan waktunya bersama Radit. Tanpa terasa, waktu sudah semakin larut.");
                Show("radit", StageSlot.Right, CharacterId.Radit);
                yield return Say(CharacterId.Radit, "Gila, udah malam aja.");
                Show("kevin_kos", StageSlot.Left, CharacterId.Kevin);
                yield return Say(CharacterId.Kevin, "Gue balik kamar dulu. Besok masih ada kerjaan.");
                Show("radit_nyengir", StageSlot.Right, CharacterId.Radit);
                yield return Say(CharacterId.Radit, "Oke, bro. Thanks udah nemenin.");
                yield return Say(CharacterId.Kevin, "Iya.");
            }
            else if (state.day == 5)
            {
                Bgm("casual", 1.0f);
                Scene("lorong_malam");
                Show("kevin_kos", StageSlot.Left, CharacterId.Kevin);
                Show("radit_nyengir", StageSlot.Right, CharacterId.Radit);
                yield return Narrate("Radit menyapa Kevin di lorong kos sambil membawa speaker.");
                yield return Say(CharacterId.Radit, "Vin! Muka lu tegang amat. Karaoke yuk biar rileks!");
                yield return Say(CharacterId.Kevin, "Besok udah hari terakhir, Dit.");
                Show("radit_ketawa", StageSlot.Right, CharacterId.Radit);
                yield return Say(CharacterId.Radit, "Justru sebelum hari terakhir harus santai bentar, Vin! Gratis ini.");
                Show("kevin_kos_senyum", StageSlot.Left, CharacterId.Kevin);
                yield return Say(CharacterId.Kevin, "Yaudah deh, bentar aja.");

                yield return stage.FadeBlack(true, 0.35f);
                Scene("kos_radit", 0.1f);
                Show("kevin_kos", StageSlot.Left, CharacterId.Kevin);
                Show("radit_ketawa", StageSlot.Right, CharacterId.Radit);
                yield return stage.FadeBlack(false, 0.35f);

                Sfx("karaoke");
                yield return Narrate("Seperti biasa, niat sebentar berubah menjadi larut malam. Kevin dan Radit bernyanyi hingga lupa waktu.");
                Show("kevin_kos", StageSlot.Left, CharacterId.Kevin);
                yield return Say(CharacterId.Kevin, "Udah, Dit. Gue balik kamar dulu, besok hari penting.");
                Show("radit_nyengir", StageSlot.Right, CharacterId.Radit);
                yield return Say(CharacterId.Radit, "Sip, Vin! Semangat buat besok!");
            }
            else
            {
                Bgm("casual", 1.0f);
                Scene("lorong_malam");
                Show("kevin_kos", StageSlot.Left, CharacterId.Kevin);
                Show("radit_nyengir", StageSlot.Right, CharacterId.Radit);
                yield return Narrate("Radit muncul di lorong kos sambil menenteng mikrofon.");
                yield return Say(CharacterId.Radit, "Vin! Malam terakhir minggu ini, masa nggak karaoke perpisahan dulu?");
                Show("kevin_kos_senyum", StageSlot.Left, CharacterId.Kevin);
                yield return Say(CharacterId.Kevin, "Yaudah deh, sekali ini aja.");

                yield return stage.FadeBlack(true, 0.35f);
                Scene("kos_radit", 0.1f);
                Show("kevin_kos_senyum", StageSlot.Left, CharacterId.Kevin);
                Show("radit_ketawa", StageSlot.Right, CharacterId.Radit);
                yield return stage.FadeBlack(false, 0.35f);

                Sfx("karaoke");
                yield return Narrate("Kevin dan Radit bernyanyi bersama melepas penat hingga larut malam. Kevin melupakan sejenak segala beban yang menunggunya esok hari.");
            }

            if (state.day < 6)
            {
                state.skipNextMorning = true;
                Toast("Karaoke Seru (Rp0) • Tidur larut — Slot 1 besok terlewat!", VNTheme.AccentAmber);
            }
            else
            {
                Toast("Karaoke Perpisahan (Rp0) • Slot terakhir selesai!", VNTheme.AccentAmber);
            }
            yield return Wait(0.9f);
        }
    }
}
