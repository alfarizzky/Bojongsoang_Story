using System.Collections;
using UnityEngine;

namespace BojongsoangStory
{
    public partial class VNStoryRunner
    {
        // =====================================================================
        // DAY 7 — EVALUASI & 6 ENDING FINAL (GDD v1.1 & MASTER NOTES BAB 9)
        // =====================================================================

        private IEnumerator RunDay7Climax()
        {
            state.day = 7;
            state.currentSlot = 1;
            state.checkpointId = "day7";
            screens.SetHudVisible(false);

            StopBgm(1.0f);
            yield return screens.ShowDayBanner("DAY 7", GameState.GetDaySubtitle(7), 2.0f);

            Bgm("daily", 1.2f);
            Scene("kamar_siang");
            Show("kevin_kos", StageSlot.Center, CharacterId.Kevin);

            yield return Narrate("Hari ketujuh akhirnya tiba. Matahari pagi menembus jendela kamar kos Kevin di Bojongsoang.");
            yield return Say(CharacterId.Kevin, "Enam hari penuh perjuangan... Hari ini adalah hari penentuan segalanya: kelulusan semester 14, kondisi keuangan, dan hubunganku dengan Alya.");
            yield return Narrate("Kevin menarik napas dalam-dalam, mengganti pakaian dengan kemeja kampus, lalu melangkah keluar menuju kampus.");

            EndingType result = state.EvaluateEnding();
            switch (result)
            {
                case EndingType.GoodProposal:
                    yield return EndingGoodProposal();
                    break;
                case EndingType.Good:
                    yield return EndingGood();
                    break;
                case EndingType.SuccessAtACost:
                    yield return EndingSuccessAtACost();
                    break;
                case EndingType.HumbleNewBeginning:
                    yield return EndingHumbleNewBeginning();
                    break;
                case EndingType.GraduatedWithLoss:
                    yield return EndingGraduatedWithLoss();
                    break;
                case EndingType.WorstOutcome:
                    yield return EndingWorstOutcome();
                    break;
                default:
                    yield return EndingDropOut();
                    break;
            }
        }

