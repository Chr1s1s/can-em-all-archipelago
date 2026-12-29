"""Validate the research graph and build an installable APWorld."""
import json
from bisect import bisect_right
from collections import Counter
from graphlib import TopologicalSorter
from pathlib import Path
from zipfile import ZIP_DEFLATED, ZipFile

ROOT = Path(__file__).resolve().parents[1]
WORLD = ROOT / "canemall"
FILES = ("__init__.py", "archipelago.json", "research.json")
groups = json.loads((WORLD / FILES[2]).read_text(encoding="utf-8"))
rows = [r for _, family in groups.values() for r in family]
ids = {r[0] for r in rows}
assert len(groups) == len({v[0] for v in groups.values()}) == 67
assert len(rows) == len(ids) == len({r[1] for r in rows}) == 251
assert ids == set(range(2, 232)) | set(range(253, 274))
assert all(int(k) == family[0][0] for k, (_, family) in groups.items())
graph = TopologicalSorter({i: parents for i, _, parents, _ in rows})
assert set(graph.static_order()) == ids
counts = Counter(bisect_right((1000, 50000, 1000000, 10000000), r[3]) for r in rows)
assert [counts[k] for k in range(5)] == [57, 56, 58, 40, 40]
compile((WORLD / FILES[0]).read_bytes(), FILES[0], "exec")
target = ROOT / "dist" / "canemall.apworld"
target.parent.mkdir(exist_ok=True)
with ZipFile(target, "w", ZIP_DEFLATED) as archive:
    for name in FILES:
        archive.write(WORLD / name, "canemall/" + name)
with ZipFile(target) as archive:
    assert archive.testzip() is None
    assert len(archive.namelist()) == len(FILES)
print("Validated 251 locations, 67 groups and five tiers:", target)
