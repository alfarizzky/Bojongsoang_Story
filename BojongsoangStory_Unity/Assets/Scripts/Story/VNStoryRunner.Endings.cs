using System.Collections;
using UnityEngine;

namespace BojongsoangStory
{
    public partial class VNStoryRunner
    {
        // =====================================================================
        // DAY 7 — TIME SKIP, SPLASH ART & 6 FINAL ENDINGS (script_day7.docx)
        // =====================================================================

        private IEnumerator RunDay7Climax()
        {
            state.day = 7;
            state.currentSlot = 1;
            state.checkpointId = "day7";
            screens.SetHudVisible(false);

            // SCENE 0 — TRANSISI TIME SKIP (SEMUA ENDING)
            StopBgm(1.2f);
            Scene("black", 0.3f);
            yield return screens.ShowDayBanner("DAY 7", GameState.GetDaySubtitle(7), 2.0f);

            yield return Narrate("Beberapa minggu kemudian...");
            yield return Narrate("Batas akhir semester 14 telah berlalu. Segala kerja keras, pengorbanan waktu, dan pilihan yang diambil Kevin selama di Bojongsoang kini membuahkan hasilnya masing-masing.");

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

        // ENDING 1A — GOOD ENDING (Affection 50%, tanpa adegan melamar)
        private IEnumerator EndingGood()
        {
            Bgm("ending_good", 1.4f);
            stage.SetCinematicMode(StageCinematicMode.Celebration);
            SplashArt("splash_good_ending", 0.9f);
            yield return stage.FlashColor(new Color(1f, 0.97f, 0.88f, 0.70f), 0.10f, 0.06f, 0.50f);

            yield return Narrate("Setelah melewati perjuangan panjang di semester 14, Kevin akhirnya resmi dinyatakan lulus. Sidang skripsinya berjalan lancar, dan dosen pembimbing yang selama ini tegas akhirnya mengangguk puas.");
            yield return Narrate($"Tabungan hasil kerja kerasnya selama ini ({GameState.FormatRupiah(state.money)}) cukup untuk melunasi seluruh kebutuhan kos dan biaya administrasi kelulusan tanpa harus merasa terbebani.");
            yield return Narrate("Di luar ruangan, Alya menyambutnya dengan senyum paling hangat yang pernah Kevin lihat. Mereka merayakan kelulusan itu bersama dengan perasaan lega yang sulit dijelaskan dengan kata-kata.");

            yield return Say(CharacterId.Alya, "Selamat ya, Bub! Akhirnya kamu resmi lulus juga! Aku bangga banget sama kamu.");
            yield return Say(CharacterId.Kevin, "Makasih udah selalu nemenin dan sabar sama aku selama ini.");
            yield return Say(CharacterId.Alya, "Sekarang beban kamu udah lepas, Bub. Ayo kita mulai babak baru pelan-pelan bareng ya!");

            yield return Narrate("Kevin tersenyum tipis. Untuk pertama kalinya setelah sekian lama, masa depan tidak lagi terasa menakutkan. Perjuangannya di Bojongsoang ditutup dengan kemenangan yang utuh.");

            Bgm("chapter_complete", 1.0f);
            stage.SetCinematicMode(StageCinematicMode.None);
            screens.ShowEndingSummary(
                EndingType.Good,
                "GOOD ENDING — Akhirnya, Sarjana",
                "Kevin berhasil lulus dari semester 14 dengan keuangan aman dan merayakan kelulusannya bersama Alya."
            );
        }

        // ENDING 1B — GOOD ENDING TRUE (Affection 100%, bonus adegan melamar Alya)
        private IEnumerator EndingGoodProposal()
        {
            Bgm("ending_good", 1.4f);
            stage.SetCinematicMode(StageCinematicMode.Celebration);
            SplashArt("splash_good_ending", 0.9f);
            yield return stage.FlashColor(new Color(1f, 0.97f, 0.88f, 0.70f), 0.10f, 0.06f, 0.50f);

            yield return Narrate("Setelah melewati perjuangan panjang di semester 14, Kevin akhirnya resmi dinyatakan lulus. Sidang skripsinya berjalan lancar, dan dosen pembimbing yang selama ini tegas akhirnya mengangguk puas.");
            yield return Narrate($"Tabungan hasil kerja kerasnya selama ini ({GameState.FormatRupiah(state.money)}) cukup untuk melunasi seluruh kebutuhan kos dan biaya administrasi kelulusan tanpa harus merasa terbebani.");
            yield return Narrate("Di luar ruangan, Alya menyambutnya dengan senyum paling hangat yang pernah Kevin lihat. Mereka merayakan kelulusan itu bersama dengan perasaan lega yang sulit dijelaskan dengan kata-kata.");

            yield return Say(CharacterId.Alya, "Selamat ya, Bub! Akhirnya kamu resmi lulus juga! Aku bangga banget sama kamu.");
            yield return Say(CharacterId.Kevin, "Makasih udah selalu nemenin dan sabar sama aku selama ini.");

            // CABANG B — BONUS ADEGAN MELAMAR ALYA (Transisi Cahaya Romantis)
            yield return stage.FlashColor(new Color(1f, 0.90f, 0.96f, 0.88f), 0.14f, 0.10f, 0.60f);
            stage.SetCinematicMode(StageCinematicMode.Romance);
            SplashArt("splash_melamar", 0.85f);

            yield return Narrate("Setelah tawa mereka mereda, Kevin terdiam sejenak. Raut wajahnya yang biasanya cuek berubah menjadi jauh lebih serius.");
            yield return Say(CharacterId.Kevin, "Sekarang skripsi udah selesai, dan aku udah siap mulai hidup baru. Selama ini kamu satu-satunya orang yang selalu ada di samping aku.");
            yield return Say(CharacterId.Kevin, "Aku nggak mau cuma jalan bareng sampai sini aja. Kamu mau nggak... nikah sama aku?");
            yield return Say(CharacterId.Alya, "Bub... kamu serius?! Iya, aku mau! Tentu aja aku mau!");

            yield return Narrate("Dengan gelar sarjana di tangan, finansial yang aman, dan Alya yang menerima lamarannya, Kevin menutup kisahnya di Bojongsoang dengan akhir paling indah yang bisa ia impikan.");

            Bgm("chapter_complete", 1.0f);
            stage.SetCinematicMode(StageCinematicMode.None);
            screens.ShowEndingSummary(
                EndingType.GoodProposal,
                "GOOD ENDING (TRUE) — Akhirnya, Sarjana & Awal Selamanya",
                "Kevin lulus dari semester 14, keuangan aman, dan melamar Alya sebagai awal babak baru hidup mereka (Bonus Affection 100%)."
            );
        }

        // ENDING 2 — SUCCESS COMES AT A COST
        private IEnumerator EndingSuccessAtACost()
        {
            Bgm("ending_bad", 1.4f);
            SplashArt("splash_success_cost");

            yield return Narrate($"Kevin berhasil menyelesaikan skripsinya tepat sebelum batas akhir semester 14 dan resmi dinyatakan lulus. Kondisi keuangannya pun aman—seluruh biaya kos dan administrasi kelulusan terbayar lunas dari hasil kerjanya ({GameState.FormatRupiah(state.money)}).");
            yield return Narrate("Di atas kertas, Kevin berhasil memenangkan segalanya. Namun di tengah keramaian perayaan kelulusan, ia hanya berdiri sendirian.");
            yield return Narrate("Hubungannya dengan Alya telah benar-benar berakhir. Setelah terus-menerus diabaikan dan tidak pernah mendapat ruang di tengah kesibukan Kevin, Alya akhirnya memilih pergi dari hidupnya.");
            yield return Narrate("Kevin menatap berkas kelulusannya dalam diam. Ia berhasil meraih gelar dan keamanan finansial, tetapi harus membayarnya dengan kehilangan orang yang paling tulus mendukungnya.");

            yield return stage.FadeBlack(true, 0.5f);
            screens.ShowEndingSummary(
                EndingType.SuccessAtACost,
                "SUCCESS COMES AT A COST — Berdiri Sendirian di Puncak",
                "Kevin berhasil lulus dan kondisi finansialnya aman, namun hubungannya dengan Alya berakhir."
            );
            yield return stage.FadeBlack(false, 0.25f);
        }

        // ENDING 3 — A HUMBLE NEW BEGINNING
        private IEnumerator EndingHumbleNewBeginning()
        {
            Bgm("ending_warm", 1.4f);
            SplashArt("splash_humble_beginning");

            yield return Narrate("Kevin berhasil menuntaskan skripsinya dan resmi lulus dari semester 14. Beban kuliah yang menghantuinya bertahun-tahun akhirnya berakhir.");
            yield return Narrate($"Meski begitu, kondisi keuangannya masih jauh dari kata aman. Tabungannya pas-pasan ({GameState.FormatRupiah(state.money)}), dan ia harus mulai berjuang dari nol lagi untuk menutup kebutuhan hidup pasca-lulus.");
            yield return Narrate("Sempat muncul rasa minder karena belum bisa memberikan perayaan yang layak, tetapi Alya tetap berdiri di sisinya tanpa sedikit pun mengeluh.");

            yield return Say(CharacterId.Alya, "Nggak apa-apa kok, Bub. Yang penting kamu udah lulus. Soal sisanya, kita mulai pelan-pelan dari nol bareng-bareng ya.");
            yield return Narrate("Hidup setelah kuliah memang belum langsung mudah, tetapi selama masih ada Alya di sampingnya, Kevin tahu ia punya alasan kuat untuk terus melangkah.");

            yield return stage.FadeBlack(true, 0.5f);
            screens.ShowEndingSummary(
                EndingType.HumbleNewBeginning,
                "A HUMBLE NEW BEGINNING — Mulai dari Nol, Bareng Kamu",
                "Kevin berhasil lulus dan hubungannya dengan Alya tetap bertahan; keduanya memulai kehidupan baru pelan-pelan dari nol."
            );
            yield return stage.FadeBlack(false, 0.25f);
        }

        // ENDING 4 — LULUS, TETAPI KEHILANGAN BANYAK HAL
        private IEnumerator EndingGraduatedWithLoss()
        {
            Bgm("ending_bad", 1.4f);
            SplashArt("splash_lulus_kehilangan");

            yield return Narrate("Kevin berhasil menyelamatkan status kuliahnya di detik-detik terakhir semester 14 dan akhirnya menyandang gelar sarjana.");
            yield return Narrate($"Namun tidak ada perayaan yang menantinya. Tabungannya menipis ({GameState.FormatRupiah(state.money)}) hingga menyisakan kekhawatiran baru soal biaya kos dan hidup bulan depan.");
            yield return Narrate("Lebih dari itu, hubungannya dengan Alya juga telah kandas. Karena selalu ditolak dan dikesampingkan, Alya memilih mengakhiri semuanya dan melangkah pergi.");
            yield return Narrate("Di kamar kos yang sepi, Kevin hanya menatap gelar yang baru diraihnya. Ia memang lulus, tetapi terlalu banyak hal berharga yang terlepas sepanjang perjalanan.");

            yield return stage.FadeBlack(true, 0.5f);
            screens.ShowEndingSummary(
                EndingType.GraduatedWithLoss,
                "LULUS, TETAPI KEHILANGAN BANYAK HAL — Gelar yang Hampa",
                "Kevin berhasil lulus dari semester 14, tetapi tabungannya menipis dan hubungannya dengan Alya berakhir."
            );
            yield return stage.FadeBlack(false, 0.25f);
        }

        // ENDING 5 — DROP OUT
        private IEnumerator EndingDropOut()
        {
            Bgm("ending_bad", 1.4f);
            SplashArt("splash_drop_out");

            yield return Narrate($"Batas akhir semester 14 telah lewat, sementara skripsi Kevin tidak pernah mencapai tahap selesai (terhenti di {state.thesis} persen). Meski di aspek lain ia masih sempat bertahan, tanpa skripsi yang tuntas tidak ada lagi perpanjangan waktu—status perkuliahannya resmi berakhir dengan keputusan Drop Out.");
            yield return Narrate("Tujuh tahun perjuangan di bangku kuliah runtuh begitu saja tanpa membawa pulang gelar sarjana. Rasa sesal dan kecewa menghantam Kevin dengan keras.");

            if (state.love >= GameConfig.TargetLoveGood)
            {
                yield return Narrate("Meski kecewa berat pada dirinya sendiri, Kevin tidak sepenuhnya sendirian. Alya tetap memilih bertahan di sisinya, menyemangatinya bahwa hidup tidak berhenti di ijazah dan mereka masih bisa mencari jalan baru bersama.");
            }
            else
            {
                yield return Narrate($"Hubungannya dengan Alya memang telah berakhir karena terus diabaikan, tetapi setidaknya tabungan sebesar {GameState.FormatRupiah(state.money)} yang ia kumpulkan masih memberi Kevin pegangan untuk melanjutkan kerja penuh waktu dan menata ulang hidupnya dari luar kampus.");
            }

            yield return stage.FadeBlack(true, 0.5f);
            screens.ShowEndingSummary(
                EndingType.DropOut,
                "DROP OUT — Batas Waktu Habis",
                "Kevin gagal menuntaskan skripsi di batas akhir semester 14 sehingga resmi Drop Out, namun masih memiliki pegangan dari tabungan atau dukungan Alya."
            );
            yield return stage.FadeBlack(false, 0.25f);
        }

        // ENDING 6 — THE WORST OUTCOME (Psychological Thriller Atmosphere)
        private IEnumerator EndingWorstOutcome()
        {
            Bgm("horror", 1.2f);
            stage.SetHorrorAtmosphere(true);
            stage.SetThrillerEffect(true);
            SplashArt("splash_the_worst_outcome", 0.9f);
            Sfx("heartbeat", 0.9f);

            yield return Narrate($"Semester 14 akhirnya berakhir. Namun, Kevin tidak berhasil menyelesaikan skripsinya (terhenti di {state.thesis} persen). Setelah melewati batas waktu yang diberikan, ia dinyatakan Drop Out.");
            yield return Narrate($"Kondisi keuangannya juga semakin memburuk. Uang yang dimilikinya ({GameState.FormatRupiah(state.money)}) tidak cukup untuk memenuhi kebutuhan kos dan biaya hidup ke depannya.");
            yield return Narrate("Sementara itu, hubungannya dengan Alya telah benar-benar berakhir. Setelah berkali-kali merasa diabaikan dan dikesampingkan, Alya memilih pergi meninggalkan Kevin.");

            Sfx("heartbeat", 1.0f);
            stage.TriggerShake(8f, 0.35f);
            yield return Narrate("Malam itu, ruang belajar kosnya terasa jauh lebih sempit dan dingin dari biasanya. Lampu meja berkedip redup, menyorot kertas skripsi yang berserakan di lantai dan layar laptop yang tak pernah tuntas.");
            yield return Narrate("Ponsel di atas meja tergeletak dengan layar gelap. Tidak ada satu pun pesan masuk. Tidak ada lagi yang bisa ia ajak bicara. Tidak ada lagi seseorang yang menunggunya pulang.");

            Sfx("stinger", 0.85f);
            yield return stage.FlashColor(new Color(0.05f, 0.0f, 0.02f, 0.85f), 0.08f, 0.12f, 0.55f);
            StopBgm(1.4f);
            yield return stage.FadeBlack(true, 0.85f);
            yield return Wait(0.6f);
            yield return stage.FadeBlack(false, 0.6f);

            yield return Narrate("Ruang belajar itu terbenam dalam sunyi yang mencekam. Semua perjuangan, harapan, dan kesempatan yang pernah ia miliki di Bojongsoang seakan padam begitu saja di balik pintu yang tertutup.");

            yield return stage.FadeBlack(true, 0.7f);
            stage.SetThrillerEffect(false);
            stage.SetHorrorAtmosphere(false);
            screens.ShowEndingSummary(
                EndingType.WorstOutcome,
                "THE WORST OUTCOME — Sunyi di Ruang Belajar",
                "Kevin resmi Drop Out, kondisi keuangannya tidak mencukupi kebutuhan kos, dan hubungannya dengan Alya berakhir."
            );
            yield return stage.FadeBlack(false, 0.25f);
        }
    }
}
