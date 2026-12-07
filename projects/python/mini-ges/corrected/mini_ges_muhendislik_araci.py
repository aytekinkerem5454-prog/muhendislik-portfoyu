#!/usr/bin/env python3
"""Rule-of-thumb PV string checks; not a substitute for a complete system design."""

from __future__ import annotations

from dataclasses import dataclass
import math


@dataclass(frozen=True)
class Design:
    panel_power_w: float
    panel_vmp_v: float
    panel_voc_v: float
    panel_imp_a: float
    panel_isc_a: float
    voc_temp_coefficient_percent_per_c: float
    panels_in_series: int
    parallel_strings_on_one_mppt: int
    minimum_design_temperature_c: float
    mppt_min_voltage_v: float
    mppt_max_voltage_v: float
    inverter_max_dc_voltage_v: float
    mppt_max_input_current_a: float
    mppt_max_short_circuit_current_a: float
    daily_sun_hours: float
    performance_ratio: float
    inverter_ac_power_kw: float
    ac_voltage_v: float
    power_factor: float
    phases: int


def _positive(name: str, value: float) -> None:
    if not math.isfinite(value) or value <= 0:
        raise ValueError(f"{name} pozitif ve sonlu olmalıdır.")


def calculate(design: Design) -> dict[str, float | bool | str]:
    positive_fields = {
        "Panel gücü": design.panel_power_w,
        "Panel Vmp": design.panel_vmp_v,
        "Panel Voc": design.panel_voc_v,
        "Panel Imp": design.panel_imp_a,
        "Panel Isc": design.panel_isc_a,
        "MPPT en düşük gerilimi": design.mppt_min_voltage_v,
        "MPPT en yüksek gerilimi": design.mppt_max_voltage_v,
        "İnverter en yüksek DC gerilimi": design.inverter_max_dc_voltage_v,
        "MPPT en yüksek giriş akımı": design.mppt_max_input_current_a,
        "MPPT en yüksek kısa devre akımı": design.mppt_max_short_circuit_current_a,
        "Günlük güneşlenme süresi": design.daily_sun_hours,
        "İnverter AC gücü": design.inverter_ac_power_kw,
        "AC gerilimi": design.ac_voltage_v,
    }
    for name, value in positive_fields.items():
        _positive(name, value)

    if design.panel_voc_v <= design.panel_vmp_v:
        raise ValueError("Panel Voc, Vmp değerinden büyük olmalıdır.")
    if design.panel_isc_a <= design.panel_imp_a:
        raise ValueError("Panel Isc, Imp değerinden büyük olmalıdır.")
    if design.panels_in_series <= 0 or design.parallel_strings_on_one_mppt <= 0:
        raise ValueError("Seri panel ve paralel string sayıları pozitif tam sayı olmalıdır.")
    if design.panels_in_series != int(design.panels_in_series):
        raise ValueError("Seri panel sayısı tam sayı olmalıdır.")
    if design.parallel_strings_on_one_mppt != int(design.parallel_strings_on_one_mppt):
        raise ValueError("Paralel string sayısı tam sayı olmalıdır.")
    if design.phases not in (1, 3):
        raise ValueError("Faz sayısı 1 veya 3 olmalıdır.")
    if not math.isfinite(design.minimum_design_temperature_c):
        raise ValueError("En düşük tasarım sıcaklığı sonlu olmalıdır.")
    if not math.isfinite(design.voc_temp_coefficient_percent_per_c) or design.voc_temp_coefficient_percent_per_c >= 0:
        raise ValueError("Voc sıcaklık katsayısı datasheet'teki negatif yüzde/°C değeri olmalıdır.")
    if not design.mppt_min_voltage_v < design.mppt_max_voltage_v:
        raise ValueError("MPPT gerilim aralığında en düşük değer en yüksek değerden küçük olmalıdır.")
    if not math.isfinite(design.performance_ratio) or not 0 < design.performance_ratio <= 1:
        raise ValueError("Performans oranı 0'dan büyük ve 1'e eşit veya küçük olmalıdır.")
    if design.daily_sun_hours > 24:
        raise ValueError("Günlük güneşlenme süresi 24 saati aşamaz.")
    if not math.isfinite(design.power_factor) or not 0 < design.power_factor <= 1:
        raise ValueError("Güç faktörü 0'dan büyük ve 1'e eşit veya küçük olmalıdır.")

    panel_count = design.panels_in_series * design.parallel_strings_on_one_mppt
    total_dc_power_w = panel_count * design.panel_power_w
    daily_energy_kwh = total_dc_power_w / 1000 * design.daily_sun_hours * design.performance_ratio
    string_vmp_v = design.panels_in_series * design.panel_vmp_v

    temperature_delta_c = design.minimum_design_temperature_c - 25.0
    voc_cold_per_panel_v = design.panel_voc_v * (
        1 + design.voc_temp_coefficient_percent_per_c / 100 * temperature_delta_c
    )
    string_voc_cold_v = design.panels_in_series * voc_cold_per_panel_v
    mppt_input_current_a = design.parallel_strings_on_one_mppt * design.panel_imp_a
    mppt_short_circuit_current_a = design.parallel_strings_on_one_mppt * design.panel_isc_a

    if design.phases == 1:
        ac_current_a = design.inverter_ac_power_kw * 1000 / (design.ac_voltage_v * design.power_factor)
    else:
        ac_current_a = design.inverter_ac_power_kw * 1000 / (
            math.sqrt(3) * design.ac_voltage_v * design.power_factor
        )

    return {
        "panel_count": panel_count,
        "dc_power_kw": total_dc_power_w / 1000,
        "daily_energy_kwh_estimate": daily_energy_kwh,
        "string_vmp_v_at_stc": string_vmp_v,
        "string_vmp_in_mppt_window_at_stc": design.mppt_min_voltage_v <= string_vmp_v <= design.mppt_max_voltage_v,
        "cold_string_voc_v": string_voc_cold_v,
        "cold_voc_within_inverter_limit": string_voc_cold_v <= design.inverter_max_dc_voltage_v,
        "mppt_input_current_a": mppt_input_current_a,
        "input_current_within_limit": mppt_input_current_a <= design.mppt_max_input_current_a,
        "mppt_short_circuit_current_a": mppt_short_circuit_current_a,
        "short_circuit_current_within_limit": mppt_short_circuit_current_a <= design.mppt_max_short_circuit_current_a,
        "ac_current_at_inverter_rated_power_a": ac_current_a,
        "assumption": "Bütün paralel stringler tek MPPT üzerinde kabul edildi; Vmp sıcaklık değişimi ve mevzuat katsayıları ayrıca doğrulanmalıdır.",
    }


