using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BojongsoangStory
{
    public partial class VNStoryRunner
    {
        // =====================================================================
        // DAY 1 — SCENE 1-5 & PENUTUP MALAM
        // =====================================================================

        private IEnumerator EventDay1Morning()
        {
            Bgm("daily", 1.0f);
            Scene("kamar_malam");
            Show("kevin_kos", StageSlot.Center, CharacterId.Kevin);

            yield return Narrate("Kevin terbangun di kamar kos yang sederhana, dengan lampu kamar yang belum menyala.");
            yield return Say(CharacterId.Kevin, "Ugh... udah pagi aja.");
            Show("kevin_kos_kesel", StageSlot.Center, CharacterId.Kevin);
            yield return Say(CharacterId.Kevin, "Semester 14, tapi skripsi masih belum kelar-kelar.");

            Scene("belajar_siang");
            Show("kevin_kos", StageSlot.Left, CharacterId.Kevin);
            yield return Narrate("Kevin menyalakan lampu dan melihat laptopnya yang masih menampilkan dokumen skripsi.");
            yield return Say(CharacterId.Kevin, "Yah, mau nggak mau harus mulai dikerjain.");

            // SCENE 2 — PESAN DOSEN PEMBIMBING
            Sfx("notif");
            yield return Narrate("Ponsel Kevin berbunyi. Ada pesan masuk dari dosen pembimbing.");
            yield return Chat(CharacterId.Dosen, "Kevin, bagaimana perkembangan revisi skripsi kamu?");
            yield return Chat(CharacterId.Dosen, "Saya harap minggu ini sudah ada perkembangan yang signifikan. Jangan terus menunda.");
            Show("kevin_kos_kesel", StageSlot.Left, CharacterId.Kevin);
            yield return Say(CharacterId.Kevin, "Astaga, baru juga bangun.");
            Show("kevin_kos", StageSlot.Left, CharacterId.Kevin);
            yield return Chat(CharacterId.Kevin, "Baik, Pak. Akan segera saya kerjakan.");
            EndChat();

            // SCENE 3 — CHAT ALYA
            Scene("kamar_siang");
            Show("kevin_kos", StageSlot.Left, CharacterId.Kevin);
            Sfx("notif");
            yield return Narrate("Kevin menerima pesan dari Alya.");
            yield return Chat(CharacterId.Alya, "Pagiii, Bub! Udah bangun belum?");
            yield return Chat(CharacterId.Kevin, "Udah. Kenapa?");
            yield return Chat(CharacterId.Alya, "Wkwk, tumben pagi-pagi udah bangun.");
            yield return Chat(CharacterId.Alya, "Jangan lupa sarapan ya, Bub. Jangan cuma mikirin skripsi terus.");
            yield return Chat(CharacterId.Kevin, "Iya, nanti aku cari makan.");
            yield return Chat(CharacterId.Alya, "Semangat yaaa, Bub. Aku percaya kamu bisa!");
            Show("kevin_kos_senyum", StageSlot.Left, CharacterId.Kevin);
            yield return Chat(CharacterId.Kevin, "Makasih.");
            EndChat();
            yield return Narrate("Kevin meletakkan ponselnya dan bersiap menjalani hari.");

            // SCENE 4 — DEPAN KOS (RADIT)
            Scene("lorong_siang");
            Sfx("door");
            Show("kevin_kos", StageSlot.Left, CharacterId.Kevin);
            Show("radit_nyengir", StageSlot.Right, CharacterId.Radit);

            yield return Narrate("Kevin keluar kamar dan bertemu Radit, tetangga kosnya yang sedang bernyanyi.");
            yield return Say(CharacterId.Radit, "WOOO... hidup mahasiswa!");
            Show("kevin_kos_kesel", StageSlot.Left, CharacterId.Kevin);
            yield return Say(CharacterId.Kevin, "Berisik banget, Dit. Pagi-pagi udah konser aja.");
            Show("radit_ketawa", StageSlot.Right, CharacterId.Radit);
            yield return Say(CharacterId.Radit, "Wkwkwk, biar hidup lu nggak suram-suram amat, Vin.");
            Show("kevin_kos", StageSlot.Left, CharacterId.Kevin);
            yield return Say(CharacterId.Kevin, "Emang hidup gue kenapa?");
            Show("radit_nyengir", StageSlot.Right, CharacterId.Radit);
            yield return Say(CharacterId.Radit, "Semester 14, bro. Skripsi kapan kelar?");
            yield return Say(CharacterId.Kevin, "Iyee, ntar gue kelarin.");
            Show("radit_ketawa", StageSlot.Right, CharacterId.Radit);
            yield return Say(CharacterId.Radit, "Wkwkwk, yaudah. Semangat, calon sarjana!");
            Show("kevin_kos_senyum", StageSlot.Left, CharacterId.Kevin);
            yield return Say(CharacterId.Kevin, "Iye, iye.");

            // SCENE 5 — TUTORIAL AKTIVITAS
            Scene("kamar_siang");
            Show("kevin_kos", StageSlot.Center, CharacterId.Kevin);
            yield return Narrate("Sebagai mahasiswa semester 14 yang harus menyelesaikan skripsi (100%), mengumpulkan minimal Rp400.000 untuk biaya kos dan sidang, serta menjaga hubungannya dengan Alya, Kevin harus mengatur waktunya dengan baik.");
            yield return Narrate("Setiap hari (Day 1–Day 6), Kevin memiliki dua slot aktivitas: Slot 1 (pagi hingga siang) dan Slot 2 (sore hingga malam). Aktivitas yang sama boleh dipilih kembali di kedua slot.");
            yield return Narrate("Warnet hanya tersedia di Slot 1 (-Rp30.000), sedangkan Karaoke hanya di Slot 2 (gratis, tetapi membuat Slot 1 besok hangus karena bangun kesiangan).");
        }

        private IEnumerator EventDay1Night()
        {
            Bgm("night", 1.2f);
            Scene("kamar_malam");
            Show("kevin_kos", StageSlot.Left, CharacterId.Kevin);
            Sfx("notif");

            yield return Narrate("Setelah menyelesaikan dua aktivitasnya, Kevin kembali ke kamar kos. Ia melihat ponselnya dan menemukan sebuah pesan dari Alya.");
            yield return Chat(CharacterId.Alya, "Bub, hari ini gimana? Capek?");
            yield return Chat(CharacterId.Kevin, "Lumayan. Biasa aja.");
            yield return Chat(CharacterId.Alya, "Jangan terlalu dipaksain ya, Bub. Istirahat yang cukup.");
            yield return Chat(CharacterId.Kevin, "Iya. Kamu juga jangan tidur terlalu malam.");
            yield return Chat(CharacterId.Alya, "Hehe, iya. Good night, Bub!");
            Show("kevin_kos_senyum", StageSlot.Left, CharacterId.Kevin);
            yield return Chat(CharacterId.Kevin, "Good night.");
            EndChat();

            Show("kevin_kos", StageSlot.Center, CharacterId.Kevin);
            yield return Narrate("Kevin meletakkan ponselnya dan kembali melihat laptop yang masih berada di atas meja.");
            yield return Say(CharacterId.Kevin, "Besok masih banyak yang harus gue kerjain.");
            yield return Narrate("Dengan segala tanggung jawab yang harus diselesaikan, Kevin akhirnya memejamkan matanya.");
        }

        // =====================================================================
        // DAY 2 — AJAKAN DATE 1, DATE 1 (SLOT 2), DAN PENUTUP MALAM
        // =====================================================================

        private IEnumerator EventDay2Invite()
        {
            Bgm("daily", 1.0f);
            Scene("kamar_siang");
            Show("kevin_kos", StageSlot.Left, CharacterId.Kevin);
            Sfx("notif");

            yield return Narrate("Ponsel Kevin berbunyi. Ada pesan masuk dari Alya.");
            yield return Chat(CharacterId.Alya, "Pagiii, Bub!");
            yield return Chat(CharacterId.Kevin, "Pagi.");
            yield return Chat(CharacterId.Alya, "Kamu hari ini sibuk nggak?");
            yield return Chat(CharacterId.Kevin, "Kenapa emangnya?");
            yield return Chat(CharacterId.Alya, "Aku pengen ngajak kamu keluar, Bub.");
            yield return Chat(CharacterId.Kevin, "Ke mana?");
            yield return Chat(CharacterId.Alya, "Makan bareng aja. Udah lama banget kita nggak punya waktu berdua.");
            yield return Chat(CharacterId.Alya, "Kamu mau nggak?");

            bool canPay = state.CanAfford(GameConfig.CostDate);
            if (!canPay)
            {
                Show("kevin_kos_kesel", StageSlot.Left, CharacterId.Kevin);
                yield return Say(CharacterId.Kevin, $"Aduh... uangku sekarang cuma {GameState.FormatRupiah(state.money)}, belum cukup Rp30.000 buat biaya date...");
            }

            int choice = 1;
            var opts = new List<ChoiceOption>
            {
                new ChoiceOption(
                    "Menerima ajakan Date Alya",
                    canPay ? "Biaya -Rp30.000 saat Date di Slot 2  •  +30% Love Meter" : "Uang tidak mencukupi (butuh minimal Rp30.000)",
                    VNTheme.AccentRose,
                    canPay
                ),
                new ChoiceOption(
                    "Menolak ajakan Alya — Fokus aktivitas lain",
                    "-20% Love Meter  •  Slot 2 tetap tersedia untuk aktivitas reguler",
                    VNTheme.AccentSky,
                    true
                )
            };

            yield return dialogue.ShowChoices($"Bagaimana jawabanmu untuk Alya? (Saldo: {GameState.FormatRupiah(state.money)})", opts, idx => choice = idx);

            if (choice == 0)
            {
                state.date1Accepted = true;
                state.dateScheduledToday = true;
                Show("kevin_kos_senyum", StageSlot.Left, CharacterId.Kevin);
                yield return Chat(CharacterId.Kevin, "Boleh. Nanti sore ya?");
                Sfx("notif");
                yield return Chat(CharacterId.Alya, "Serius? Hehehe, oke, Bub!");
                yield return Chat(CharacterId.Alya, "Kalau gitu nanti aku kabarin lagi.");
                yield return Chat(CharacterId.Kevin, "Iya.");

                state.AddLove(GameConfig.RewardDateLove);
                Toast($"Ajakan Date 1 Diterima! • +30% Love Meter (Slot 2 untuk Date)", VNTheme.AccentRose);
                yield return Wait(0.8f);
            }
            else
            {
                state.date1Accepted = false;
                state.dateScheduledToday = false;
                Bgm("drama", 0.8f);
                Show("kevin_kos", StageSlot.Left, CharacterId.Kevin);
                yield return Chat(CharacterId.Kevin, "Maaf ya, hari ini kayaknya aku masih ada kerjaan.");
                Sfx("notif");
                yield return Chat(CharacterId.Alya, "Ohh, nggak apa-apa kok, Bub.");
                yield return Chat(CharacterId.Alya, "Semangat ya buat kerjaannya!");
                yield return Chat(CharacterId.Kevin, "Iya, makasih.");

                state.AddLove(GameConfig.PenaltyDateLove);
                Toast("Ajakan Date Ditolak • -20% Love Meter (Slot 2 tetap bebas)", VNTheme.AccentDanger);
                yield return Wait(0.8f);
            }

            EndChat();
        }

        private IEnumerator EventDay2Date1()
        {
            Bgm("romance", 1.2f);
            Scene("dating");
            Show("kevin_date", StageSlot.Left, CharacterId.Kevin);
            Show("alya_tawa", StageSlot.Right, CharacterId.Alya);

            yield return Narrate("Sore itu Kevin bertemu Alya di sebuah kafe di sekitar Bojongsoang.");
            yield return Say(CharacterId.Alya, "Haloo, Bub!");
            Show("kevin_date_senyum", StageSlot.Left, CharacterId.Kevin);
            yield return Say(CharacterId.Kevin, "Halo. Udah lama nunggu?");
            Show("alya_senyum", StageSlot.Right, CharacterId.Alya);
            yield return Say(CharacterId.Alya, "Enggak kok, aku baru sampai.");
            Show("kevin_date", StageSlot.Left, CharacterId.Kevin);
            yield return Say(CharacterId.Kevin, "Mau pesan apa?");
            Show("alya", StageSlot.Right, CharacterId.Alya);
            yield return Say(CharacterId.Alya, "Hmm... kayaknya aku mau pesan ini aja.");

            yield return Narrate("Mereka memesan makanan dan mulai mengobrol sambil menunggu pesanan datang.");
            yield return Say(CharacterId.Alya, "Ngomong-ngomong, skripsi kamu gimana, Bub?");
            yield return Say(CharacterId.Kevin, "Masih banyak revisi.");
            Show("alya_senyum", StageSlot.Right, CharacterId.Alya);
            yield return Say(CharacterId.Alya, "Semangat ya, Bub. Aku tahu kamu pasti bisa.");
            Show("kevin_date_senyum", StageSlot.Left, CharacterId.Kevin);
            yield return Say(CharacterId.Kevin, "Iya, aku usahain.");
            Show("alya", StageSlot.Right, CharacterId.Alya);
            yield return Say(CharacterId.Alya, "Jangan lupa jaga kesehatan juga. Aku nggak mau kamu sampai sakit gara-gara terlalu sibuk.");
            Show("kevin_date_teasing", StageSlot.Left, CharacterId.Kevin);
            yield return Say(CharacterId.Kevin, "Iya, bawel.");
            Show("alya_tawa", StageSlot.Right, CharacterId.Alya);
            yield return Say(CharacterId.Alya, "Hahaha! Aku kan cuma perhatian.");

            Show("kevin_date_senyum", StageSlot.Left, CharacterId.Kevin);
            Show("alya_senyum", StageSlot.Right, CharacterId.Alya);
            yield return Narrate("Sore itu mereka menghabiskan waktu bersama. Untuk sementara, Kevin bisa melupakan kesibukannya dan menikmati waktu bersama Alya.");

            state.AddMoney(-GameConfig.CostDate);
            Sfx("cash");
            Toast($"Date 1 Selesai! • Biaya -Rp30.000  (Love Meter: {state.love}%)", VNTheme.AccentRose);
            yield return Wait(0.9f);
        }

        private IEnumerator EventDay2Night()
        {
            Bgm("night", 1.2f);
            Scene("kamar_malam");
            Show("kevin_kos", StageSlot.Left, CharacterId.Kevin);

            yield return Narrate("Setelah menjalani aktivitasnya hari ini, Kevin kembali ke kamar kos dan merebahkan tubuhnya di atas kasur.");
            Sfx("notif");

            if (state.date1Accepted)
            {
                yield return Chat(CharacterId.Alya, "Makasih ya, Bub, udah mau luangin waktu hari ini.");
                yield return Chat(CharacterId.Kevin, "Iya, sama-sama.");
                yield return Chat(CharacterId.Alya, "Aku seneng bisa jalan sama kamu lagi.");
                Show("kevin_kos_senyum", StageSlot.Left, CharacterId.Kevin);
                yield return Chat(CharacterId.Kevin, "Hehe, aku juga.");
                yield return Chat(CharacterId.Alya, "Good night, Bub!");
                yield return Chat(CharacterId.Kevin, "Good night.");
            }
            else
            {
                yield return Chat(CharacterId.Alya, "Jangan lupa istirahat ya, Bub.");
                yield return Chat(CharacterId.Kevin, "Iya, kamu juga.");
                yield return Chat(CharacterId.Alya, "Semangat terus buat besok!");
                yield return Chat(CharacterId.Kevin, "Makasih.");
            }

            EndChat();
            Show("kevin_kos", StageSlot.Center, CharacterId.Kevin);
            yield return Narrate("Kevin meletakkan ponselnya di atas meja. Ia kembali melihat laptop dan berkas skripsi yang masih harus diselesaikan.");
            yield return Say(CharacterId.Kevin, "Besok harus lebih produktif lagi.");
            yield return Narrate("Kevin akhirnya memejamkan matanya dan mengakhiri hari keduanya.");
        }

        // =====================================================================
        // DAY 3 — PAGI (CHAT DOSEN & ALYA) DAN PENUTUP MALAM
        // =====================================================================

        private IEnumerator EventDay3Morning()
        {
            Bgm("daily", 1.0f);
            Scene("belajar_siang");
            Show("kevin_kos", StageSlot.Left, CharacterId.Kevin);
            Sfx("notif");

            yield return Narrate("Notifikasi pesan masuk dari dosen pembimbing.");
            yield return Chat(CharacterId.Dosen, "Kevin, bagaimana perkembangan revisi skripsi kamu?");
            yield return Chat(CharacterId.Dosen, "Kalau hari ini kamu ada waktu, silakan datang ke kampus. Saya ingin melihat perkembangan skripsi kamu secara langsung.");
            yield return Chat(CharacterId.Kevin, "Baik, Pak. Terima kasih. Saya akan mengusahakan untuk datang.");
            EndChat();
            yield return Narrate("Kevin kembali melihat laptopnya. Dia sadar bahwa skripsinya tidak bisa terus ditunda.");

            Scene("kamar_siang");
            Show("kevin_kos", StageSlot.Left, CharacterId.Kevin);
            Sfx("notif");

            yield return Narrate("Kevin menerima pesan dari Alya.");
            yield return Chat(CharacterId.Alya, "Pagi, Bub! Udah bangun belum?");
            yield return Chat(CharacterId.Kevin, "Udah.");
            yield return Chat(CharacterId.Alya, "Jangan lupa sarapan, ya, Bub. Kamu jangan sampai lupa makan gara-gara skripsi terus.");
            yield return Chat(CharacterId.Kevin, "Iya, nanti aku makan.");
            yield return Chat(CharacterId.Alya, "Semangat ya, Bub! Aku yakin kamu bisa nyelesain semuanya.");
            yield return Chat(CharacterId.Kevin, "Makasih.");
            yield return Chat(CharacterId.Alya, "Jangan terlalu dipaksain juga. Kalau capek, istirahat dulu.");
            Show("kevin_kos_senyum", StageSlot.Left, CharacterId.Kevin);
            yield return Narrate("Kevin tersenyum kecil membaca pesan dari Alya. Setidaknya, masih ada seseorang yang selalu mengingatkannya untuk menjaga diri.");
            EndChat();
        }

        private IEnumerator EventDay3Night()
        {
            Bgm("night", 1.2f);
            Scene("kamar_malam");
            Show("kevin_kos", StageSlot.Left, CharacterId.Kevin);
            Sfx("notif");

            yield return Narrate("Kevin sedang berbaring di tempat tidur. Ponselnya berbunyi dan muncul pesan dari Alya.");
            yield return Chat(CharacterId.Alya, "Bub, hari ini gimana? Sibuk banget nggak?");
            yield return Chat(CharacterId.Kevin, "Lumayan. Banyak yang harus dikerjain.");
            yield return Chat(CharacterId.Alya, "Jangan lupa istirahat, ya, Bub. Kamu juga harus jaga kesehatan.");
            yield return Chat(CharacterId.Kevin, "Iya, kamu juga.");
            yield return Chat(CharacterId.Alya, "Good night, Bub. Semangat terus buat besok!");
            Show("kevin_kos_senyum", StageSlot.Left, CharacterId.Kevin);
            yield return Chat(CharacterId.Kevin, "Good night.");
            EndChat();

            Show("kevin_kos", StageSlot.Center, CharacterId.Kevin);
            yield return Narrate("Kevin meletakkan ponselnya dan kembali memikirkan semua hal yang masih harus dia selesaikan.");
            yield return Say(CharacterId.Kevin, "Masih banyak yang harus gue kejar. Semoga besok bisa lebih baik.");
            yield return Narrate("Layar perlahan meredup saat Kevin memejamkan matanya.");
        }

        // =====================================================================
        // DAY 4 — PAGI & SPECIAL HORROR EVENT (KUNTILANAK)
        // =====================================================================

        private IEnumerator EventDay4Morning()
        {
            Bgm("daily", 1.0f);
            Scene("kamar_siang");
            Show("kevin_kos", StageSlot.Left, CharacterId.Kevin);
            Sfx("notif");

            yield return Narrate("Ponsel Kevin berbunyi di pagi Hari ke-4.");
            yield return Chat(CharacterId.Alya, "Pagi, Bub! Udah masuk pertengahan minggu nih, semangat terus ya!");
            yield return Chat(CharacterId.Kevin, "Pagi. Iya, ini lagi cek jadwal hari ini.");
            yield return Chat(CharacterId.Alya, "Jangan lupa makan siang nanti, Bub!");
            Show("kevin_kos_senyum", StageSlot.Left, CharacterId.Kevin);
            yield return Chat(CharacterId.Kevin, "Siap, makasih.");
            EndChat();

            Show("kevin_kos", StageSlot.Center, CharacterId.Kevin);
            yield return Say(CharacterId.Kevin, $"Progres skripsi sekarang {state.thesis} persen, tabungan {GameState.FormatRupiah(state.money)}. Ayo atur langkah dengan cermat hari ini.");
        }

        private IEnumerator EventDay4Horror()
        {
            state.day4HorrorDone = true;
            StopBgm(1.2f);
            yield return stage.FadeBlack(true, 0.5f);
            Scene("black", 0.1f);
            yield return stage.FadeBlack(false, 0.25f);

            // Transisi khusus sesuai GDD v1.1 & Master Notes jika Slot 2 di kos
            if (state.lastSlot2Activity == "skripsi" || state.lastSlot2Activity == "karaoke")
            {
                Scene("kamar_malam");
                Show("kevin_kos", StageSlot.Center, CharacterId.Kevin);
                yield return Narrate("Setelah menyelesaikan aktivitas di kos, perut Kevin terasa lapar. Ia pun memakai hoodie dan keluar sebentar membeli makan ke warung dekat gang.");
                yield return stage.FadeBlack(true, 0.35f);
            }

            stage.SetHorrorAtmosphere(true);
            Bgm("horror", 1.5f);
            Scene("jalan_malam_horror", 0.2f);
            Show("kevin", StageSlot.Center, CharacterId.Kevin);
            yield return stage.FadeBlack(false, 0.45f);

            yield return Narrate("Jam sudah menunjukkan larut malam saat Kevin berjalan kaki pulang menuju kos.");
            yield return Narrate("Suasana jalanan kecil di sudut Bojongsoang malam ini terasa sangat sepi. Semua warung sudah tutup, hanya angin malam dan lampu jalan yang redup menemani langkahnya.");

            Sfx("footstep");
            yield return Say(CharacterId.Kevin, "Tumben banget jalanan sepi begini...");

            yield return Narrate("Angin dingin tiba-tiba berembus dari belakang.");
            Sfx("laugh");
            yield return Say(CharacterId.Ghost, "Hihihihi... Hihihihihi...");

            Show("kevin_kesel", StageSlot.Center, CharacterId.Kevin);
            Sfx("heartbeat");
            yield return Narrate("Kevin mendengar suara tawa perempuan samar dari arah belakang. Ia langsung menoleh, tetapi jalanan di belakangnya kosong tak berpenghuni.");
            yield return Say(CharacterId.Kevin, "S-siapa tuh?! ...Nggak ada siapa-siapa?");

            yield return Narrate("Dengan perasaan tidak enak, Kevin mempercepat langkahnya ke depan.");
            Show("kuntilanak", StageSlot.Right, CharacterId.Ghost, SpriteFxMode.GhostFar);
            yield return Narrate("Dari kejauhan di bawah lampu jalan yang berkedip, Kevin melihat sesosok perempuan berambut panjang dan berpakaian putih berdiri diam menghadap ke arahnya.");
            yield return Say(CharacterId.Kevin, "Eh... itu siapa malam-malam berdiri di tengah jalan?!");

            yield return Narrate("Kevin menyipitkan mata, mencoba memastikan apa yang dilihatnya...");
            Sfx("stinger");
            stage.TriggerShake(22f, 0.45f);
            yield return stage.FlashColor(new Color(0.55f, 0.05f, 0.05f, 0.72f), 0.08f, 0.06f, 0.28f);

            Hide(StageSlot.Center);
            Hide(StageSlot.Right);
            Show("kuntilanak", StageSlot.Center, CharacterId.Ghost, SpriteFxMode.GhostFloat);
            Show("kevin_kesel", StageSlot.Left, CharacterId.Kevin);

            yield return Narrate("Ketika Kevin berkedip, sosok itu mendadak sudah berada jauh lebih dekat—melayang beberapa sentimeter di atas aspal!");
            yield return Say(CharacterId.Ghost, "Mau... pulang ke mana, Mas...?");

            Sfx("heartbeat");
            yield return Say(CharacterId.Kevin, "ASTAGHFIRULLAH!! KUNTILANAK!!");

            int panicChoice = 0;
            var panicOpts = new List<ChoiceOption>
            {
                new ChoiceOption("Langsung berlari sekuat tenaga menuju kos!", "Jangan menoleh ke belakang!", VNTheme.AccentDanger, true),
                new ChoiceOption("Baca doa dan langsung lari menuju gang kos!", "Tetap fokus sampai depan pintu kos!", VNTheme.AccentAmber, true)
            };
            yield return dialogue.ShowChoices("Kevin panik setengah mati!", panicOpts, idx => panicChoice = idx);

            Sfx("footstep");
            if (panicChoice == 0)
            {
                yield return Say(CharacterId.Kevin, "PERMISI MAAF NUMPANG LEWAT!!");
                yield return Narrate("Kevin langsung memutar badan dan berlari sekencang mungkin tanpa berani menoleh lagi!");
            }
            else
            {
                yield return Say(CharacterId.Kevin, "Bismillah... Bismillah... Ya Allah lindungi hamba...");
                yield return Narrate("Dengan suara gemetar, Kevin langsung berlari kencang menuju gang kosan!");
            }

            Sfx("laugh", 0.75f);
            Scene("lorong_malam");
            Show("kevin_kesel", StageSlot.Center, CharacterId.Kevin);
            Sfx("footstep");
            yield return Narrate("Dengan napas terengah-engah, Kevin akhirnya sampai di depan kos. Ia sempat menoleh ke belakang—jalanan sudah kembali sepi dan sosok putih itu menghilang entah ke mana.");

            Sfx("door");
            stage.SetHorrorAtmosphere(false);
            Scene("kamar_malam");
            Show("kevin_kos_kaget", StageSlot.Center, CharacterId.Kevin);
            StopBgm(1.0f);
            Bgm("night", 1.4f);

            yield return Narrate("KLIK! Kevin segera masuk ke kamar, mengunci pintu rapat-rapat, dan bersandar sambil mengatur napasnya.");
            yield return Say(CharacterId.Kevin, "Hah... hah... Gila... Bojongsoang malam-malam emang nggak bisa diremehkan...");
            Show("kevin_kos", StageSlot.Center, CharacterId.Kevin);
            yield return Say(CharacterId.Kevin, "Untung gue selamat sampai kamar... Mending langsung tidur dan jangan keluar larut malam lagi.");
            yield return Wait(0.5f);
        }

        // =====================================================================
        // DAY 5 — AJAKAN DATE 2, DATE 2 (SLOT 2), DAN PENUTUP MALAM
        // =====================================================================

        private IEnumerator EventDay5Invite()
        {
            Bgm("daily", 1.0f);
            Scene("kamar_siang");
            Show("kevin_kos", StageSlot.Left, CharacterId.Kevin);

            yield return Say(CharacterId.Kevin, "Kejadian semalam masih bikin merinding kalau diingat... Tapi hari terus berjalan, tinggal dua hari lagi menuju Hari ke-7.");

            Sfx("notif");
            yield return Narrate("Ponsel Kevin berbunyi. Ada pesan masuk dari Alya.");
            if (state.date1Accepted)
            {
                yield return Chat(CharacterId.Alya, "Pagi, Bub! Sore ini temenin aku ke toko bunga baru di dekat Bojongsoang yuk, habis itu kita nongkrong bareng! Aku pengen ngobrol sesuatu sama kamu.");
            }
            else
            {
                yield return Chat(CharacterId.Alya, "Pagi, Bub... kemarin kan kamu lagi sibuk banget. Sore ini bisa nggak luangin waktu sebentar buat aku? Kita jalan ke toko bunga terus makan bareng yuk... aku beneran pengen ketemu.");
            }

            bool canPay = state.CanAfford(GameConfig.CostDate);
            if (!canPay)
            {
                Show("kevin_kos_kesel", StageSlot.Left, CharacterId.Kevin);
                yield return Say(CharacterId.Kevin, $"Dompetku cuma ada {GameState.FormatRupiah(state.money)} sekarang... nggak cukup Rp30.000 buat date. Maaf banget, Al...");
            }

            int choice = 1;
            var opts = new List<ChoiceOption>
            {
                new ChoiceOption(
                    "Menerima ajakan Date kedua Alya",
                    canPay ? "Biaya -Rp30.000 saat Date di Slot 2  •  +30% Love Meter" : "Uang tidak mencukupi (butuh minimal Rp30.000)",
                    VNTheme.AccentRose,
                    canPay
                ),
                new ChoiceOption(
                    "Menolak ajakan Date Alya — Fokus aktivitas lain",
                    "-20% Love Meter  •  Slot 2 tetap tersedia untuk aktivitas reguler",
                    VNTheme.AccentSky,
                    true
                )
            };

            yield return dialogue.ShowChoices($"Bagaimana jawabanmu untuk ajakan Date kedua Alya? (Saldo: {GameState.FormatRupiah(state.money)})", opts, idx => choice = idx);

            if (choice == 0)
            {
                state.date2Accepted = true;
                state.dateScheduledToday = true;
                Show("kevin_kos_senyum", StageSlot.Left, CharacterId.Kevin);
                yield return Chat(CharacterId.Kevin, "Boleh, Al. Sore ini ketemu di depan toko bunga ya.");
                Sfx("notif");
                yield return Chat(CharacterId.Alya, "Yeyyy!! Makasih ya, Bub! Sampai ketemu nanti sore!");

                state.AddLove(GameConfig.RewardDateLove);
                Toast("Ajakan Date 2 Diterima! • +30% Love Meter (Slot 2 untuk Date)", VNTheme.AccentRose);
                yield return Wait(0.8f);
            }
            else
            {
                state.date2Accepted = false;
                state.dateScheduledToday = false;
                Bgm("drama", 0.8f);
                Show("kevin_kos", StageSlot.Left, CharacterId.Kevin);
                yield return Chat(CharacterId.Kevin, "Maaf banget, Al. Sore ini aku masih belum bisa ketemu, harus beresin target dulu.");
                Sfx("notif");
                if (!state.date1Accepted)
                {
                    yield return Chat(CharacterId.Alya, "Dua kali berturut-turut ya, Bub... Aku ngerti kamu sibuk, tapi rasanya aku udah nggak jadi prioritas kamu. Ya udah, terserah kamu aja.");
                }
                else
                {
                    yield return Chat(CharacterId.Alya, "Oh... ya udah deh, Bub. Maaf ya kalau aku ganggu waktu kamu. Semangat terus.");
                }
                yield return Narrate("Layar ponsel meredup. Kevin menatap pesan terakhir itu dengan perasaan campur aduk.");

                state.AddLove(GameConfig.PenaltyDateLove);
                Toast("Ajakan Date 2 Ditolak • -20% Love Meter (Slot 2 tetap bebas)", VNTheme.AccentDanger);
                yield return Wait(0.8f);
            }

            EndChat();
        }

        private IEnumerator EventDay5Date2()
        {
            Bgm("romance", 1.2f);
            Scene("toko_bunga_depan");
            Show("kevin_date", StageSlot.Left, CharacterId.Kevin);
            Show("alya_tawa", StageSlot.Right, CharacterId.Alya);

            yield return Say(CharacterId.Alya, "Bub!! Lihat deh depannya lucu banget kan? Ayo masuk ke dalam!");
            Show("kevin_date_senyum", StageSlot.Left, CharacterId.Kevin);
            yield return Say(CharacterId.Kevin, "Iya, tempatnya rapi banget. Ayo masuk.");

            Scene("toko_bunga_dalam");
            Show("kevin_date", StageSlot.Left, CharacterId.Kevin);
            Show("alya_senyum", StageSlot.Right, CharacterId.Alya);

            yield return Narrate("Aroma segar bunga mawar, baby's breath, dan matahari menyambut mereka begitu pintu kaca toko bunga terbuka.");
            yield return Say(CharacterId.Alya, "Aku suka banget warna bunga-bunga di sini, terutama yang putih sama peach... rasanya damai banget lihatnya.");
            Show("kevin_date_teasing", StageSlot.Left, CharacterId.Kevin);
            yield return Say(CharacterId.Kevin, "Catat nih, berarti kamu paling suka buket bunga warna putih dan peach ya.");

            Show("alya_tawa", StageSlot.Right, CharacterId.Alya);
            yield return Say(CharacterId.Alya, "Ih, kok dicatat segala sih, Bub? Emang mau ngasih aku bunga kapan?");
            Show("kevin_date_senyum", StageSlot.Left, CharacterId.Kevin);
            yield return Say(CharacterId.Kevin, "Nanti, pas aku udah beresin semua perjuanganku di sini. Tungguin aku ya, Al.");

            Scene("dating");
            Show("kevin_date_senyum", StageSlot.Left, CharacterId.Kevin);
            Show("alya_senyum", StageSlot.Right, CharacterId.Alya);
            yield return Narrate("Mereka menutup sore dengan secangkir teh hangat dan obrolan panjang tentang mimpi setelah lulus kuliah.");
            yield return Say(CharacterId.Alya, "Aku selalu percaya sama kamu, Bub. Apa pun yang terjadi di Hari ke-7 nanti, aku bangga sama usaha kamu.");

            state.AddMoney(-GameConfig.CostDate);
            Sfx("cash");
            Toast($"Date 2 Selesai! • Biaya -Rp30.000  (Love Meter: {state.love}%)", VNTheme.AccentRose);
            yield return Wait(0.9f);
        }

        private IEnumerator EventDay5Night()
        {
            Bgm("night", 1.2f);
            Scene("kamar_malam");
            Show("kevin_kos", StageSlot.Left, CharacterId.Kevin);

            if (state.date2Accepted)
            {
                Sfx("notif");
                yield return Chat(CharacterId.Alya, "Makasih buat sore ini ya, Bub! Aku seneng banget bisa jalan bareng kamu ke toko bunga tadi.");
                Show("kevin_kos_senyum", StageSlot.Left, CharacterId.Kevin);
                yield return Chat(CharacterId.Kevin, "Sama-sama, Al. Besok hari terakhir sebelum penentuan, aku bakal maksimalin semuanya.");
                yield return Chat(CharacterId.Alya, "Semangat, Bub! Good night!");
                yield return Chat(CharacterId.Kevin, "Good night.");
                EndChat();
            }
            else
            {
                Show("kevin_kos", StageSlot.Center, CharacterId.Kevin);
                yield return Narrate("Kamar kos terasa lebih sunyi dari biasanya malam ini. Tidak ada pesan baru di layar ponsel Kevin.");
                yield return Say(CharacterId.Kevin, "Tinggal besok hari terakhir aktivitas. Aku harus benar-benar memaksimalkan waktu yang tersisa.");
            }
        }

        // =====================================================================
        // DAY 6 — HARI TERAKHIR AKTIVITAS
        // =====================================================================

        private IEnumerator EventDay6Morning()
        {
            Bgm("daily", 1.0f);
            Scene("kamar_siang");
            Show("kevin_kos", StageSlot.Center, CharacterId.Kevin);
            yield return Say(CharacterId.Kevin, "Hari ke-6—hari terakhir untuk menyiapkan segalanya sebelum besok menghadapi Hari ke-7!");
            yield return Say(CharacterId.Kevin, $"Status saat ini: Uang {GameState.FormatRupiah(state.money)} (target Rp400.000), Skripsi {state.thesis}% (target 100%), dan Love Meter {state.love}%.");
            yield return Say(CharacterId.Kevin, "Tidak boleh ada langkah yang sia-sia hari ini.");
        }

        private IEnumerator EventDay6Night()
        {
            Bgm("night", 1.2f);
            Scene("kamar_malam");
            Show("kevin_kos", StageSlot.Center, CharacterId.Kevin);
            yield return Narrate("Hari ke-6 resmi berakhir. Kevin menatap layar laptop dan catatan keuangannya dengan napas panjang.");
            yield return Say(CharacterId.Kevin, "Semuanya sudah gue usahakan selama enam hari ini. Besok... Hari ke-7 akan menentukan akhir perjalanan semester 14 gue.");
            yield return Narrate("Kevin mematikan lampu kamar dan mencoba beristirahat menjelang hari penentuan.");
        }
    }
}
