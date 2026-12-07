import importlib.util
import pathlib
import sys
import unittest

SOURCE = pathlib.Path(__file__).resolve().parents[1] / "corrected" / "mini_ges_muhendislik_araci.py"
SPEC = importlib.util.spec_from_file_location("mini_ges", SOURCE)
mini_ges = importlib.util.module_from_spec(SPEC)
sys.modules[SPEC.name] = mini_ges
SPEC.loader.exec_module(mini_ges)


def normal_design(**overrides):
    values = dict(
        panel_power_w=400.0,
        panel_vmp_v=34.0,
        panel_voc_v=41.0,
        panel_imp_a=11.8,
        panel_isc_a=12.5,
        voc_temp_coefficient_percent_per_c=-0.28,
        panels_in_series=10,
        parallel_strings_on_one_mppt=2,
        minimum_design_temperature_c=-10.0,
        mppt_min_voltage_v=120.0,
        mppt_max_voltage_v=500.0,
        inverter_max_dc_voltage_v=600.0,
        mppt_max_input_current_a=30.0,
        mppt_max_short_circuit_current_a=40.0,
        daily_sun_hours=4.5,
        performance_ratio=0.8,
        inverter_ac_power_kw=8.0,
        ac_voltage_v=400.0,
        power_factor=0.99,
        phases=3,
    )
    values.update(overrides)
    return mini_ges.Design(**values)


class MiniGesTests(unittest.TestCase):
    def test_nominal_case_units_and_cold_voc(self):
        result = mini_ges.calculate(normal_design())
        self.assertEqual(result["panel_count"], 20)
        self.assertAlmostEqual(result["dc_power_kw"], 8.0)
        self.assertAlmostEqual(result["daily_energy_kwh_estimate"], 28.8)
        self.assertAlmostEqual(result["cold_string_voc_v"], 450.18)
        self.assertTrue(result["string_vmp_in_mppt_window_at_stc"])
        self.assertTrue(result["cold_voc_within_inverter_limit"])
        self.assertTrue(result["input_current_within_limit"])
        self.assertTrue(result["short_circuit_current_within_limit"])
        self.assertAlmostEqual(result["ac_current_at_inverter_rated_power_a"], 8_000 / (3**0.5 * 400 * 0.99))

    def test_cold_voc_over_inverter_limit_is_flagged(self):
        result = mini_ges.calculate(normal_design(panels_in_series=14))
        self.assertFalse(result["cold_voc_within_inverter_limit"])

    def test_mppt_voltage_window_is_checked(self):
        result = mini_ges.calculate(normal_design(panels_in_series=16))
        self.assertFalse(result["string_vmp_in_mppt_window_at_stc"])

    def test_working_current_limit_is_checked(self):
        result = mini_ges.calculate(normal_design(mppt_max_input_current_a=20.0))
        self.assertFalse(result["input_current_within_limit"])

    def test_short_circuit_current_limit_is_checked(self):
        result = mini_ges.calculate(normal_design(mppt_max_short_circuit_current_a=20.0))
        self.assertFalse(result["short_circuit_current_within_limit"])

    def test_voc_must_exceed_vmp(self):
        for voc in (33.0, 34.0):
            with self.subTest(voc=voc), self.assertRaisesRegex(ValueError, "Voc"):
                mini_ges.calculate(normal_design(panel_voc_v=voc))

    def test_isc_must_exceed_imp(self):
        for isc in (11.7, 11.8):
            with self.subTest(isc=isc), self.assertRaisesRegex(ValueError, "Isc"):
                mini_ges.calculate(normal_design(panel_isc_a=isc))

    def test_zero_strings_are_rejected(self):
        with self.assertRaisesRegex(ValueError, "pozitif tam sayı"):
            mini_ges.calculate(normal_design(parallel_strings_on_one_mppt=0))

    def test_invalid_power_factor_is_rejected(self):
        with self.assertRaisesRegex(ValueError, "Güç faktörü"):
            mini_ges.calculate(normal_design(power_factor=0.0))

    def test_single_phase_current_formula(self):
        result = mini_ges.calculate(normal_design(phases=1, ac_voltage_v=230.0, power_factor=1.0))
        self.assertAlmostEqual(result["ac_current_at_inverter_rated_power_a"], 8_000 / 230.0)


if __name__ == "__main__":
    unittest.main()