def read_design() -> Design:
    print("Panel ve inverter datasheet değerlerini kullanın.")
    return Design(
        panel_power_w=float(input("Panel gücü (W): ")),
        panel_vmp_v=float(input("Panel Vmp (V): ")),
        panel_voc_v=float(input("Panel Voc, STC (V): ")),
        panel_imp_a=float(input("Panel Imp (A): ")),
        panel_isc_a=float(input("Panel Isc (A): ")),
        voc_temp_coefficient_percent_per_c=float(input("Voc sıcaklık katsayısı (%/°C, negatif): ")),
        panels_in_series=int(input("Seri panel sayısı: ")),
        parallel_strings_on_one_mppt=int(input("Bu MPPT'ye bağlı paralel string sayısı: ")),
        minimum_design_temperature_c=float(input("En düşük tasarım hücre sıcaklığı (°C): ")),
        mppt_min_voltage_v=float(input("İnverter MPPT alt gerilim sınırı (V): ")),
        mppt_max_voltage_v=float(input("İnverter MPPT üst gerilim sınırı (V): ")),
        inverter_max_dc_voltage_v=float(input("İnverter azami DC gerilimi (V): ")),
        mppt_max_input_current_a=float(input("MPPT azami çalışma giriş akımı (A): ")),
        mppt_max_short_circuit_current_a=float(input("MPPT azami kısa devre akımı (A): ")),
        daily_sun_hours=float(input("Eşdeğer günlük güneşlenme saati: ")),
        performance_ratio=float(input("Varsayılan performans oranı (0-1): ")),
        inverter_ac_power_kw=float(input("İnverter AC aktif güç sınırı (kW): ")),
        ac_voltage_v=float(input("AC hat gerilimi (V): ")),
        power_factor=float(input("Güç faktörü (0-1): ")),
        phases=int(input("Faz sayısı (1 veya 3): ")),
    )


def main() -> int:
    try:
        results = calculate(read_design())
    except (ValueError, OverflowError) as error:
        print(f"Girdi hatası: {error}")
        return 2

    print("\n--- Yaklaşık tasarım kontrolleri ---")
    for name, value in results.items():
        if isinstance(value, bool):
            print(f"{name}: {'UYGUN' if value else 'SINIR DIŞI'}")
        elif isinstance(value, float):
            print(f"{name}: {value:.2f}")
        else:
            print(f"{name}: {value}")
    print("Sonuçlar ön tasarım kontrolüdür; datasheet, mevzuat ve yetkin mühendislik incelemesinin yerini tutmaz.")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
