import unittest


class RequiredCheckProbe(unittest.TestCase):
    def test_required_check_is_reported_as_failed(self):
        self.fail("Intentional failure for branch protection verification")
