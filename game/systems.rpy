## Bojongsoang Story — Core Game Systems & Balancing Variables
## Strictly aligned with GDD v1.1, Master Notes, and Note Mekanisme Status Final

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
default last_slot2_activity = ""    # Tracking lokasi aktivitas Slot 2 (untuk transisi Horror Day 4)

# Tracking event & variasi dialog aktivitas
default date1_accepted = False
default date2_accepted = False
default date_scheduled_today = False
default thesis_count = 0
default kurir_count = 0
default barista_count = 0
default warnet_count = 0
default karaoke_count = 0
default day4_horror_done = False

# Toast notifikasi perubahan status
default toast_message = ""
default toast_accent = "#f59e0b"

# Konstanta Balancing Final (GDD v1.1 & Note Mekanisme Status)
define START_MONEY = 200000
define START_THESIS = 10
define START_LOVE = 40

define REWARD_KURIR = 75000     # Sama dengan Barista (+Rp75.000)
define REWARD_BARISTA = 75000   # Sama dengan Kurir (+Rp75.000)
define REWARD_THESIS = 18       # +18% per sesi (5x = 100%)

define COST_WARNET = 30000      # Khusus Slot 1 (-Rp30.000)
define COST_DATE = 30000        # Khusus Slot 2 Day 2 & Day 5 (-Rp30.000)

define REWARD_DATE_LOVE = 30    # Menerima Date (+30%)
define PENALTY_DATE_LOVE = -20  # Menolak Date (-20%)

define TARGET_MONEY = 400000    # Target akhir Day 6: >= Rp400.000
define TARGET_THESIS = 100      # Target akhir Day 6: 100%
define TARGET_LOVE_GOOD = 50    # Target Affection Cukup: >= 50%
define TARGET_LOVE_PROPOSAL = 100  # Bonus adegan melamar di Good Ending: 100%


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

    def can_afford_warnet():
        """Cek apakah uang cukup untuk Warnet tanpa mengganggu biaya Date yang sudah diterima hari ini."""
        needed = COST_WARNET + (COST_DATE if store.date_scheduled_today else 0)
        return store.money >= needed

    def get_slot_name(slot_num):
        if slot_num == 1:
            return "Slot 1 • Pagi–Siang"
        elif slot_num == 2:
            return "Slot 2 • Sore–Malam"
        return "Malam"

    def get_day_subtitle(d):
        subtitles = {
            1: "Awal Perjuangan",
            2: "Waktu untuk Kita",
            3: "Tanggung Jawab yang Menumpuk",
            4: "Malam yang Tidak Biasa",
            5: "Date Kedua Bersama Alya",
            6: "Hari Terakhir Aktivitas",
            7: "Hari Penentuan Masa Depan",
        }
        return subtitles.get(d, "Kisah di Bojongsoang")

    def evaluate_ending():
        """
        Menentukan salah satu dari 6 Ending Final sesuai GDD v1.1 & Master Notes:
        1. good_proposal  : Skripsi 100%, Uang >= 400k, Affection == 100% (Good Ending + Bonus Melamar)
        2. good           : Skripsi 100%, Uang >= 400k, Affection >= 50%  (Good Ending tanpa melamar)
        3. success_cost   : Skripsi 100%, Uang >= 400k, Affection < 50%   (Success Comes at a Cost)
        4. humble         : Skripsi 100%, Uang < 400k,  Affection >= 50%  (A Humble New Beginning)
        5. graduated_loss : Skripsi 100%, Uang < 400k,  Affection < 50%   (Lulus, tetapi Kehilangan Banyak Hal)
        6. worst          : Skripsi < 100%, Uang < 400k, Affection < 50%  (The Worst Outcome)
        7. dropout        : Skripsi < 100%, dan minimal salah satu Uang >= 400k atau Affection >= 50% (Drop Out)
        """
        money_ok = store.money >= TARGET_MONEY
        thesis_ok = store.thesis >= TARGET_THESIS
        love_ok = store.love >= TARGET_LOVE_GOOD
        love_max = store.love >= TARGET_LOVE_PROPOSAL

        if thesis_ok and money_ok and love_max:
            return "good_proposal"
        elif thesis_ok and money_ok and love_ok:
            return "good"
        elif thesis_ok and money_ok and not love_ok:
            return "success_cost"
        elif thesis_ok and not money_ok and love_ok:
            return "humble"
        elif thesis_ok and not money_ok and not love_ok:
            return "graduated_loss"
        elif not thesis_ok and not money_ok and not love_ok:
            return "worst"
        else:
            return "dropout"

    def show_toast(msg, color="#f59e0b"):
        """Tampilkan notifikasi perubahan status sementara."""
        store.toast_message = msg
        store.toast_accent = color
        renpy.show_screen("status_toast")
