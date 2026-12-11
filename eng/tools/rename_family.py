"""Rewrites the family name of a font so two instances can coexist in one app."""
import sys

from fontTools.ttLib import TTFont

path, family, subfamily = sys.argv[1], sys.argv[2], sys.argv[3]

font = TTFont(path)
full_name = f"{family} {subfamily}"
postscript_name = full_name.replace(" ", "")

values = {
    1: family,          # family
    2: subfamily,       # subfamily
    3: f"{full_name};MavUI",  # unique id
    4: full_name,       # full name
    6: postscript_name,  # postscript name
    16: family,         # typographic family
    17: subfamily,      # typographic subfamily
    21: family,         # WWS family
    22: subfamily,      # WWS subfamily
}

for record in font["name"].names:
    if record.nameID in values:
        record.string = values[record.nameID]

font.save(path)
print(f"renamed {path} -> {family}")
