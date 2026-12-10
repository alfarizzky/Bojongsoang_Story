## Bojongsoang Story — Core Game Systems & Balancing Variables
## Strictly aligned with GDD Draft 1.0 & Note Mekanisme Status

## =============================================================================
## STATUS AWAL & VARIABEL PERMAINAN
## =============================================================================

default day = 1
default current_slot = 1  # 1 = Pagi-Siang, 2 = Sore-Malam

# Tiga status utama (Nilai awal Day 1)
default money = 200000    # Rp200.000
default thesis = 10       # 10% (maks 100%)
default love = 40         # 40% (0% - 100%)

# Mekanisme khusus
default skip_next_morning = False   # True jika karaoke di Slot 2 kemarin
default hud_visible = False         # Tampilkan Status HUD saat gameplay aktif

# Tracking event & variasi dialog aktivitas
default date1_accepted = False
default date2_accepted = False
default thesis_count = 0
default kurir_count = 0
default barista_count = 0
default warnet_count = 0
default karaoke_count = 0
default day4_horror_done = False

# Toast notifikasi perubahan status
default toast_message = ""
default toast_accent = "#f59e0b"

# Konstanta Balancing (Ringkasan Nilai untuk Programmer)
define START_MONEY = 200000
define START_THESIS = 10
define START_LOVE = 40

define REWARD_KURIR = 65000
define REWARD_BARISTA = 75000
define REWARD_THESIS = 18

define COST_WARNET = 10000
define COST_DATE = 30000

define REWARD_DATE_LOVE = 30
define PENALTY_DATE_LOVE = -20

define TARGET_MONEY = 400000
define TARGET_THESIS = 100
define TARGET_LOVE_GOOD = 50
define TARGET_LOVE_SPECIAL = 100


init python:
    def format_rupiah(amount):
        """Format integer rupiah menjadi string Rp200.000."""
        val = max(0, int(amount))
        return "Rp{:,}".format(val).replace(",", ".")

    def add_money(delta):
        """Ubah uang pemain; tidak boleh di bawah Rp0."""
        store.money = max(0, store.money + int(delta))

    def add_thesis(delta):
        """Ubah progres skripsi; dibatasi 0% - 100%."""
        store.thesis = max(0, min(100, store.thesis + int(delta)))

    def add_love(delta):
        """Ubah Love Meter Alya; dibatasi 0% - 100%."""
        store.love = max(0, min(100, store.love + int(delta)))

    def can_afford(cost):
        """Cek apakah uang cukup untuk membayar aktivitas."""
        return store.money >= int(cost)

    def get_slot_name(slot_num):
        if slot_num == 1:
            return "Slot 1 • Pagi–Siang"
        elif slot_num == 2:
            return "Slot 2 • Sore–Malam"
        return "Malam"

    def get_day_subtitle(d):
        subtitles = {
            1: "Awal Perjuangan di Bojongsoang",
            2: "Rindu di Tengah Kesibukan",
            3: "Badai Revisi & Bimbingan",
            4: "Malam Sunyi Jalan Bojongsoang",
            5: "Momen Berharga Bersama Alya",
            6: "Hari Terakhir Menuju Penentuan",
            7: "Hari Penentuan Masa Depan",
        }
        return subtitles.get(d, "Kisah di Bojongsoang")

    def evaluate_ending():
        """
        Menentukan ending berdasarkan status akhir Day 7:
        - Special Ending: Uang >= 400.000, Skripsi == 100%, Love == 100%
        - Good Ending:    Uang >= 400.000, Skripsi == 100%, Love >= 50%
        - Bad Ending:     Tidak memenuhi seluruh syarat Good Ending
        """
        if store.money >= TARGET_MONEY and store.thesis >= TARGET_THESIS and store.love >= TARGET_LOVE_SPECIAL:
            return "special"
        elif store.money >= TARGET_MONEY and store.thesis >= TARGET_THESIS and store.love >= TARGET_LOVE_GOOD:
            return "good"
        else:
            return "bad"

    def get_missing_targets():
        """Daftar target Good Ending yang belum terpenuhi untuk narasi Bad Ending."""
        missing = []
        if store.money < TARGET_MONEY:
            missing.append("uang")
        if store.thesis < TARGET_THESIS:
            missing.append("skripsi")
        if store.love < TARGET_LOVE_GOOD:
            missing.append("love")
        return missing

    def show_toast(msg, color="#f59e0b"):
        """Tampilkan notifikasi perubahan status sementara."""
        store.toast_message = msg
        store.toast_accent = color
        renpy.show_screen("status_toast")
