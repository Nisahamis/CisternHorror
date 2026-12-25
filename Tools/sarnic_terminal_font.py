"""Source for the project's original, grid-drawn terminal lettering."""
from pathlib import Path
import unicodedata

from fontTools.fontBuilder import FontBuilder
from fontTools.pens.ttGlyphPen import TTGlyphPen


# Each row stores five pixels in its low five bits. Lowercase has an x-height
# of five pixels, and the four descending forms use the two rows below baseline.
UPPER = {
    "A": [14, 17, 17, 31, 17, 17, 17], "B": [30, 17, 17, 30, 17, 17, 30],
    "C": [14, 17, 16, 16, 16, 17, 14], "D": [30, 17, 17, 17, 17, 17, 30],
    "E": [31, 16, 16, 30, 16, 16, 31], "F": [31, 16, 16, 30, 16, 16, 16],
    "G": [14, 17, 16, 23, 17, 17, 15], "H": [17, 17, 17, 31, 17, 17, 17],
    "I": [14, 4, 4, 4, 4, 4, 14], "J": [7, 2, 2, 2, 2, 18, 12],
    "K": [17, 18, 20, 24, 20, 18, 17], "L": [16, 16, 16, 16, 16, 16, 31],
    "M": [17, 27, 21, 21, 17, 17, 17], "N": [17, 25, 25, 21, 19, 19, 17],
    "O": [14, 17, 17, 17, 17, 17, 14], "P": [30, 17, 17, 30, 16, 16, 16],
    "Q": [14, 17, 17, 17, 21, 18, 13], "R": [30, 17, 17, 30, 20, 18, 17],
    "S": [15, 16, 16, 14, 1, 1, 30], "T": [31, 4, 4, 4, 4, 4, 4],
    "U": [17, 17, 17, 17, 17, 17, 14], "V": [17, 17, 17, 17, 17, 10, 4],
    "W": [17, 17, 17, 21, 21, 27, 17], "X": [17, 17, 10, 4, 10, 17, 17],
    "Y": [17, 17, 10, 4, 4, 4, 4], "Z": [31, 1, 2, 4, 8, 16, 31],
    "0": [14, 17, 19, 21, 25, 17, 14], "1": [4, 12, 20, 4, 4, 4, 31],
    "2": [14, 17, 1, 2, 4, 8, 31], "3": [30, 1, 1, 14, 1, 1, 30],
    "4": [2, 6, 10, 18, 31, 2, 2], "5": [31, 16, 16, 30, 1, 1, 30],
    "6": [14, 16, 16, 30, 17, 17, 14], "7": [31, 1, 2, 4, 8, 8, 8],
    "8": [14, 17, 17, 14, 17, 17, 14], "9": [14, 17, 17, 15, 1, 1, 14],
}
LOWER = {
    "a": [14, 1, 15, 17, 15], "c": [14, 17, 16, 17, 14],
    "e": [14, 17, 31, 16, 15], "m": [26, 21, 21, 21, 21],
    "n": [30, 17, 17, 17, 17], "o": [14, 17, 17, 17, 14],
    "r": [22, 25, 16, 16, 16], "s": [15, 16, 14, 1, 30],
    "u": [17, 17, 17, 19, 13], "v": [17, 17, 17, 10, 4],
    "w": [17, 17, 21, 21, 10], "x": [17, 10, 4, 10, 17],
    "z": [31, 2, 4, 8, 31], "ı": [12, 4, 4, 4, 14],
}
TALL = {
    "b": [16, 16, 22, 25, 17, 17, 30], "d": [1, 1, 13, 19, 17, 17, 15],
    "f": [6, 9, 8, 30, 8, 8, 8], "h": [16, 16, 22, 25, 17, 17, 17],
    "i": [4, 0, 12, 4, 4, 4, 14], "k": [16, 16, 18, 20, 24, 20, 18],
    "l": [12, 4, 4, 4, 4, 4, 14], "t": [8, 8, 30, 8, 8, 9, 6],
}
DESCENDING = {
    "g": [15, 17, 17, 19, 13, 1, 14], "j": [2, 0, 6, 2, 2, 2, 2, 18, 12],
    "p": [30, 17, 17, 25, 22, 16, 16], "q": [15, 17, 17, 19, 13, 1, 1],
    "y": [17, 17, 17, 19, 13, 1, 14],
}
PUNCTUATION = {
    ".": [0, 0, 0, 0, 0, 4, 4], ",": [0, 0, 0, 0, 0, 4, 4, 8],
    ":": [0, 4, 4, 0, 4, 4, 0], ";": [0, 4, 4, 0, 4, 4, 8],
    "!": [4, 4, 4, 4, 4, 0, 4], "?": [14, 17, 1, 2, 4, 0, 4],
    "-": [0, 0, 0, 14, 0, 0, 0], "—": [0, 0, 0, 31, 0, 0, 0],
    "+": [0, 4, 4, 31, 4, 4, 0], "/": [1, 1, 2, 4, 8, 16, 16],
    "(": [2, 4, 8, 8, 8, 4, 2], ")": [8, 4, 2, 2, 2, 4, 8],
    "'": [4, 4, 8, 0, 0, 0, 0], "’": [4, 4, 8, 0, 0, 0, 0],
    "‘": [4, 8, 8, 0, 0, 0, 0], '"': [10, 10, 0, 0, 0, 0, 0],
    "“": [10, 20, 20, 0, 0, 0, 0], "”": [10, 10, 20, 0, 0, 0, 0],
    "…": [0, 0, 0, 0, 0, 0, 21], "·": [0, 0, 0, 4, 0, 0, 0],
    "–": [0, 0, 0, 30, 0, 0, 0], "&": [12, 18, 20, 8, 21, 18, 13],
    "%": [17, 2, 4, 4, 8, 16, 17], "×": [0, 17, 10, 4, 10, 17, 0],
    "Ⅱ": [10, 10, 10, 10, 10, 10, 10], "→": [0, 4, 2, 31, 2, 4, 0],
    "↑": [4, 14, 21, 4, 4, 4, 4], " ": [], "\u00A0": [],
}

