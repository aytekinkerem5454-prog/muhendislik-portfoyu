# ====== MINI GES MÜHENDISLIK ARACI ======

# Panel bilgileri
panel_guc = float(input("Panel gücü (W): "))
vmp = float(input("Panel çalışma voltajı Vmp (V): "))
imp = float(input("Panel akımı Imp (A): "))

# MPPT bilgileri
mppt_max_volt = float(input("MPPT max voltaj (V): "))
mppt_max_akim = float(input("MPPT max akım (A): "))

# Seri panel sayısı
seri_panel = int(input("Seri bağlanacak panel sayısı: "))
paralel_string = int(input("Paralel string sayısı: "))

# Faz seçimi
faz = int(input("Faz tipi seç (1 = Monofaze, 3 = Trifaze): "))

# Güneşlenme süresi
gunes_saati = float(input("Günlük ortalama güneşlenme süresi (saat): "))


print("\n--- HESAPLAMA SONUÇLARI ---")

# Toplam panel sayısı
toplam_panel = seri_panel * paralel_string
print("Toplam panel sayısı:", toplam_panel)

# Toplam DC güç
toplam_dc_guc = toplam_panel * panel_guc
print("Toplam DC güç (W):", toplam_dc_guc)

# Günlük üretim
gunluk_uretim = (toplam_dc_guc / 1000) * gunes_saati
print("Tahmini günlük üretim (kWh):", round(gunluk_uretim, 2))

# MPPT voltaj kontrol
toplam_volt = seri_panel * vmp
print("Toplam string voltajı:", toplam_volt, "V")

if toplam_volt > mppt_max_volt:
    print("⚠️ UYARI: MPPT voltaj sınırı aşıldı!")
else:
    print("✓ MPPT voltaj uygun")

# MPPT akım kontrol
toplam_akim = paralel_string * imp
print("Toplam akım:", toplam_akim, "A")

if toplam_akim > mppt_max_akim:
    print("⚠️ UYARI: MPPT akım sınırı aşıldı!")
else:
    print("✓ MPPT akım uygun")

# AC tarafı akım hesabı
if faz == 1:
    ac_akim = toplam_dc_guc / 230
    print("Monofaze tahmini çıkış akımı (A):", round(ac_akim, 2))
elif faz == 3:
    ac_akim = toplam_dc_guc / (400 * 1.732)
    print("Trifaze tahmini faz başı akım (A):", round(ac_akim, 2))
else:
    print("Faz seçimi hatalı")

print("\nSistem analizi tamamlandı.")