        // 1A. Good Ending (Bonus Melamar Alya — Affection 100%)
        private IEnumerator EndingGoodProposal()
        {
            Bgm("campus", 1.0f);
            Scene("kampus");
            Show("dosen", StageSlot.Right, CharacterId.Dosen);
            Show("kevin_skripsi_fokus", StageSlot.Left, CharacterId.Kevin);

            yield return Say(CharacterId.Dosen, "Kevin Nugraha... Setelah melalui sidang dan verifikasi revisi menyeluruh, dewan penguji memutuskan kamu dinyatakan LULUS dengan hasil memuaskan!");
            Show("kevin_skripsi", StageSlot.Left, CharacterId.Kevin);
            yield return Say(CharacterId.Kevin, "Terima kasih banyak, Pak! Terima kasih sudah membimbing saya hingga akhirnya lulus di semester 14 ini.");
            yield return Say(CharacterId.Dosen, "Selamat, Kevin. Konsistensimu selama seminggu terakhir akhirnya terbayar lunas.");

            Bgm("romance", 1.4f);
            Scene("toko_bunga_depan");
            Show("kevin_date", StageSlot.Center, CharacterId.Kevin);
            yield return Narrate($"Dengan gelar sarjana di tangan dan tabungan sebesar {GameState.FormatRupiah(state.money)} yang sudah aman untuk biaya kos serta administrasi sidang, Kevin mampir ke toko bunga yang pernah ia kunjungi bersama Alya.");

            Scene("toko_bunga_dalam");
            Show("kevin_date_senyum", StageSlot.Center, CharacterId.Kevin);
            yield return Say(CharacterId.Kevin, "Permisi Kak, saya mau pesan satu buket bunga warna putih dan peach yang paling cantik, ya.");
            yield return Narrate("Di saku blazer-nya, sebuah kotak cincin sederhana yang sudah ia siapkan dengan penuh keyakinan terasa hangat.");

            Scene("dating");
            Show("kevin_date_senyum", StageSlot.Left, CharacterId.Kevin);
            Show("alya_tawa", StageSlot.Right, CharacterId.Alya);

            yield return Say(CharacterId.Alya, "BUB!! Selamat ya atas kelulusannya!! Aku bangga banget sama kamu, akhirnya resmi jadi Sarjana Informatika!");
            yield return Say(CharacterId.Kevin, "Makasih banyak, Al. Aku nggak mungkin bisa sampai titik ini tanpa kamu yang selalu ada di sampingku.");

            yield return Narrate("Kevin menyerahkan buket bunga putih dan peach ke hadapan Alya.");
            Show("alya_senyum", StageSlot.Right, CharacterId.Alya);
            yield return Say(CharacterId.Alya, "Wah... kamu beneran ingat bunga favoritku?! Cantik banget, Bub...");

            Show("kevin_date", StageSlot.Left, CharacterId.Kevin);
            yield return Say(CharacterId.Kevin, "Al... selama tujuh hari terakhir ini aku belajar banyak hal. Soal tanggung jawab, soal berjuang, dan soal siapa orang yang paling ingin aku ajak melangkah ke masa depan.");

            Bgm("ending_good", 1.5f);
            yield return Narrate("Kevin membuka kotak cincin kecil di tangannya, lalu menatap mata Alya dengan tulus.");
            Show("kevin_date_senyum", StageSlot.Left, CharacterId.Kevin);
            yield return Say(CharacterId.Kevin, "Alya Kinanti... sekarang aku sudah lulus dan siap membangun masa depan yang lebih baik. Maukah kamu menikah denganku?");

            Show("alya_tawa", StageSlot.Right, CharacterId.Alya);
            yield return Narrate("Mata Alya berkaca-kaca haru, disusul senyum paling cerah yang pernah Kevin lihat.");
            yield return Say(CharacterId.Alya, "Iya, Bub... IYA!! Aku mau!!");

            yield return stage.FlashColor(new Color(1f, 1f, 1f, 0.85f), 0.1f, 0.08f, 0.4f);
            Scene("main_menu");
            yield return Narrate("Di sudut sederhana Bojongsoang tempat segala perjuangan dimulai, Kevin menutup babak kuliahnya dengan kemenangan sempurna—lulus, mandiri, dan melangkah menuju masa depan bersama Alya.");

            screens.ShowEndingSummary(
                EndingType.GoodProposal,
                "Good Ending — Wisuda & Lamaran",
                "Kevin berhasil lulus dari semester 14, kondisi keuangan aman, dan melamar Alya sebagai awal babak baru hidup mereka (Bonus Affection 100%)."
            );
        }

