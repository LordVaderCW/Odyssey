# Copyright (C) 2026 LordVaderCW
# SPDX-License-Identifier: GPL-3.0-only
# Local publication fixes for Doxygen 1.18 output; preserve upstream asset notices.
from pathlib import Path
import re, sys
root = Path(sys.argv[1]).resolve()
source_html = root / '_resource_import_service_8cs_source.html'
source_text = source_html.read_text(encoding='utf-8')
redirects = {}
for type_name in ('Write', 'Source'):
    missing = 'class_odyssey_1_1_classes_1_1_systems_1_1_resources_1_1_resource_import_plan_1_1_' + type_name.lower() + '.html'
    if (root / missing).exists(): continue
    # Link to the actual source definition when Doxygen omits this internal type's page.
    line = next(line for line in source_text.splitlines() if 'class' in line and re.search(r'\b' + type_name + r'\b', re.sub('<[^>]+>', '', line)) and 'internal' in line and 'sealed' in line)
    anchor = re.search(r'id="(l\d+)"', line).group(1)
    redirects['href="' + missing + '"'] = 'href="' + source_html.name + '#' + anchor + '"'
changed = 0
for path in root.glob('*.html'):
    contents = path.read_text(encoding='utf-8')
    updated = contents
    for old, new in redirects.items(): updated = updated.replace(old,new)
    if updated != contents:
        path.write_text(updated,encoding='utf-8',newline='\n')
        changed += 1
search_path = root / 'search/search.js'
search = search_path.read_text(encoding='utf-8')
old = """    }
  }
});

/* @license-end */"""
new = """    }
  } else if (document.getElementById('MSearchField') && typeof searchBox !== 'undefined') {
    // Odyssey publication adjustment (2026): this full-sidebar template omits
    // doxygen-config. Initialise the bundled client-side search in that case.
    init_search();
  }
});

/* @license-end */"""
if 'Odyssey publication adjustment' not in search:
    if search.count(old) != 1: raise RuntimeError('Unexpected Doxygen search initialisation; inspect before publishing.')
    search_path.write_text(search.replace(old,new),encoding='utf-8',newline='\n')
print(f'Prepared local search; corrected source-definition links in {changed} pages.')
