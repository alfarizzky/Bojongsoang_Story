using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BojongsoangStory
{
    public partial class VNStoryRunner : MonoBehaviour
    {
        private GameState state;
        private VNStageController stage;
        private VNDialogueUI dialogue;
        private VNScreensUI screens;
        private VNAudioManager audioMgr;

        private Coroutine activeFlow;
        private GameState sceneCheckpointState;

        public GameState State => state;

        public void Initialize(
            GameState gameState,
            VNStageController stageController,
            VNDialogueUI dialogueUI,
            VNScreensUI screensUI,
            VNAudioManager audioManager)
        {
            state = gameState;
            stage = stageController;
            dialogue = dialogueUI;
            screens = screensUI;
            audioMgr = audioManager;
        }

        public void StartNewGame()
        {
            StopFlow();
            state.Reset();
            sceneCheckpointState = state.Clone();
            dialogue.ClearBacklog();
            dialogue.ResetModes();
            dialogue.ClosePhoneImmediate();
            stage.SetThrillerEffect(false);
            stage.SetHorrorAtmosphere(false);
            screens.BindState(state);
            activeFlow = StartCoroutine(RunFullGame(false));
        }

        public void LoadSavedGame(GameState loadedState)
        {
            if (loadedState == null) return;
            StopFlow();
            state = loadedState.Clone();
            sceneCheckpointState = state.Clone();
            dialogue.ClearBacklog();
            dialogue.ResetModes();
            dialogue.ClosePhoneImmediate();
            stage.SetThrillerEffect(false);
            stage.SetHorrorAtmosphere(false);
            screens.BindState(state);
            activeFlow = StartCoroutine(RunFullGame(true));
        }

        public void RestartCurrentScene()
        {
            if (sceneCheckpointState == null)
            {
                StartNewGame();
                return;
            }
            LoadSavedGame(sceneCheckpointState);
        }

        public void StopToMainMenu()
        {
            StopFlow();
            dialogue.SetDialogueVisible(false);
            dialogue.ClosePhoneImmediate();
            stage.SetThrillerEffect(false);
            stage.SetHorrorAtmosphere(false);
            stage.HideAllCharacters(0.1f);
            screens.ShowMainMenu(true);
        }

        private void StopFlow()
        {
            if (activeFlow != null)
            {
                StopCoroutine(activeFlow);
                activeFlow = null;
            }
        }

        // =====================================================================
        // DSL HELPERS FOR CLEAN VISUAL NOVEL SCRIPTING
        // =====================================================================

        private void Bgm(string key, float fade = 1.0f) => audioMgr.PlayBgm(key, fade);
        private void StopBgm(float fade = 0.8f) => audioMgr.StopBgm(fade);
        private void Sfx(string key, float vol = 1f) => audioMgr.PlaySfx(key, vol);

        private void Scene(string bgKey, float duration = 0.45f, bool clearChars = true)
        {
            dialogue.ClosePhoneImmediate();
            stage.SetBackground(bgKey, duration, clearChars);
        }

        private void SplashArt(string splashKey, float duration = 0.6f)
        {
            dialogue.ClosePhoneImmediate();
            stage.SetSplashArt(splashKey, duration);
        }

        private void ShowProp(string propKey) => stage.ShowProp(propKey, 0.35f);
        private void HideProp() => stage.HideProp(0.25f);

        private void Show(string spriteKey, StageSlot slot, CharacterId owner, SpriteFxMode fx = SpriteFxMode.Normal)
        {
            stage.ShowCharacter(spriteKey, slot, owner, 0.28f, fx);
        }

        private void Hide(StageSlot slot) => stage.HideCharacter(slot, 0.22f);
        private void HideAll() => stage.HideAllCharacters(0.22f);

        private IEnumerator Narrate(string text)
        {
            stage.HighlightSpeaker(CharacterId.Narrator);
            yield return dialogue.Say(CharacterId.Narrator, text, false);
        }

        private IEnumerator Say(CharacterId speaker, string text)
        {
            stage.HighlightSpeaker(speaker);
            yield return dialogue.Say(speaker, text, false);
        }

        private IEnumerator Chat(CharacterId speaker, string text)
        {
            stage.HighlightSpeaker(CharacterId.Kevin);
            yield return dialogue.Say(speaker, text, true);
        }

        private void EndChat()
        {
            dialogue.ClosePhoneImmediate();
        }

        private void Toast(string msg, Color accent)
        {
            screens.ShowToast(msg, accent);
        }

        private IEnumerator Wait(float seconds)
        {
            yield return new WaitForSecondsRealtime(seconds);
        }

        // =====================================================================
        // MAIN GAME FLOW (PROLOGUE -> DAY 1-6 -> DAY 7 CLIMAX)
        // =====================================================================

        private IEnumerator RunFullGame(bool fromSave)
        {
            yield return stage.FadeBlack(false, 0.25f);

            if (!fromSave || state.checkpointId == "prologue")
            {
                state.checkpointId = "prologue";
                sceneCheckpointState = state.Clone();
                yield return RunPrologue();
                state.day = 1;
                state.currentSlot = 1;
                state.checkpointId = "day_start";
            }

            if (state.checkpointId == "day7" || state.day >= 7)
            {
                state.checkpointId = "day7";
                sceneCheckpointState = state.Clone();
                yield return RunDay7Climax();
                yield break;
            }

            bool resumingMidDay = fromSave && (state.checkpointId == "slot1" || state.checkpointId == "slot2");

            while (state.day <= 6)
            {
                bool skipMorningToday = false;

                if (!resumingMidDay || state.checkpointId == "day_start")
                {
                    state.checkpointId = "day_start";
                    sceneCheckpointState = state.Clone();
                    state.dateScheduledToday = false;
                    state.lastSlot2Activity = "";
                    screens.SetHudVisible(false);
                    StopBgm(0.8f);

                    yield return screens.ShowDayBanner($"DAY {state.day}", GameState.GetDaySubtitle(state.day), 1.65f);

                    state.currentSlot = 1;
                    screens.SetHudVisible(true);
                    screens.RefreshHudImmediate();

                    skipMorningToday = state.skipNextMorning;
                    state.skipNextMorning = false;

                    if (state.day == 1)
                    {
                        yield return EventDay1Morning();
                    }
                    else if (state.day == 2)
                    {
                        Bgm("daily", 1.0f);
                        Scene("kamar_siang");
                        Show("kevin_kos", StageSlot.Center, CharacterId.Kevin);
                        yield return Narrate("Cahaya matahari mulai masuk melalui jendela kamar kos. Kevin perlahan membuka matanya dan mencoba mengumpulkan kesadarannya.");
                        yield return Say(CharacterId.Kevin, "Ugh... pagi lagi.");
                        yield return Say(CharacterId.Kevin, "Masih banyak yang harus gue kerjain hari ini.");

                        if (skipMorningToday)
                        {
                            Show("kevin_kos_kaget", StageSlot.Center, CharacterId.Kevin);
                            yield return Narrate("Kevin terlihat masih kelelahan setelah menghabiskan malam dengan karaoke bersama Radit. Ia baru terbangun ketika hari sudah semakin siang.");
                            yield return Say(CharacterId.Kevin, "HAH?! JAM BERAPA INI?!");
                            yield return Say(CharacterId.Kevin, "Astaga, gue kesiangan!");
                            yield return Narrate("Karena bangun terlambat, Kevin kehilangan kesempatan untuk melakukan aktivitas pertamanya hari ini.");
                            Toast("Bangun Kesiangan! • Slot 1 Day 2 Otomatis Dilewati", VNTheme.AccentDanger);
                            yield return Wait(0.8f);
                        }
                        else
                        {
                            yield return Narrate("Kevin bangun seperti biasanya dan bersiap menjalani aktivitas hari ini.");
                            yield return Say(CharacterId.Kevin, "Oke, hari ini harus lebih produktif.");
                        }

                        yield return EventDay2Invite();
                    }
                    else if (state.day == 3)
                    {
                        Bgm("daily", 1.0f);
                        Scene("kamar_malam");
                        Show("kevin_kos", StageSlot.Center, CharacterId.Kevin);
                        yield return Narrate("Kevin terbangun dari tidurnya di kamar kos yang lampunya belum menyala.");
                        Scene("kamar_siang", 0.35f, false);

                        if (skipMorningToday)
                        {
                            Show("kevin_kos_kaget", StageSlot.Center, CharacterId.Kevin);
                            yield return Say(CharacterId.Kevin, "Anjir... jam berapa ini?");
                            yield return Narrate("Kevin terbangun lebih siang dari biasanya karena semalam terlalu larut bermain karaoke bersama Radit.");
                            Show("kevin_kos_kesel", StageSlot.Center, CharacterId.Kevin);
                            yield return Say(CharacterId.Kevin, "Harusnya gue tidur lebih awal...");
                            yield return Narrate("Karena bangun terlambat, Kevin kehilangan kesempatan untuk melakukan aktivitas pertama hari ini.");
                            Toast("Bangun Kesiangan! • Slot 1 Day 3 Otomatis Dilewati", VNTheme.AccentDanger);
                            yield return Wait(0.8f);
                        }
                        else
                        {
                            Show("kevin_kos", StageSlot.Center, CharacterId.Kevin);
                            yield return Say(CharacterId.Kevin, "Hmm... udah pagi aja.");
                            yield return Narrate("Kevin bangun seperti biasa dan menyalakan lampu kamar. Hari ini masih ada banyak hal yang harus dia selesaikan, terutama skripsinya.");
                        }

                        yield return EventDay3Morning();
                    }
                    else if (state.day == 4)
                    {
                        Bgm("daily", 1.0f);
                        Scene("kamar_malam");
                        Show("kevin_kos", StageSlot.Center, CharacterId.Kevin);
                        yield return Narrate("Hari keempat dimulai. Kevin perlahan membuka matanya di kamar kos yang lampunya belum menyala.");
                        Scene("kamar_siang", 0.35f, false);
                        yield return Narrate("Kevin kembali dihadapkan pada rutinitas yang sama: skripsi yang belum selesai, pekerjaan paruh waktu, dan target uang kos serta biaya sidang yang harus ia kejar.");

                        if (skipMorningToday)
                        {
                            Show("kevin_kos_kaget", StageSlot.Center, CharacterId.Kevin);
                            yield return Say(CharacterId.Kevin, "Hah?! Jam berapa ini?!");
                            yield return Narrate("Kevin melihat jam di ponselnya dan langsung menyadari bahwa dirinya bangun kesiangan.");
                            Show("kevin_kos_kesel", StageSlot.Center, CharacterId.Kevin);
                            yield return Say(CharacterId.Kevin, "Aduh, gara-gara karaoke semalam...");
                            yield return Narrate("Karena tidur terlalu larut bersama Radit, Kevin kehilangan kesempatan untuk melakukan aktivitas pertamanya hari ini.");
                            Toast("Bangun Kesiangan! • Slot 1 Day 4 Otomatis Dilewati", VNTheme.AccentDanger);
                            yield return Wait(0.8f);
                        }
                        else
                        {
                            Show("kevin_kos", StageSlot.Center, CharacterId.Kevin);
                            yield return Narrate("Kevin menyalakan lampu kamar dan bangun seperti biasa.");
                            yield return Say(CharacterId.Kevin, "Hmm... masih pagi.");
                            yield return Say(CharacterId.Kevin, "Kayaknya hari ini harus lebih produktif.");
                        }

                        yield return EventDay4Morning();
                    }
                    else if (state.day == 5)
                    {
                        Bgm("daily", 1.0f);
                        Scene("kamar_malam");
                        Show("kevin_kos", StageSlot.Center, CharacterId.Kevin);
                        yield return Narrate("Pagi hari kelima tiba. Kevin terbangun di kamar kos dengan lampu yang belum menyala, masih sedikit teringat kejadian aneh di jalanan semalam.");
                        Scene("kamar_siang", 0.35f, false);

                        if (skipMorningToday)
                        {
                            Show("kevin_kos_kaget", StageSlot.Center, CharacterId.Kevin);
                            yield return Say(CharacterId.Kevin, "Aduh... jam berapa ini?!");
                            yield return Narrate("Kevin melihat layar ponselnya dan menyadari bahwa ia kembali bangun kesiangan.");
                            Show("kevin_kos_kesel", StageSlot.Center, CharacterId.Kevin);
                            yield return Say(CharacterId.Kevin, "Udah semalam ketemu yang aneh-aneh, sekarang kesiangan lagi gara-gara karaoke...");
                            yield return Narrate("Karena tidur terlalu larut bersama Radit, Kevin kehilangan kesempatan untuk melakukan aktivitas pertamanya hari ini.");
                            Toast("Bangun Kesiangan! • Slot 1 Day 5 Otomatis Dilewati", VNTheme.AccentDanger);
                            yield return Wait(0.8f);
                        }
                        else
                        {
                            Show("kevin_kos", StageSlot.Center, CharacterId.Kevin);
                            yield return Narrate("Kevin menyalakan lampu kamar dan duduk sejenak di tepi kasur.");
                            yield return Say(CharacterId.Kevin, "Semalam itu... beneran apa cuma halusinasi sih?");
                            yield return Say(CharacterId.Kevin, "Udahlah, nggak usah dipikirin. Dua hari lagi batas akhir.");
                            yield return Narrate("Kevin menghela napas dan bersiap menjalani aktivitas hari kelimanya.");
                        }

                        yield return EventDay5Invite();
                    }
                    else if (state.day == 6)
                    {
                        Bgm("daily", 1.0f);
                        Scene("kamar_malam");
                        Show("kevin_kos", StageSlot.Center, CharacterId.Kevin);
                        yield return Narrate("Hari keenam tiba. Ini adalah hari terakhir Kevin untuk menyelesaikan segala tanggung jawabnya sebelum batas waktu semester 14 benar-benar ditutup.");
                        Scene("kamar_siang", 0.35f, false);

                        if (skipMorningToday)
                        {
                            Show("kevin_kos_kaget", StageSlot.Center, CharacterId.Kevin);
                            yield return Say(CharacterId.Kevin, "HAH?! GUE KESIANGAN DI HARI TERAKHIR?!");
                            yield return Narrate("Kevin panik melihat jam di ponselnya.");
                            Show("kevin_kos_kesel", StageSlot.Center, CharacterId.Kevin);
                            yield return Say(CharacterId.Kevin, "Gila, gara-gara karaoke semalam... waktu gue tinggal satu slot lagi!");
                            yield return Narrate("Karena bangun terlalu siang, Kevin kehilangan kesempatan terakhirnya pada slot pagi.");
                            Toast("Bangun Kesiangan! • Slot 1 Day 6 Otomatis Dilewati", VNTheme.AccentDanger);
                            yield return Wait(0.8f);
                        }
                        else
                        {
                            Show("kevin_kos", StageSlot.Center, CharacterId.Kevin);
                            yield return Narrate("Kevin menyalakan lampu kamar dan langsung bangkit dari kasurnya.");
                            yield return Say(CharacterId.Kevin, "Hari terakhir... nggak kerasa udah hari keenam aja.");
                            yield return Say(CharacterId.Kevin, "Hari ini harus dimaksimalin. Nggak ada lagi kata besok.");
                        }

                        yield return EventDay6Morning();
                    }
                }

                // -------------------------------------------------------------
                // SLOT 1: PAGI - SIANG
                // -------------------------------------------------------------
                bool runSlot1 = (!resumingMidDay && !skipMorningToday) || (resumingMidDay && state.checkpointId == "slot1");
                if (runSlot1)
                {
                    state.currentSlot = 1;
                    state.checkpointId = "slot1";
                    sceneCheckpointState = state.Clone();
                    screens.SetHudVisible(true);
                    screens.RefreshHudImmediate();

                    Scene("kamar_siang");
                    Show("kevin_kos", StageSlot.Center, CharacterId.Kevin);
                    yield return Narrate("Kevin memutuskan aktivitas pertamanya hari ini.");

                    ActivityType chosen1 = ActivityType.Skripsi;
                    yield return screens.ShowActivitySelector(state.day, 1, a => chosen1 = a);
                    yield return RunActivity(chosen1);
                }

                resumingMidDay = false;

                // -------------------------------------------------------------
                // SLOT 2: SORE - MALAM
                // -------------------------------------------------------------
                state.currentSlot = 2;
                state.checkpointId = "slot2";
                sceneCheckpointState = state.Clone();
                screens.SetHudVisible(true);
                screens.RefreshHudImmediate();

                if (state.day == 2 && state.date1Accepted)
                {
                    state.lastSlot2Activity = "date";
                    yield return EventDay2Date1();
                }
                else if (state.day == 5 && state.date2Accepted)
                {
                    state.lastSlot2Activity = "date";
                    yield return EventDay5Date2();
                }
                else
                {
                    Scene("kamar_siang");
                    Show("kevin_kos", StageSlot.Center, CharacterId.Kevin);
                    if (state.day == 6)
                        yield return Narrate("Langit sore mulai berubah jingga. Ini adalah slot aktivitas terakhir Kevin di sepanjang permainan sebelum hasil akhirnya ditentukan.");
                    else if (state.day == 4)
                        yield return Narrate("Matahari mulai terbenam. Kevin masih memiliki satu slot aktivitas untuk sore hingga malam hari.");
                    else
                        yield return Narrate("Hari mulai beranjak sore. Setelah menyelesaikan aktivitas sebelumnya, Kevin harus menentukan kegiatan berikutnya.");

                    ActivityType chosen2 = ActivityType.Skripsi;
                    yield return screens.ShowActivitySelector(state.day, 2, a => chosen2 = a);
                    yield return RunActivity(chosen2);
                }

                // -------------------------------------------------------------
                // SPECIAL HORROR EVENT MALAM DAY 4
                // -------------------------------------------------------------
                if (state.day == 4)
                {
                    yield return EventDay4Horror();
                }

                // -------------------------------------------------------------
                // PENUTUP MALAM
                // -------------------------------------------------------------
                if (state.day == 1) yield return EventDay1Night();
                else if (state.day == 2) yield return EventDay2Night();
                else if (state.day == 3) yield return EventDay3Night();
                else if (state.day == 5) yield return EventDay5Night();
                else if (state.day == 6) yield return EventDay6Night();

                yield return stage.FadeBlack(true, 0.45f);
                state.day++;
                state.checkpointId = state.day <= 6 ? "day_start" : "day7";
                yield return stage.FadeBlack(false, 0.3f);
            }

            yield return RunDay7Climax();
        }

        private IEnumerator RunPrologue()
        {
            screens.SetHudVisible(false);
            StopBgm(0.6f);
            Scene("black", 0.3f);
            Bgm("night", 1.5f);

            yield return Narrate("Bojongsoang, Kabupaten Bandung.");
            yield return Narrate("Kawasan yang tak pernah tidur bagi ribuan mahasiswa perantau—penuh warung kopi, deretan kosan, suara motor yang bersahutan, dan tumpukan tugas akhir yang seolah tak ada habisnya.");

            Scene("kamar_malam");
            Show("kevin_kos", StageSlot.Center, CharacterId.Kevin);

            yield return Say(CharacterId.Kevin, "Namaku Kevin Nugraha. Umur 24 tahun, asli Jakarta Timur, dan saat ini masih berjuang di semester 14 jurusan Informatika.");
            yield return Say(CharacterId.Kevin, "Hidupku sehari-hari muter di antara kamar kos, kampus, dan kerja paruh waktu demi nutup kebutuhan kos dan biaya kuliah.");

            Scene("belajar_malam");
            Show("kevin_kos", StageSlot.Center, CharacterId.Kevin);
            Sfx("typing");

            yield return Narrate("Di layar laptop yang redup, dokumen skripsinya baru menunjukkan progres 10 persen.");
            Show("kevin_kos_kesel", StageSlot.Center, CharacterId.Kevin);
            yield return Say(CharacterId.Kevin, "Minggu ini adalah kesempatan terakhirku sebelum batas akhir semester 14 ditutup. Kalau gagal lulus, artinya Drop Out sudah di depan mata.");
            Show("kevin_kos", StageSlot.Center, CharacterId.Kevin);
            yield return Say(CharacterId.Kevin, "Di sisi lain, tabunganku sekarang cuma Rp200.000. Aku harus mengumpulkan minimal Rp400.000 di akhir Hari ke-6 untuk biaya kos dan administrasi sidang.");

            Sfx("notif");
            yield return Narrate("Ponsel Kevin bergetar di atas meja. Pesan masuk dari Alya.");
            yield return Chat(CharacterId.Alya, "Bub, jangan begadang terus ya! Besok mulai minggu yang baru, semangat skripsinya! Aku selalu dukung kamu kok!");
            Show("kevin_kos_senyum", StageSlot.Center, CharacterId.Kevin);
            yield return Say(CharacterId.Kevin, "Itu Alya Kinanti—pacarku, mahasiswi Antropologi asal Bandung yang selalu ramah, perhatian, dan sabar ngadepin sifat cuekku.");
            EndChat();
            Show("kevin_kos", StageSlot.Center, CharacterId.Kevin);
            yield return Say(CharacterId.Kevin, "Aku nggak boleh ngecewain dia, tapi aku juga nggak boleh gagal lulus. Tujuh hari ke depan... semuanya tergantung bagaimana aku membagi waktuku.");

            yield return stage.FadeBlack(true, 0.5f);
            Scene("black", 0.1f);
            yield return stage.FadeBlack(false, 0.2f);
        }
    }
}