        // 1B. Good Ending (Tanpa Melamar — Affection 50%)
        private IEnumerator EndingGood()
        {
            Bgm("campus", 1.0f);
            Scene("kampus");
            Show("dosen", StageSlot.Right, CharacterId.Dosen);
            Show("kevin_skripsi_fokus", StageSlot.Left, CharacterId.Kevin);

            yield return Say(CharacterId.Dosen, "Selamat, Kevin. Seluruh revisimu tuntas 100 persen dan presentasi sidangmu berjalan baik. Kamu dinyatakan LULUS!");
            Show("kevin_skripsi", StageSlot.Left, CharacterId.Kevin);
            yield return Say(CharacterId.Kevin, "Alhamdulillah... Terima kasih banyak, Pak! Akhirnya perjuangan panjang ini selesai juga.");

            Bgm("ending_good", 1.4f);
            Scene("dating");
            Show("kevin_date_senyum", StageSlot.Left, CharacterId.Kevin);
            Show("alya_tawa", StageSlot.Right, CharacterId.Alya);

            yield return Say(CharacterId.Alya, "Selamat ya, Bub! Kamu beneran berhasil membuktikan kalau kamu bisa lulus dan mandiri!");
            yield return Say(CharacterId.Kevin, $"Iya, Al. Tabunganku sekarang juga sudah aman di angka {GameState.FormatRupiah(state.money)} untuk kos dan administrasi sidang. Beban di pundakku akhirnya terangkat.");

            Show("alya_senyum", StageSlot.Right, CharacterId.Alya);
            yield return Say(CharacterId.Alya, "Meski minggu ini kita sama-sama sibuk, aku senang banget kita masih bisa saling jaga dan merayakan kelulusan ini bareng.");
            Show("kevin_date_teasing", StageSlot.Left, CharacterId.Kevin);
            yield return Say(CharacterId.Kevin, "Ke depannya aku janji bakal punya lebih banyak waktu buat kamu, Al. Terima kasih sudah tetap percaya sama aku.");

            Scene("lorong_siang");
            Show("kevin_senyum", StageSlot.Center, CharacterId.Kevin);
            Show("radit_ketawa", StageSlot.Left, CharacterId.Radit);
            Show("jonathan_senyum", StageSlot.Right, CharacterId.Jonathan);
            yield return Narrate("Sore itu terasa begitu cerah di Bojongsoang. Bersama Radit, Jonathan, dan Alya yang ikut merayakan kelulusannya, Kevin resmi meninggalkan status mahasiswa semester 14 dengan kepala tegak.");

            screens.ShowEndingSummary(
                EndingType.Good,
                "Good Ending",
                "Kevin berhasil lulus dari semester 14 dengan keuangan aman dan merayakan kelulusannya bersama Alya."
            );
        }

        // 2. Success Comes at a Cost (Putus via narasi tanpa chat)
        private IEnumerator EndingSuccessAtACost()
        {
            Bgm("campus", 1.0f);
            Scene("kampus");
            Show("dosen", StageSlot.Right, CharacterId.Dosen);
            Show("kevin_skripsi_fokus", StageSlot.Left, CharacterId.Kevin);

            yield return Say(CharacterId.Dosen, "Kevin, seluruh revisimu sudah memenuhi syarat dan sidangmu berhasil. Kamu resmi dinyatakan LULUS.");
            Show("kevin_skripsi", StageSlot.Left, CharacterId.Kevin);
            yield return Say(CharacterId.Kevin, "Terima kasih banyak, Pak.");

            Bgm("ending_bad", 1.4f);
            Scene("kamar_malam");
            Show("kevin_kos", StageSlot.Center, CharacterId.Kevin);

            yield return Narrate($"Malam setelah kelulusan, Kevin kembali ke kamar kosnya. Di atas meja tersimpan map kelulusan yang sudah lama ia impikan, dan saldo rekeningnya sebesar {GameState.FormatRupiah(state.money)} lebih dari cukup untuk melunasi kos serta biaya administrasi sidang.");
            yield return Narrate("Namun, kamar itu terasa jauh lebih sunyi dari biasanya. Tidak ada perayaan hangat, dan tidak ada lagi sosok Alya di sisinya.");
            yield return Narrate("Hubungan Kevin dengan Alya telah berakhir. Terlalu sering menunda dan menolak meluangkan waktu membuat jarak di antara mereka tak lagi bisa dijembatani.");
            Show("kevin_kos_kesel", StageSlot.Center, CharacterId.Kevin);
            yield return Say(CharacterId.Kevin, "Aku berhasil lulus... dan keuanganku aman. Tapi ternyata, tidak semua hal bisa dipertahankan bersamaan.");
            yield return Narrate("Kevin menatap gelapnya langit Bojongsoang dari jendela kamar. Kesuksesan itu memang berhasil ia raih, tetapi dengan harga yang sangat mahal.");

            screens.ShowEndingSummary(
                EndingType.SuccessAtACost,
                "Success Comes at a Cost",
                "Kevin berhasil lulus dari semester 14 dan kondisi finansialnya aman, namun hubungannya dengan Alya berakhir."
            );
        }

