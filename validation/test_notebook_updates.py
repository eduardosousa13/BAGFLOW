"""Notebook syntax/provenance checks; paired inference tests require analysis dependencies."""
import json
from pathlib import Path
import unittest

HERE = Path(__file__).parent


class NotebookSourceTests(unittest.TestCase):
    def test_all_generated_cells_compile(self):
        notebook = json.loads((HERE / 'BAGFLOW_validation.ipynb').read_text(encoding='utf-8'))
        for index, cell in enumerate(notebook['cells']):
            if cell['cell_type'] == 'code':
                compile(''.join(cell['source']), f'cell {index}', 'exec')

    def test_historical_result_and_reference_provenance_retained(self):
        notebook = json.loads((HERE / 'BAGFLOW_validation.ipynb').read_text(encoding='utf-8'))
        text = '\n'.join(''.join(c['source']) for c in notebook['cells'])
        self.assertIn('p=0,038', text)
        self.assertIn('Python de referência', text)
        self.assertIn('não são exportações Unity', text)


try:
    import pandas as pd
    import bagflow_analysis as ba
except ImportError:
    ba = None


@unittest.skipIf(ba is None, 'Analysis dependencies unavailable')
class PairedDifferenceTests(unittest.TestCase):
    def test_matches_by_seed_and_uses_difference_uncertainty(self):
        left = pd.DataFrame({'seed': [1, 2, 3], 'x': [1002., 2004., 3006.]})
        right = pd.DataFrame({'seed': [3, 1, 2], 'x': [3000., 1000., 2000.]})
        result = ba.paired_difference(left, right, 'x')
        self.assertEqual(result['n'], 3)
        self.assertAlmostEqual(result['média'], 4)
        self.assertAlmostEqual(result['EP'], 2 / (3 ** .5))
        self.assertLess(result['IC95 inferior'], 4)
        self.assertGreater(result['IC95 superior'], 4)

    def test_rejects_missing_duplicate_and_nonfinite_pairs(self):
        left = pd.DataFrame({'seed': [1, 2], 'x': [1., 2.]})
        for right in [pd.DataFrame({'seed': [1, 3], 'x': [1., 2.]}),
                      pd.DataFrame({'seed': [1, 1], 'x': [1., 2.]}),
                      pd.DataFrame({'seed': [1, 2], 'x': [1., float('nan')]})]:
            with self.assertRaises(ValueError):
                ba.paired_difference(left, right, 'x')


if __name__ == '__main__':
    unittest.main()
