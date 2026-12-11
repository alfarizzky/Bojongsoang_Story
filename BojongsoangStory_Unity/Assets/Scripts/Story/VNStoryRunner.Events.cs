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
                Toast("Ajakan Date 1 Diterima! • +30% Love Meter (Slot 2 untuk Date)", VNTheme.AccentRose);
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
        // DAY 3 — PAGI & PENUTUP MALAM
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
        // DAY 4 — SCENE 2 (CHAT ALYA PAGI) & SCENE 5-7 (SPECIAL HORROR EVENT)
        // =====================================================================

        private IEnumerator EventDay4Morning()
        {
            Bgm("daily", 1.0f);
            Scene("kamar_siang");
            Show("kevin_kos", StageSlot.Left, CharacterId.Kevin);
            Sfx("notif");

            yield return Narrate("Ponsel Kevin berbunyi. Ada pesan masuk dari Alya.");
            yield return Chat(CharacterId.Alya, "Pagi, Bub! Udah bangun belum?");
            yield return Chat(CharacterId.Kevin, "Udah.");
            yield return Chat(CharacterId.Alya, "Tumben jawabnya singkat banget wkwk.");
            yield return Chat(CharacterId.Kevin, "Emang kenapa?");
            yield return Chat(CharacterId.Alya, "Nggak kenapa-kenapa. Cuma mau ngingetin jangan lupa sarapan.");
            yield return Chat(CharacterId.Alya, "Terus jangan terlalu dipaksain juga ya, Bub. Pelan-pelan aja, yang penting kelar.");
            yield return Chat(CharacterId.Kevin, "Iya, iya. Kamu juga jangan lupa makan.");
            yield return Chat(CharacterId.Alya, "Siap, Bub! Semangat buat hari ini yaa.");
            Show("kevin_kos_senyum", StageSlot.Left, CharacterId.Kevin);
            yield return Chat(CharacterId.Kevin, "Makasih.");
            EndChat();
            yield return Narrate("Setelah membaca pesan dari Alya, Kevin meletakkan ponselnya dan bersiap menjalani hari keempatnya.");
        }

        private IEnumerator EventDay4Horror()
        {
            state.day4HorrorDone = true;
            StopBgm(1.0f);
            yield return stage.FadeBlack(true, 0.4f);
            Scene("black", 0.1f);
            yield return stage.FadeBlack(false, 0.2f);

            // Transisi otomatis sesuai Script Day 4 Scene 5
            if (state.lastSlot2Activity == "skripsi" || state.lastSlot2Activity == "karaoke")
            {
                Scene("kamar_malam");
                Show("kevin_kos", StageSlot.Center, CharacterId.Kevin);
                yield return Narrate("Karena perutnya mulai lapar setelah aktivitas malam itu, Kevin keluar sebentar berjalan kaki membeli makan di warung dekat gang. Usai membeli makan, ia berjalan pulang menyusuri jalanan sepi menuju kos.");
                yield return stage.FadeBlack(true, 0.35f);
            }
            else
            {
                yield return Narrate("Setelah menyelesaikan pekerjaannya malam itu, Kevin berjalan kaki menyusuri jalanan sepi Bojongsoang untuk pulang menuju kos.");
            }

            stage.SetHorrorAtmosphere(true);
            Bgm("night", 1.2f);
            Scene("jalan_malam_horror", 0.25f);
            Show("kevin", StageSlot.Center, CharacterId.Kevin);
            yield return stage.FadeBlack(false, 0.4f);

            yield return Narrate("Malam sudah semakin larut. Jalanan sekitar Bojongsoang yang biasanya ramai kini terasa lengang dan gelap. Lampu jalan hanya menyala redup di beberapa titik.");
            yield return Narrate("Kevin berjalan sendirian sambil sesekali melihat layar ponselnya.");
            yield return Say(CharacterId.Kevin, "Sepi banget malam ini... besok masih harus lanjut revisi lagi.");

            Sfx("laugh", 0.65f);
            yield return Narrate("Tiba-tiba terdengar suara tawa perempuan yang lirih dari arah belakang.");
            Show("kevin_kesel", StageSlot.Center, CharacterId.Kevin);
            yield return Say(CharacterId.Kevin, "...");
            yield return Narrate("Langkah Kevin terhenti seketika.");
            yield return Say(CharacterId.Kevin, "Siapa itu?");
            yield return Narrate("Kevin menoleh ke belakang. Jalanan kosong. Tidak ada satu pun orang yang lewat.");
            Show("kevin", StageSlot.Center, CharacterId.Kevin);
            yield return Say(CharacterId.Kevin, "Perasaan gue aja kali. Udah malem, capek.");

            Sfx("footstep");
            yield return Narrate("Kevin mempercepat langkahnya. Namun baru beberapa langkah, suara angin terasa makin dingin.");
            Sfx("laugh", 1.0f);
            yield return Narrate("Suara tawa itu terdengar lagi—kali ini lebih jelas dan lebih dekat dari sebelumnya.");
            Show("kevin_kesel", StageSlot.Center, CharacterId.Kevin);
            yield return Say(CharacterId.Kevin, "Hah?!");

            Bgm("horror", 1.0f);
            Show("kuntilanak", StageSlot.Right, CharacterId.Ghost, SpriteFxMode.GhostFar);
            yield return Narrate("Kevin perlahan menoleh ke depan dan menyipitkan matanya ke arah bawah lampu jalan yang berkedip redup.");
            yield return Narrate("Di kejauhan, tepat di bawah tiang lampu jalan, terlihat sosok perempuan berdiri diam menghadap ke arahnya. Rambutnya panjang terurai menutupi sebagian wajahnya, mengenakan pakaian putih panjang yang tampak lusuh.");
            yield return Narrate("Sosok itu sama sekali tidak bergerak.");
            yield return Say(CharacterId.Kevin, "...");
            yield return Say(CharacterId.Kevin, "Mbak...?");
            Sfx("heartbeat");
            yield return Narrate("Tidak ada jawaban. Hanya suara angin malam dan detak jantung Kevin yang mulai berpacu kencang.");
            yield return Say(CharacterId.Kevin, "Oke... nggak lucu. Mending gue langsung lewat.");
            yield return Narrate("Kevin menunduk dan berusaha terus berjalan, mencoba meyakinkan dirinya bahwa itu hanya orang biasa.");

            Sfx("footstep");
            yield return Narrate("Beberapa detik kemudian, Kevin memberanikan diri mengangkat kepala dan melihat sekali lagi.");
            Sfx("stinger");
            stage.TriggerShake(24f, 0.45f);
            yield return stage.FlashColor(new Color(0.55f, 0.05f, 0.05f, 0.72f), 0.08f, 0.06f, 0.28f);

            Hide(StageSlot.Center);
            Hide(StageSlot.Right);
            Show("kuntilanak", StageSlot.Center, CharacterId.Ghost, SpriteFxMode.GhostFloat);
            Show("kevin_kesel", StageSlot.Left, CharacterId.Kevin);

            yield return Narrate("Sosok kuntilanak itu kini sudah berdiri jauh lebih dekat tepat di hadapannya—tanpa pernah terdengar melangkah sedikit pun.");
            yield return Say(CharacterId.Kevin, "ANJING!!");

            Sfx("footstep");
            yield return Narrate("Kevin langsung berbalik dan berlari sekuat tenaga menuju arah kosnya.");
            yield return Narrate("Kevin tidak lagi memikirkan apa pun selain mencapai gerbang kos secepat mungkin.");
            yield return Say(CharacterId.Kevin, "Sial! Sial! Sial! Jangan noleh, jangan noleh!");
            yield return Narrate("Kevin terus berlari menembus jalanan gelap tanpa berani menoleh ke belakang.");

            // SCENE 6 — DEPAN KOS (MALAM)
            yield return stage.FadeBlack(true, 0.35f);
            Scene("lorong_malam", 0.1f);
            Show("kevin_kesel", StageSlot.Center, CharacterId.Kevin);
            yield return stage.FadeBlack(false, 0.35f);
            Sfx("heartbeat");

            yield return Narrate("Kevin akhirnya sampai di depan kosnya. Ia berhenti sejenak dengan napas terengah-engah.");
            yield return Say(CharacterId.Kevin, "Hah... hah...");
            yield return Say(CharacterId.Kevin, "Apa-apaan tadi...");
            yield return Narrate("Dengan ragu, Kevin perlahan menoleh ke arah jalanan gelap yang baru saja ia lewati.");
            yield return Narrate("Jalanan tampak benar-benar kosong. Tidak ada siapa pun di sana. Sosok berpakaian putih itu telah menghilang begitu saja.");
            yield return Say(CharacterId.Kevin, "Gue... nggak mungkin salah lihat, kan?");
            yield return Narrate("Tanpa berpikir panjang, Kevin langsung bergegas masuk ke dalam kos.");

            // SCENE 7 — PENUTUP DAY 4 (KAMAR KOS LARUT MALAM)
            yield return stage.FadeBlack(true, 0.35f);
            Sfx("door");
            stage.SetHorrorAtmosphere(false);
            Scene("kamar_malam", 0.1f);
            Show("kevin_kos_kaget", StageSlot.Left, CharacterId.Kevin);
            StopBgm(1.0f);
            Bgm("night", 1.2f);
            yield return stage.FadeBlack(false, 0.35f);

            yield return Narrate("Kevin masuk ke kamar, langsung mengunci pintu, dan duduk di tepi kasur sambil mengatur napas.");
            yield return Narrate("Jantungnya masih berdetak cepat. Ia mencoba menenangkan dirinya sendiri.");
            Show("kevin_kos", StageSlot.Left, CharacterId.Kevin);
            yield return Say(CharacterId.Kevin, "Capek banget kayaknya gue.");
            yield return Say(CharacterId.Kevin, "Mungkin cuma halusinasi gara-gara kurang tidur.");

            Sfx("notif");
            yield return Narrate("Ponsel Kevin berbunyi. Ada pesan masuk dari Alya.");
            yield return Chat(CharacterId.Alya, "Bub, udah pulang?");
            yield return Chat(CharacterId.Alya, "Jangan tidur terlalu malam ya.");
            yield return Chat(CharacterId.Kevin, "Udah.");
            yield return Chat(CharacterId.Alya, "Okeee. Istirahat yang cukup ya, Bub.");
            yield return Chat(CharacterId.Alya, "Good night!");
            Show("kevin_kos_senyum", StageSlot.Left, CharacterId.Kevin);
            yield return Chat(CharacterId.Kevin, "Good night.");
            EndChat();

            Show("kevin_kos", StageSlot.Center, CharacterId.Kevin);
            yield return Narrate("Kevin meletakkan ponselnya di atas meja. Ia berusaha memejamkan mata, tetapi bayangan sosok di jalanan tadi masih terus terlintas di kepalanya.");

            yield return stage.FadeBlack(true, 0.5f);
            Scene("black", 0.1f);
            yield return stage.FadeBlack(false, 0.2f);
            Sfx("laugh", 0.55f);
            yield return Wait(0.35f);
            Sfx("stinger", 0.75f);
            yield return Narrate("Malam keempat berakhir dengan cara yang tak pernah ia duga. Namun, Kevin tahu besok ia tetap harus bangkit dan melanjutkan perjuangannya.");
        }

        // =====================================================================
        // DAY 5 — AJAKAN DATE 2, DATE 2 TOKO BUNGA (OUTFIT KERJA & BUNGA), MALAM
        // =====================================================================

        private IEnumerator EventDay5Invite()
        {
            Bgm("daily", 1.0f);
            Scene("kamar_siang");
            Show("kevin_kos", StageSlot.Left, CharacterId.Kevin);
            Sfx("notif");

            yield return Narrate("Ponsel Kevin berbunyi. Ada pesan masuk dari Alya.");
            yield return Chat(CharacterId.Alya, "Pagi, Bub! Semalam tidurnya nyenyak nggak?");
            yield return Chat(CharacterId.Kevin, "Lumayan.");
            yield return Chat(CharacterId.Alya, "Syukurlah. Oh iya, Bub, hari ini aku ada kerjaan sampai sore.");
            yield return Chat(CharacterId.Alya, "Nanti habis aku pulang kerja, temenin aku jalan ke toko bunga yuk?");
            yield return Chat(CharacterId.Kevin, "Ke toko bunga? Buat apa?");
            yield return Chat(CharacterId.Alya, "Lagi pengen lihat-lihat bunga aja, sekalian refreshing berdua. Kamu mau nggak, Bub?");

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
                yield return Chat(CharacterId.Kevin, "Boleh. Nanti sore kabarin aja kalau udah beres kerja.");
                Sfx("notif");
                yield return Chat(CharacterId.Alya, "Yeyyy! Makasih ya, Bub!");
                yield return Chat(CharacterId.Alya, "Nanti aku langsung nyusul dari tempat kerja, jadi maaf ya kalau masih pakai baju kerja hehehe.");
                yield return Chat(CharacterId.Kevin, "Iya, santai aja.");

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
                yield return Chat(CharacterId.Kevin, "Maaf ya, hari ini aku masih harus ngejar urusan lain. Waktunya udah mepet banget.");
                Sfx("notif");
                yield return Chat(CharacterId.Alya, "Oh... gitu ya.");
                yield return Chat(CharacterId.Alya, "Yaudah deh, nggak apa-apa. Semangat ya.");
                yield return Chat(CharacterId.Kevin, "Iya, maaf ya.");

                state.AddLove(GameConfig.PenaltyDateLove);
                Toast("Ajakan Date 2 Ditolak • -20% Love Meter (Slot 2 tetap bebas)", VNTheme.AccentDanger);
                yield return Wait(0.8f);
            }

            EndChat();
        }

        private IEnumerator EventDay5Date2()
        {
            yield return stage.FadeBlack(true, 0.35f);
            Bgm("dating2", 1.2f);
            Scene("toko_bunga_depan", 0.1f);
            Show("kevin_bunga", StageSlot.Left, CharacterId.Kevin);
            Show("alya_kerja_senyum", StageSlot.Right, CharacterId.Alya);
            yield return stage.FadeBlack(false, 0.35f);

            yield return Narrate("Sore itu Kevin menunggu di depan sebuah toko bunga yang hangat dan harum di sekitar Bojongsoang. Tak lama kemudian, Alya datang tergesa-gesa masih mengenakan pakaian kerjanya.");
            yield return Say(CharacterId.Alya, "Haloo, Bub! Maaf ya aku agak telat, tadi baru banget selesai kerja langsung ke sini.");
            Show("kevin_bunga_senyum", StageSlot.Left, CharacterId.Kevin);
            yield return Say(CharacterId.Kevin, "Nggak apa-apa. Kamu kelihatan capek banget.");
            Show("alya_kerja", StageSlot.Right, CharacterId.Alya);
            yield return Say(CharacterId.Alya, "Hehe, lumayan sih. Tapi begitu lihat kamu sama bunga-bunga di sini langsung seger lagi kok!");

            Scene("toko_bunga_dalam");
            Show("kevin_bunga", StageSlot.Left, CharacterId.Kevin);
            Show("alya_kerja_senyum", StageSlot.Right, CharacterId.Alya);
            yield return Narrate("Mereka berdua masuk dan berjalan perlahan menyusuri deretan bunga warna-warni yang tersusun rapi di dalam toko.");
            yield return Say(CharacterId.Alya, "Lucu-lucu banget nggak sih bunganya, Bub? Kalau lagi capek, lihat bunga tuh rasanya tenang aja.");
            Show("kevin_bunga_senyum", StageSlot.Left, CharacterId.Kevin);
            yield return Say(CharacterId.Kevin, "Iya, lumayan adem di sini.");

            Show("alya_kerja", StageSlot.Right, CharacterId.Alya);
            yield return Say(CharacterId.Alya, "Eh iya, dari tadi aku perhatiin kamu agak melamun. Kenapa, Bub? Skripsi lagi bikin pusing?");
            Show("kevin_bunga", StageSlot.Left, CharacterId.Kevin);
            yield return Say(CharacterId.Kevin, "Bukan cuma skripsi sih... semalam pas pulang malam, gue—eh, aku kayak lihat sosok aneh di jalanan dekat kos.");
            Show("alya_kerja_shock", StageSlot.Right, CharacterId.Alya);
            yield return Say(CharacterId.Alya, "Hah?! Seriusan, Bub?! Kamu nggak kenapa-kenapa, kan?");
            yield return Say(CharacterId.Kevin, "Aman kok. Langsung lari balik ke kos. Mungkin juga cuma efek capek.");
            Show("alya_kerja", StageSlot.Right, CharacterId.Alya);
            yield return Say(CharacterId.Alya, "Tetep aja serem! Lain kali jangan pulang terlalu malam sendirian ya, Bub. Kalau ada apa-apa kabarin aku.");

            Show("kevin_bunga_nyengir", StageSlot.Left, CharacterId.Kevin);
            yield return Say(CharacterId.Kevin, "Iya, bawel. Nih, kamu mau bunga yang mana? Biar aku beliin.");
            Show("alya_kerja_shock", StageSlot.Right, CharacterId.Alya);
            yield return Say(CharacterId.Alya, "Eh, beneran? Nggak usah yang mahal-mahal, Bub, yang kecil ini aja udah cantik banget.");

            ShowProp("bunga_alya");
            Sfx("cash");
            yield return Narrate("Kevin membayar seikat bunga sederhana untuk Alya. Alya menerimanya sambil tersenyum lebar.");
            Show("alya_kerja_senyum", StageSlot.Right, CharacterId.Alya);
            yield return Say(CharacterId.Alya, "Makasih banyak ya, Bub. Aku suka banget. Makasih juga udah selalu nyempetin waktu buat aku walau kamu lagi sibuk banget.");
            HideProp();

            Show("kevin_bunga_senyum", StageSlot.Left, CharacterId.Kevin);
            yield return Say(CharacterId.Kevin, "Iya, sama-sama. Maaf juga kalau selama ini aku sering cuek.");
            yield return Say(CharacterId.Alya, "Nggak apa-apa, Bub. Aku tahu kamu lagi berjuang keras. Aku bakal terus dukung kamu sampai selesai.");
            yield return Narrate("Sore itu terasa jauh lebih hangat dari biasanya. Di tengah tekanan semester akhir dan kejadian mencekam semalam, kehadiran Alya membuat Kevin merasa tidak sendirian.");

            state.AddMoney(-GameConfig.CostDate);
            Toast($"Date 2 Selesai! • Biaya -Rp30.000  (Love Meter: {state.love}%)", VNTheme.AccentRose);
            yield return Wait(0.9f);
        }

        private IEnumerator EventDay5Night()
        {
            yield return stage.FadeBlack(true, 0.35f);
            Bgm("night", 1.2f);
            Scene("kamar_malam", 0.1f);
            Show("kevin_kos", StageSlot.Left, CharacterId.Kevin);
            yield return stage.FadeBlack(false, 0.35f);

            yield return Narrate("Malam hari, Kevin kembali ke kamar kosnya dan merebahkan diri di kasur.");

            if (state.date2Accepted)
            {
                Sfx("notif");
                yield return Chat(CharacterId.Alya, "Bub, makasih banget ya buat hari ini. Bunganya udah aku taruh di meja kamar.");
                Show("kevin_kos_senyum", StageSlot.Left, CharacterId.Kevin);
                yield return Chat(CharacterId.Kevin, "Iya, sama-sama. Istirahat ya, kamu tadi habis kerja.");
                yield return Chat(CharacterId.Alya, "Siap, Bub! Semangat buat besok, bentar lagi semuanya beres. Good night, Bub!");
                yield return Chat(CharacterId.Kevin, "Good night.");
                EndChat();
            }
            else if (state.love >= GameConfig.TargetLoveGood)
            {
                Sfx("notif");
                yield return Chat(CharacterId.Alya, "Jangan lupa istirahat ya, Bub. Semoga besok semua urusan kamu lancar.");
                yield return Chat(CharacterId.Kevin, "Iya, makasih. Maaf soal hari ini.");
                yield return Chat(CharacterId.Alya, "Iya, nggak apa-apa. Good night, Bub.");
                yield return Chat(CharacterId.Kevin, "Good night.");
                EndChat();
            }
            else
            {
                Show("kevin_kos", StageSlot.Center, CharacterId.Kevin);
                yield return Narrate("Kevin sempat melirik layar ponselnya yang tetap sunyi. Tidak ada pesan masuk dari Alya malam itu. Tanpa perlu ada kata-kata lagi, Kevin bisa merasakan jarak di antara mereka semakin melebar.");
            }

            Show("kevin_kos", StageSlot.Center, CharacterId.Kevin);
            yield return Narrate("Kevin menatap kalender dan laptop di atas mejanya. Besok adalah hari keenam—kesempatan terakhirnya sebelum batas waktu semester 14 benar-benar tiba.");
            yield return Say(CharacterId.Kevin, "Tinggal besok... nggak boleh ada yang meleset lagi.");
            yield return Narrate("Kevin memejamkan matanya, menutup hari kelima dengan penuh tekad.");
        }

        // =====================================================================
        // DAY 6 — PESAN TERAKHIR DOSEN, CHAT ALYA KONDISIONAL, & JEMBATAN TIME SKIP
        // =====================================================================

        private IEnumerator EventDay6Morning()
        {
            Bgm("daily", 1.0f);
            Scene("belajar_siang");
            Show("kevin_kos", StageSlot.Left, CharacterId.Kevin);
            Sfx("notif");

            yield return Narrate("Ponsel Kevin berbunyi. Ada pesan penting dari dosen pembimbing.");
            yield return Chat(CharacterId.Dosen, "Kevin, saya ingatkan sekali lagi. Besok adalah batas akhir pengumpulan final skripsi untuk mahasiswa semester 14.");
            yield return Chat(CharacterId.Dosen, "Tidak ada perpanjangan waktu lagi. Pastikan seluruh revisi kamu sudah selesai 100% hari ini.");
            yield return Chat(CharacterId.Kevin, "Baik, Pak. Akan saya pastikan semuanya selesai hari ini.");
            EndChat();
            yield return Narrate("Kevin menatap layar ponselnya cukup lama. Pesan itu menjadi penegas bahwa pilihan aktivitasnya hari ini akan menentukan masa depannya.");

            // SCENE 3 — CHAT ALYA (KONDISIONAL)
            Scene("kamar_siang");
            if (state.love >= GameConfig.TargetLoveGood)
            {
                Show("kevin_kos", StageSlot.Left, CharacterId.Kevin);
                Sfx("notif");
                yield return Narrate("Tak lama kemudian, masuk pesan penyemangat dari Alya.");
                yield return Chat(CharacterId.Alya, "Pagi, Bub! Hari ini hari terakhir kamu ngejar semuanya, kan?");
                yield return Chat(CharacterId.Kevin, "Iya, doain aja biar lancar.");
                yield return Chat(CharacterId.Alya, "Pasti aku doain terus kok, Bub! Jangan lupa makan, semangat buat hari terakhir ini ya!");
                Show("kevin_kos_senyum", StageSlot.Left, CharacterId.Kevin);
                yield return Chat(CharacterId.Kevin, "Makasih banyak ya.");
                EndChat();
                yield return Narrate("Kevin menghela napas lega. Dukungan sederhana dari Alya membuatnya sedikit lebih tenang menghadapi hari penentuan ini.");
            }
            else
            {
                Show("kevin_kos", StageSlot.Center, CharacterId.Kevin);
                yield return Narrate("Kevin sempat menunggu sejenak, tetapi layar ponselnya tetap hening. Tidak ada pesan masuk dari Alya pagi itu. Ia akhirnya meletakkan ponselnya dan memilih fokus pada apa yang masih tersisa hari ini.");
            }
        }

        private IEnumerator EventDay6Night()
        {
            yield return stage.FadeBlack(true, 0.35f);
            Bgm("night", 1.2f);
            Scene("kamar_malam", 0.1f);
            Show("kevin_kos", StageSlot.Center, CharacterId.Kevin);
            yield return stage.FadeBlack(false, 0.35f);

            yield return Narrate("Malam keenam akhirnya tiba. Kevin duduk diam di tepi kasur, menatap laptop di atas meja belajarnya, dompetnya, dan ponsel di genggamannya.");
            yield return Say(CharacterId.Kevin, "Enam hari akhirnya lewat juga.");
            yield return Say(CharacterId.Kevin, "Semua yang udah gue pilih selama seminggu ini... hasilnya bakal kebuka sebentar lagi.");
            yield return Narrate("Kevin menarik napas panjang, mematikan lampu kamar, dan memejamkan matanya. Esok hari adalah titik balik dari seluruh perjuangannya di Bojongsoang.");
        }
    }
}