        // 3. A Humble New Beginning
        private IEnumerator EndingHumbleNewBeginning()
        {
            Bgm("campus", 1.0f);
            Scene("kampus");
            Show("dosen", StageSlot.Right, CharacterId.Dosen);
            Show("kevin_skripsi_fokus", StageSlot.Left, CharacterId.Kevin);

            yield return Say(CharacterId.Dosen, "Selamat, Kevin. Skripsimu sudah tuntas 100 persen dan kamu dinyatakan LULUS di batas akhir semester 14 ini.");
            Show("kevin_skripsi", StageSlot.Left, CharacterId.Kevin);
            yield return Say(CharacterId.Kevin, "Alhamdulillah... Terima kasih banyak atas bimbingannya selama ini, Pak.");

            Bgm("romance", 1.4f);
            Scene("dating");
            Show("kevin_date", StageSlot.Left, CharacterId.Kevin);
            Show("alya_senyum", StageSlot.Right, CharacterId.Alya);

            yield return Narrate($"Sore itu Kevin bertemu Alya untuk merayakan kelulusannya secara sederhana. Meski lega akhirnya resmi lulus, pikiran Kevin sempat berat melihat saldo tabungannya yang hanya tersisa {GameState.FormatRupiah(state.money)}—belum mencapai target ideal untuk biaya kos dan administrasi.");
            yield return Say(CharacterId.Alya, "Selamat ya, Bub! Kamu berhasil nyelesain skripsi kamu sampai garis finis!");
            yield return Say(CharacterId.Kevin, "Makasih, Al... Jujur, kondisi keuanganku sekarang masih pas-pasan banget. Habis ini aku harus kerja lebih keras lagi buat nutup kebutuhan dari nol.");
            Show("alya_tawa", StageSlot.Right, CharacterId.Alya);
            yield return Say(CharacterId.Alya, "Nggak apa-apa kok, Bub! Yang penting kamu udah lulus dan kita masih sama-sama di sini.");
            Show("alya_senyum", StageSlot.Right, CharacterId.Alya);
            yield return Say(CharacterId.Alya, "Pelan-pelan aja, kita mulai semuanya dari nol bareng-bareng ya.");
            Show("kevin_date_senyum", StageSlot.Left, CharacterId.Kevin);
            yield return Say(CharacterId.Kevin, "Iya, Al. Makasih udah selalu ada buat aku.");
            yield return Narrate("Meski dompetnya masih tipis, Kevin melangkah ke babak hidup yang baru dengan hati hangat—karena ia tahu ia tidak berjalan sendirian.");

            screens.ShowEndingSummary(
                EndingType.HumbleNewBeginning,
                "A Humble New Beginning",
                "Kevin berhasil lulus dan hubungannya dengan Alya tetap bertahan, namun keuangannya pas-pasan; keduanya memulai hidup baru pelan-pelan dari nol."
            );
        }

        // 4. Lulus, tetapi Kehilangan Banyak Hal (Putus via narasi tanpa chat)
        private IEnumerator EndingGraduatedWithLoss()
        {
            Bgm("campus", 1.0f);
            Scene("kampus");
            Show("dosen", StageSlot.Right, CharacterId.Dosen);
            Show("kevin_skripsi_fokus", StageSlot.Left, CharacterId.Kevin);

            yield return Say(CharacterId.Dosen, "Kevin, sidangmu selesai dan kamu dinyatakan LULUS dari semester 14.");
            yield return Say(CharacterId.Kevin, "Terima kasih, Pak...");

            Bgm("ending_bad", 1.5f);
            Scene("kamar_malam");
            Show("kevin_kos", StageSlot.Center, CharacterId.Kevin);

            yield return Narrate("Kevin akhirnya resmi terbebas dari bayang-bayang Drop Out. Namun, kelegaan itu tidak bertahan lama begitu ia kembali ke kamar kosnya.");
            yield return Narrate($"Tabungannya yang hanya tersisa {GameState.FormatRupiah(state.money)} tidak mencukupi target biaya kos dan administrasi sidang, membuatnya harus segera mencari pinjaman atau pekerjaan tambahan.");
            yield return Narrate("Lebih pahit lagi, hubungannya dengan Alya juga telah berakhir. Sikapnya yang terus mengabaikan waktu bersama membuat Alya memilih mengakhiri semuanya.");
            Show("kevin_kos_kesel", StageSlot.Center, CharacterId.Kevin);
            yield return Say(CharacterId.Kevin, "Skripsi akhirnya selesai... tapi kenapa rasanya semuanya justru terasa kosong begini?");
            yield return Narrate("Kevin duduk terdiam di kamar kos yang sunyi. Ia memang berhasil lulus, tetapi harus kehilangan banyak hal berharga di sepanjang perjalanannya.");

            screens.ShowEndingSummary(
                EndingType.GraduatedWithLoss,
                "Lulus, tetapi Kehilangan Banyak Hal",
                "Kevin berhasil lulus dari semester 14, tetapi kondisi keuangannya menipis dan hubungannya dengan Alya berakhir."
            );
        }