patterns = {character: (rows, 7) for character, rows in UPPER.items()}
patterns.update({character: (rows, 5) for character, rows in LOWER.items()})
patterns.update({character: (rows, 7) for character, rows in TALL.items()})
patterns.update({character: (rows, len(rows) - 2) for character, rows in DESCENDING.items()})
patterns.update({character: (rows, 7) for character, rows in PUNCTUATION.items()})
for character in "ÇçĞğİÖöŞşÜüÂâÎîÛû":
    base, accent = unicodedata.normalize("NFD", character)
    rows, top = patterns[base]
    if accent == "\u0327":
        patterns[character] = (rows + [4, 8], top)
    else:
        marks = {"\u0308": [10], "\u0307": [4], "\u0306": [17, 14], "\u0302": [4, 10]}
        accent_rows = marks[accent] + [0]
        patterns[character] = (accent_rows + rows, top + len(accent_rows))


def draw(rows, top):
    pen = TTGlyphPen(None)
    min_x = 500
    for row, bits in enumerate(rows):
        column = 0
        while column < 5:
            if not bits & (16 >> column):
                column += 1
                continue
            start = column
            while column < 5 and bits & (16 >> column):
                column += 1
            left = 36 + start * 86
            right = 36 + column * 86
            bottom = (top - row - 1) * 86
            min_x = min(min_x, left)
            pen.moveTo((left, bottom))
            pen.lineTo((left, bottom + 86))
            pen.lineTo((right, bottom + 86))
            pen.lineTo((right, bottom))
            pen.closePath()
    return pen.glyph(), (502, min_x if min_x < 500 else 0)


glyphs, metrics, cmap = {}, {}, {}
glyphs[".notdef"], metrics[".notdef"] = draw([31, 17, 21, 21, 17, 17, 31], 7)
for character, (rows, top) in patterns.items():
    name = f"uni{ord(character):04X}"
    cmap[ord(character)] = name
    glyphs[name], metrics[name] = draw(rows, top)

font = FontBuilder(1000, isTTF=True)
font.setupGlyphOrder(list(glyphs))
font.setupCharacterMap(cmap)
font.setupGlyf(glyphs)
font.setupHorizontalMetrics(metrics)
font.setupHorizontalHeader(ascent=880, descent=-180)
font.setupNameTable({
    "familyName": "Sarnic Terminal", "styleName": "Regular",
    "uniqueFontIdentifier": "SarnicTerminal-1.0", "fullName": "Sarnic Terminal",
    "psName": "SarnicTerminal-Regular", "version": "Version 1.0",
})
font.setupOS2(sTypoAscender=880, sTypoDescender=-180, usWinAscent=880, usWinDescent=180)
font.setupPost(isFixedPitch=1)
font.font.recalcTimestamp = False
font.font["head"].created = font.font["head"].modified = 3800000000
destination = Path(__file__).resolve().parents[1] / "Assets/SarnicGorsel/Fonts/SarnicTerminal.ttf"
destination.parent.mkdir(parents=True, exist_ok=True)
font.save(destination)
