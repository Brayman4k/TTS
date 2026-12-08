"""Static checks only: never starts TTS, opens windows, or accesses credentials/APIs."""
import json
import re
from pathlib import Path

root = Path(__file__).resolve().parents[1]
languages = ("en", "es", "fr", "de", "zh-CN", "ja", "hi")
catalogs = {}

def unique_pairs(pairs):
    result = {}
    for key, value in pairs:
        assert key not in result, f"Duplicate translation: {key}"
        result[key] = value
    return result

for language in languages:
    catalog = json.loads((root / "TTS" / "Locales" / (language + ".locale")).read_text(encoding="utf-8"), object_pairs_hook=unique_pairs)
    assert catalog and all(isinstance(v, str) and v.strip() for v in catalog.values())
    for key, value in catalog.items():
        assert "\ufffd" not in key + value, (language, key)
        assert re.findall(r"\{\d+\}", key) == re.findall(r"\{\d+\}", value), (language, key)
        if "|*." in key:
            assert key.split("|")[1:] == value.split("|")[1:], (language, key)
    catalogs[language] = catalog

keys = set(catalogs["en"])
assert all(set(catalog) == keys for catalog in catalogs.values())
used = set()
for source in (root / "TTS").glob("*.cs"):
    for literal in re.findall(r'L\.T\(("(?:\\.|[^"\\])*")\)', source.read_text(encoding="utf-8-sig")):
        used.add(json.loads(literal))
assert not used - keys, f"Missing translations: {used - keys}"
readmes = [root / "README.md"] + [root / ("README." + language + ".md") for language in languages]
assert len(readmes) == 8
for readme in readmes:
    content = readme.read_text(encoding="utf-8")
    assert len(content) > 1000, readme
    for link in re.findall(r'\]\((README[^)]+\.md)\)', content):
        assert (root / link).is_file(), (readme, link)
project = (root / "TTS" / "TTS.csproj").read_text(encoding="utf-8")
assert 'Locales\\*.locale' in project and 'TTS.Locales.%(Filename).locale' in project
assert "README*.md" in (root / "installer" / "build.ps1").read_text(encoding="utf-8-sig")
print(f"PASS: {len(keys)} keys in {len(catalogs)} translated catalogs + Portuguese source; {len(used)} referenced keys; 8 linked READMEs; packaging declarations.")