        // 5. Drop Out (Jika Love 0%, putus via narasi tanpa chat)
        private IEnumerator EndingDropOut()
        {
            Bgm("drama", 1.2f);
            Scene("kampus");
            Show("dosen_kesel", StageSlot.Right, CharacterId.Dosen);
            Show("kevin_skripsi_fokus", StageSlot.Left, CharacterId.Kevin);

            yield return Say(CharacterId.Dosen, $"Kevin... Progres skripsimu baru {state.thesis} persen sementara batas akhir pendaftaran sidang semester 14 sudah ditutup hari ini.");
            Show("dosen_teriak", StageSlot.Right, CharacterId.Dosen);
            yield return Say(CharacterId.Dosen, "Saya sudah berkali-kali mengingatkan kamu untuk tidak menunda-nunda!");
            Show("dosen", StageSlot.Right, CharacterId.Dosen);
            yield return Say(CharacterId.Dosen, "Dengan sangat berat hati, pihak kampus tidak lagi bisa memperpanjang masa studimu. Kamu resmi dinyatakan Drop Out.");

            Bgm("ending_bad", 1.4f);
            yield return Narrate("Langkah Kevin terasa gontai saat meninggalkan ruang bimbingan. Perjuangan panjangnya di kampus akhirnya harus terhenti sebelum garis finis.");

            bool hasLove = state.love >= GameConfig.TargetLoveGood;
            bool hasMoney = state.money >= GameConfig.TargetMoney;

            if (hasLove && hasMoney)
            {
                Scene("dating");
                Show("kevin", StageSlot.Left, CharacterId.Kevin);
                Show("alya_senyum", StageSlot.Right, CharacterId.Alya);
                yield return Narrate($"Meski pukulan itu sangat berat, Kevin tidak benar-benar jatuh sendirian. Tabungannya sebesar {GameState.FormatRupiah(state.money)} masih cukup menjadi pegangan hidup sementara, dan Alya tetap setia mendampinginya.");
                yield return Say(CharacterId.Alya, "Nggak apa-apa, Bub... Ini bukan akhir dari segalanya. Kamu masih punya kemampuan, dan aku masih ada di sini nemenin kamu bangkit lagi.");
                Show("kevin_senyum", StageSlot.Left, CharacterId.Kevin);
                yield return Say(CharacterId.Kevin, "Makasih banyak, Al... Aku nggak akan nyerah sampai di sini.");
            }
            else if (hasLove)
            {
                Scene("dating");
                Show("kevin", StageSlot.Left, CharacterId.Kevin);
                Show("alya_senyum", StageSlot.Right, CharacterId.Alya);
                yield return Narrate($"Saldo tabungannya yang hanya {GameState.FormatRupiah(state.money)} membuatnya cemas memikirkan hari esok setelah resmi Drop Out. Namun, kehadiran Alya yang tetap bertahan di sisinya menjadi satu-satunya pegangan yang menguatkan Kevin.");
                yield return Say(CharacterId.Alya, "Jangan nyalahin diri sendiri terus ya, Bub. Pelan-pelan kita cari jalan keluar bareng-bareng. Aku percaya kamu masih bisa bangkit.");
                yield return Say(CharacterId.Kevin, "Makasih, Al... Untung masih ada kamu.");
            }
            else
            {
                Scene("kamar_malam");
                Show("kevin_kos", StageSlot.Center, CharacterId.Kevin);
                yield return Narrate("Kevin kembali ke kamar kosnya dengan langkah berat. Selain resmi Drop Out dari kampus, hubungannya dengan Alya juga telah berakhir karena jarak dan waktu yang tak pernah ia sisihkan.");
                yield return Narrate($"Satu-satunya pegangan yang masih tersisa hanyalah tabungan sebesar {GameState.FormatRupiah(state.money)} dari kerja kerasnya selama ini—cukup untuk menyambung hidup sementara sambil memikirkan langkah baru di luar bangku kuliah.");
                yield return Say(CharacterId.Kevin, "Semuanya memang nggak berjalan sesuai rencana... Setidaknya masih ada tabungan ini buat mulai dari awal lagi.");
            }

            screens.ShowEndingSummary(
                EndingType.DropOut,
                "Drop Out",
                "Kevin gagal menyelesaikan skripsi di batas akhir semester 14 sehingga resmi Drop Out, namun masih memiliki pegangan dari tabungan atau dukungan Alya."
            );
        }

