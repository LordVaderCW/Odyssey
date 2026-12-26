"""The active interpreter must launch MFA after a provider installation is moved."""
import importlib.util
from pathlib import Path
import sys
import unittest
from unittest.mock import patch, Mock

sys.dont_write_bytecode = True
spec = importlib.util.spec_from_file_location("align_phonemes", Path(__file__).resolve().parents[2] / "OdysseyLipSync/Providers/align_phonemes.py")
worker = importlib.util.module_from_spec(spec)
spec.loader.exec_module(worker)

class RelocatedAlignment(unittest.TestCase):
    def test_uses_active_python_module(self):
        with patch.object(worker.subprocess, "run", return_value=Mock(returncode=0)) as run:
            worker.run_mfa(["align", "corpus"], Path("job"))
        self.assertEqual(run.call_args.args[0], [sys.executable, "-m", "montreal_forced_aligner", "align", "corpus"])

    def test_propagates_failure(self):
        with patch.object(worker.subprocess, "run", return_value=Mock(returncode=1)):
            with self.assertRaises(RuntimeError):
                worker.run_mfa(["align"], Path("job"))

if __name__ == "__main__":
    unittest.main()