        // 6. The Worst Outcome (Putus via narasi tanpa chat)
        private IEnumerator EndingWorstOutcome()
        {
            Bgm("drama", 1.2f);
            Scene("kampus");
            Show("dosen_kesel", StageSlot.Right, CharacterId.Dosen);
            Show("kevin_skripsi_fokus", StageSlot.Left, CharacterId.Kevin);

            yield return Say(CharacterId.Dosen, $"Kevin, batas akhir semester 14 telah lewat dan progres skripsimu masih terhenti di angka {state.thesis} persen.");
            Show("dosen_teriak", StageSlot.Right, CharacterId.Dosen);
            yield return Say(CharacterId.Dosen, "Tidak ada lagi toleransi perpanjangan waktu. Mulai hari ini, status kemahasiswaanmu resmi dinyatakan Drop Out!");

            Bgm("ending_bad", 1.5f);
            Scene("kamar_malam");
            Show("kevin_kos_kesel", StageSlot.Center, CharacterId.Kevin);

            yield return Narrate("Malam di Hari ke-7 terasa begitu dingin dan menekan. Di kamar kos yang gelap, Kevin duduk terdiam menatap kenyataan pahit yang datang bersamaan.");
            yield return Narrate("Ia resmi Drop Out dari kampus setelah bertahun-tahun bertahan hingga semester 14.");
            yield return Narrate($"Saldo tabungannya yang hanya tersisa {GameState.FormatRupiah(state.money)} bahkan tidak mencukupi untuk menutup biaya kos dan kebutuhan hidup bulan depan.");
            yield return Narrate("Dan di tengah semua keterpurukan itu, hubungannya dengan Alya juga telah berakhir. Tak ada lagi tempat bersandar di saat ia paling membutuhkannya.");
            Show("kevin_kos", StageSlot.Center, CharacterId.Kevin);
            yield return Say(CharacterId.Kevin, "Skripsi gagal... uang nggak cukup... dan Alya pun sudah pergi. Andai dari awal aku bisa mengatur hidupku dengan lebih baik...");
            yield return Narrate("Lampu kamar kos meredup. Di sudut Bojongsoang yang sunyi, Kevin harus menghadapi konsekuensi terberat dari setiap pilihan yang ia ambil.");

            screens.ShowEndingSummary(
                EndingType.WorstOutcome,
                "The Worst Outcome",
                "Kevin resmi Drop Out, kondisi finansial tidak mencukupi untuk kebutuhan kos, dan hubungannya dengan Alya berakhir."
            );
        }
    }
}
