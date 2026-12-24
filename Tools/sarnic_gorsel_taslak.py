"""Draw the in-project pixel-art review plates. Requires Pillow. No source art is downloaded."""

from math import cos, hypot, sin
from pathlib import Path
from random import Random
from PIL import Image, ImageDraw

ROOT = Path(__file__).resolve().parents[1] / "Assets" / "Sprites"
WORLD = ROOT / "GotikTaslak"
UI = ROOT / "NisaVekil"
NEW = ROOT / "NisaRevizyon"
NEW.mkdir(exist_ok=True)


def rgb(hex_value):
    return tuple(bytes.fromhex(hex_value))


def mix(a, b, amount):
    return tuple(round(v + (k - v) * amount) for v, k in zip(a, b))


def plane(width, height):
    image = Image.new("RGBA", (width, height))
    return image, ImageDraw.Draw(image)


def stone(d, box, rng, tone, fracture=False):
    x, y, x1, y1 = box
    lo, hi = rgb("191e26"), rgb("7b7b71")
    fill = mix(lo, hi, tone)
    d.rectangle(box, fill=fill, outline=rgb("20252a"))
    d.line((x + 1, y + 1, x1 - 1, y + 1), fill=mix(fill, hi, .39))
    d.line((x + 1, y + 2, x + 1, y1 - 2), fill=mix(fill, hi, .21))
    d.line((x + 2, y1 - 1, x1 - 1, y1 - 1), fill=mix(fill, lo, .52))
    for _ in range(max(1, (x1 - x) * (y1 - y) // 8)):
        px, py = rng.randint(x + 1, x1 - 1), rng.randint(y + 1, y1 - 1)
        d.point((px, py), fill=mix(fill, hi if rng.random() < .42 else lo, rng.uniform(.14, .43)))
    if fracture and x1 - x > 7:
        a = x + rng.randint(3, x1 - x - 3)
        d.line([(a, y), (a - 2, y + 2), (a - 1, y + 4), (a - 4, min(y1, y + 7))], fill=lo)
        d.point((a - 2, y + 4), fill=mix(fill, hi, .33))


def masonry():
    for v in range(4):
        rng = Random(440 + v)
        for kind in ("Duvar", "Zemin"):
            im, d = plane(32, 32)
            d.rectangle((0, 0, 31, 31), fill="#171d22")
            if kind == "Duvar":
                for row, y in enumerate((0, 8, 16, 24)):
                    cuts = (0, 12 + (row % 2) * 8, 31)
                    for left, right in zip(cuts, cuts[1:]):
                        stone(d, (left, y, right, y + 7), rng, rng.uniform(.34, .60), rng.random() < .6)
                for _ in range(8 + v * 3):
                    x, y = rng.randrange(32), rng.randrange(32)
                    d.line((x, y, min(31, x + rng.randrange(1, 6)), y), fill=rng.choice(("#353a2c", "#242f27", "#454735")))
            else:
                stone(d, (0, 0, 31, 31), rng, .49 + .055 * v, True)
                for n in range(3):
                    x, y = rng.randrange(4, 27), rng.randrange(4, 27)
                    d.line([(x, y), (x + 2, y + 1), (x + 5, y)], fill="#3b3e3b")
                d.line((3, 28, 28, 28), fill="#292e32")
            im.save(WORLD / f"{kind}{v}.png")
    for part in range(3):
        im, d = plane(32, 32)
        rng = Random(650 + part)
        d.rectangle((2, 0, 29, 31), fill="#262b30")
        for x in range(5, 28):
            lit = max(0, 1 - abs(x - 11) / 18)
            col = mix(rgb("303541"), rgb("8d8471"), .48 * lit + (.12 if x % 5 == 1 else 0))
            d.line((x, 0, x, 31), fill=col)
            for _ in range(4):
                d.point((x, rng.randrange(32)), fill=mix(col, rgb("20252d"), .36))
        if part != 1:
            y = 1 if part == 0 else 23
            d.rectangle((0, y, 31, y + 7), fill="#333944", outline="#1b2228")
            d.line((1, y + 1, 30, y + 1), fill="#a19479")
            for x in range(4, 29, 6):
                d.polygon([(x, y + 2), (x + 3, y + 4), (x, y + 6), (x - 2, y + 4)], fill="#635d4f")
        d.line([(17, 5), (15, 10), (18, 15), (17, 24)], fill="#22262c")
        d.point((18, 16), fill="#8a7e6c")
        im.save(WORLD / f"Kolon{part}.png")


MINERALS = {
    "Kirmizi": ("984133", "eb9270", "322124"),
    "Mavi": ("346781", "8ad4df", "1b3448"),
    "Yesil": ("557147", "b2d47b", "263b35"),
    "Sari": ("9a7132", "f2d07b", "49382b"),
    "Mor": ("674d84", "c7a0df", "382b48"),
}


def seal(d, number, x, y, color):
    paths = [
        [(-5, 3), (0, -5), (5, 3), (-5, 3)],
        [(-5, 0), (0, -5), (5, 0), (0, 5), (-5, 0)],
        [(-5, -3), (0, 4), (5, -3), (0, -1), (-5, -3)],
        [(0, -5), (0, 5), (-5, 0), (5, 0)],
        [(-5, 4), (-5, -2), (0, -5), (5, -2), (5, 4)],
    ]
    d.line([(x + px, y + py) for px, py in paths[number]], fill=color, width=1)


def platforms():
    for number, (name, dyes) in enumerate(MINERALS.items()):
        base, light, dark = map(rgb, dyes)
        for state in range(3):
            rng = Random(87 + number)
            im, d = plane(40, 40)
            shift = (0, 3, 8)[state]
            points = [(6, 4), (33, 4), (37, 9), (37, 30), (32, 36), (7, 36), (2, 31), (2, 10)]
            d.polygon(points, fill="#121a22")
            d.polygon([(3, 28), (36, 28), (33, 34), (7, 34)], fill="#3b3935")
            d.line((8, 35, 32, 35), fill="#0e171e")
            for x in (9, 15, 23, 29):
                d.line((x, 28, x, 33), fill="#1b2226")
                d.point((x + 1, 32), fill="#6d645a")
            def shape(points, color):
                d.polygon([(x, y + shift) for x, y in points], fill=color)
            opacity = 1 if state < 2 else .64
            shape([(6, 5), (33, 5), (36, 9), (36, 26), (32, 30), (7, 30), (3, 26), (3, 10)], "#534637")
            shape([(7, 6), (32, 6), (35, 10), (35, 23), (31, 28), (8, 28), (4, 24), (4, 11)], "#b49b6f")
            shape([(9, 8), (30, 8), (33, 11), (33, 22), (29, 26), (10, 26), (7, 23), (7, 12)], dark)
            shape([(10, 9), (29, 9), (32, 12), (32, 21), (28, 25), (11, 25), (8, 22), (8, 13)], mix(rgb("122330"), base, opacity))
            for _ in range(62):
                x, y = rng.randint(9, 30), rng.randint(11, 23)
                d.point((x, y + shift), fill=mix(base, light if rng.random() < .4 else dark, rng.uniform(.16, .46)))
            d.line([(10, 10 + shift), (15, 10 + shift), (18, 12 + shift)], fill=mix(base, light, .47))
            d.line([(28, 21 + shift), (24, 23 + shift), (24, 25 + shift)], fill=dark)
            d.polygon([(20, 11 + shift), (27, 17 + shift), (20, 23 + shift), (13, 17 + shift)], fill=mix(dark, base, .25))
            seal(d, number, 20, 17 + shift, mix(base, light, .88) if state != 2 else base)
            for x, y in ((6, 11), (34, 11), (6, 23), (34, 23)):
                d.rectangle((x - 1, y + shift - 1, x + 1, y + shift + 1), fill="#534332")
                d.point((x, y + shift - 1), fill="#dbc195")
            if state == 2:
                for y in (25, 30, 34, 37):
                    d.line((4 + y % 6, y, 36 - y % 4, y), fill=(45, 90, 99, 94))
            im.save(WORLD / f"{name}{state}.png")


def water():
    for i in range(3):
        im, d = plane(32, 32)
        rng = Random(880 + i)
        for y in range(32):
            for x in range(32):
                ripple = .49 + .19 * cos(y * .69 + sin(x * .17 + i) * 2) + .13 * sin(x * .32 + y * .29)
                d.point((x, y), fill=mix(rgb("081721"), rgb("1c3b42"), ripple * .52))
        for j in range(15):
            x, y = rng.randrange(32), rng.randrange(32)
            d.line((x, y, min(31, x + rng.randint(1, 5)), y), fill=rng.choice(("#17363e", "#24474d", "#1d3942", "#0e2732")))
        im.save(WORLD / f"Su{i}.png")
    for i in range(6):
        im, d = plane(96, 128)
        rng = Random(445)
        for j in range(100):
            x, y = rng.randrange(1, 94), rng.randrange(1, 127)
            length = rng.randint(2, 12)
            alpha = int((.48 + .48 * sin(j * .8 + i * 1.047)) * 63)
            d.line((x, y, min(95, x + length), y), fill=(83 + j % 48, 141 + j % 38, 150, alpha))
            if j % 8 == 0:
                d.line((x + 1, y + 1, min(95, x + length // 2), y + 1), fill=(47, 131, 151, alpha // 2))
        im.save(WORLD / f"Dalga{i}.png")
    im, d = plane(64, 30)
    for radius, alpha in ((29, 170), (23, 104), (17, 58)):
        for n in range(64):
            a = n / 64 * 6.283
            if n % 13 < 10:
                d.point((round(31 + cos(a) * radius), round(14 + sin(a) * radius * .37)), fill=(134, 186, 177, alpha))
    im.save(NEW / "SuHalkasi.png")
    im, d = plane(93, 37)
    for y in range(37):
        for x in range(93):
            center = 18 + 4 * sin(x * .13)
            body = hypot((x - 43) / 40, (y - center) / 12)
            t = max(0, 1 - body)
            if t > 0:
                d.point((x, y), fill=(2, 7, 13, round(t * (133 + 25 * sin(x * .19 + y * .52)))))
    im.save(NEW / "DerinlikGolgesi.png")


def fenerci(pose, frame):
    im, d = plane(32, 40)
    ink, cloth, edge = "#111921", "#424652", "#828076"
    drape, leather, brass = "#29343d", "#563d33", "#aa8150"
    walk = pose in ("Kuzey", "Guney", "Dogu", "Bati")
    step = (0, 2, 0, -2)[frame % 4] if walk else 0
    jump = (2, 5, 7)[frame] if pose == "Zipla" else 0
    crouch = (3, 2, 0)[frame] if pose == "Inis" else 0
    breath = (0, 1, 1, 0)[frame % 4] if pose == "Bekle" else abs(step) // 2
    y = jump + breath - crouch
    side = pose in ("Dogu", "Bati")
    back = pose == "Kuzey"
    if pose == "Olum" and frame > 1:
        d.polygon([(2, 34), (6, 30), (16, 29), (23, 32), (27, 35), (20, 37), (4, 37)], fill=ink)
        d.polygon([(5, 34), (10, 30), (16, 31), (20, 34), (12, 36)], fill=cloth)
        d.line([(7, 33), (13, 31), (16, 32)], fill=edge)
        if frame < 4:
            d.rectangle((25, 33, 29, 35), fill=brass)
            d.point((27, 34), fill="#ffc672")
        return im
    def poly(points, color):
        d.polygon([(x, py - y) for x, py in points], fill=color)
    for x, turn in ((10, step), (18, -step)):
        a = 33 - jump + turn // 2
        d.polygon([(x, a), (x + 4, a), (x + 4, a + 4), (x - 1, a + 4)], fill=ink)
        d.line((x, a + 2, x + 2, a + 2), fill="#65584f")
    poly([(7, 18), (12, 14), (18, 14), (23, 18), (24 + step // 2, 34), (20, 37), (16, 35), (12, 37), (5, 36)], ink)
    poly([(8, 20), (13, 16), (19, 16), (21, 20), (23 + step // 2, 33), (19, 35), (16, 33), (8, 36), (6, 34)], cloth)
    poly([(18, 18), (21, 20), (22, 31), (20, 34), (17, 30), (15, 34), (14, 33)], drape)
    poly([(10, 20), (12, 18), (11, 27), (8, 33), (8, 30)], edge)
    poly([(10, 25), (20, 24), (21, 26), (10, 28)], leather)
    poly([(16, 25), (18, 25), (18, 27), (16, 27)], brass)
    dx = 2 if side else 0
    poly([(x + dx, py) for x, py in [(8, 14), (10, 7), (14, 3), (18, 4), (22, 9), (22, 15), (19, 19), (12, 19)]], ink)
    poly([(x + dx, py) for x, py in [(10, 13), (12, 8), (15, 5), (18, 6), (20, 10), (20, 16), (16, 18), (12, 17)]], cloth)
    poly([(x + dx, py) for x, py in [(11, 11), (14, 7), (17, 6), (15, 9), (13, 10)]], edge)
    if not back:
        poly([(14 + dx, 12), (18 + dx, 10), (20 + dx, 13), (18 + dx, 16), (15 + dx, 16)], "#242831")
        d.point((18 + dx, 13 - y), fill="#f0d0a1")
    else:
        d.line([(12, 15 - y), (16, 17 - y), (20, 13 - y)], fill="#6d716b")
    poly([(19, 21), (23, 23), (25, 20), (26, 22), (24, 26), (21, 25)], leather)
    poly([(23, 17), (26, 16), (29, 19), (29, 24), (26, 26), (23, 24)], "#352a27")
    poly([(24, 18), (28, 18), (28, 24), (24, 24)], brass)
    poly([(25, 19), (27, 19), (27, 23), (25, 23)], "#fcc47c")
    d.point((26, 21 + frame % 2 - y), fill="#fff1b8")
    d.line((24, 25 - y, 28, 25 - y), fill="#573e31")
    if pose == "Bati":
        im = im.transpose(Image.Transpose.FLIP_LEFT_RIGHT)
    if pose == "Olum" and frame == 1:
        im = im.rotate(-25, resample=Image.Resampling.NEAREST, center=(16, 34))
    return im


def relic(name, motif, seed):
    im, d = plane(32, 64)
    rng = Random(seed)
    d.polygon([(4, 57), (3, 19), (6, 12), (16, 2), (25, 10), (29, 18), (29, 56)], fill="#151e25")
    d.line([(4, 56), (4, 20), (7, 12), (16, 3), (25, 12), (28, 20), (28, 56)], fill="#645f50", width=2)
    d.line([(7, 53), (7, 21), (16, 8), (25, 21), (25, 53)], fill="#383c3b")
    for y in (55, 58, 61):
        d.rectangle((2, y, 29, y + 1), fill=rng.choice(("#625b4a", "#4d514b", "#30383a")))
    if motif == "bronze":
        d.polygon([(16, 9), (24, 21), (23, 42), (16, 49), (8, 42), (8, 21)], fill="#4d4536", outline="#8f7b55")
        for x, y in ((16, 20), (16, 31), (16, 42)):
            seal(d, 1, x, y, "#b19663")
        for y in range(13, 51, 7):
            d.point((10 + y % 3, y), fill="#466057")
    if motif == "bough":
        for x in (10, 14, 18, 22):
            d.line((x, 21, x, 52), fill="#575e4a")
            d.line((x + 1, 21, x + 1, 52), fill="#272e2a")
        for i in range(10):
            x = rng.randint(7, 25)
            d.line([(x, 1), (x - 2, 15), (x + 2, 30), (x - 3, 38 + i * 2)], fill=rng.choice(("#66744a", "#475d42", "#304837")))
        for i in range(35):
            x, y = rng.randint(5, 26), rng.randint(6, 48)
            if (x + y) % 3 == 0:
                d.line((x, y, x + 2, y - 1), fill="#7e8750")
    if motif == "statue":
        d.polygon([(15, 13), (19, 13), (22, 18), (20, 25), (25, 32), (26, 49), (8, 51), (9, 39), (12, 27), (11, 22)], fill="#545b63")
        d.polygon([(13, 17), (16, 14), (18, 16), (16, 23), (12, 26)], fill="#959188")
        d.line([(16, 27), (18, 32), (15, 41), (15, 48)], fill="#3a4249")
        d.line([(20, 18), (16, 21), (19, 25), (13, 35), (16, 39)], fill="#232932")
        d.polygon([(23, 51), (29, 47), (31, 51), (28, 56)], fill="#737471")
    if motif == "chains":
        for x in (10, 20):
            for y in range(7, 52, 6):
                d.ellipse((x + (y % 4) // 2, y, x + 5, y + 7), outline=("#936b4f" if y % 4 else "#563f34"))
                d.point((x + 2, y + 1), fill="#b88c65")
    im.save(NEW / f"{name}.png")


GLYPHS = ("01111/11000/11000/01110/00011/00011/11110",
          "00100/01110/11011/11011/11111/11011/11011",
          "11110/11011/11011/11110/11100/11010/11011",
          "11001/11101/11101/11011/11011/11001/11001",
          "111/010/010/010/010/010/111",
          "01111/11000/11000/11000/11000/11000/01111")


def wordmark():
    im, d = plane(224, 78)
    pos = 12
    for index, glyph in enumerate(GLYPHS):
        rows = glyph.split("/")
        for y, row in enumerate(rows):
            for x, bit in enumerate(row):
                if bit != "1":
                    continue
                a, b = pos + x * 6, 8 + y * 8
                d.rectangle((a - 1, b + 4, a + 6, b + 10), fill="#292126")
                d.rectangle((a, b, a + 5, b + 7), fill=mix(rgb("fff1c4"), rgb("ab7548"), y / 8))
                if (x * 5 + y * 7) % 6 == 0:
                    d.point((a + 4, b + 4), fill="#8e654a")
                if y in (0, 6):
                    d.line((a - 1, b, a + 6, b), fill="#ffdf9e")
        if index == 5:
            d.line([(pos + 16, 62), (pos + 18, 66), (pos + 13, 70), (pos + 10, 68)], fill="#d49a64", width=3)
        pos += len(rows[0]) * 6 + 6
    im.save(NEW / "SarnicLogo.png")


def vault(name, dark, glow, cover):
    w, h = 216, 384
    im, d = plane(w, h)
    rng = Random(3701 if cover else 250)
    dark, glow = rgb(dark), rgb(glow)
    for y in range(h):
        for x in range(w):
            r = hypot((x - 108) / 135, (y - 173) / 162)
            shade = max(0, 1 - r)
            grain = .015 * sin(x * 2.3 + y * 1.6) + .018 * cos(x * .49 - y * .62)
            shade = min(1, max(0, shade + grain))
            d.point((x, y), fill=mix(dark, glow, shade))
    # Small broken joints establish scale between the major arches.
    for y in range(18, 233, 6):
        for x in range(10 + (y % 12), w - 10, 11):
            if rng.random() < .13:
                continue
            near_arch = min(1, abs(x - 108) / 93)
            local = im.getpixel((x, y))[:3]
            color = mix(local, dark, (.13 + rng.random() * .25) * near_arch)
            end = x + rng.randint(3, 9)
            d.line((x, y, end, y), fill=color)
            if rng.random() < .46:
                d.line((x + 1, y - 1, end - 1, y - 1), fill=mix(local, glow, .17))
            d.point((x, y + 1), fill=color)
    # Receding pointed arches. Their feet meet the reflected waterline.
    for i in range(4, -1, -1):
        a = 87 - i * 14
        top, floor = 31 + i * 29, 259 - i * 10
        arch = [(108 - a, floor), (108 - a, top + 61), (113 - a, top + 48),
                (123 - a, top + 34), (108, top), (93 + a, top + 34), (103 + a, top + 48),
                (108 + a, top + 61), (108 + a, floor)]
        depth = mix(rgb("141d26"), rgb("6e6354"), .25 + .10 * (4 - i))
        d.line(arch, fill=dark, width=max(5, 14 - i * 2))
        d.line([(x + (2 if x < 108 else -2), y + 2) for x, y in arch], fill=depth, width=max(2, 5 - i))
        for (x, y), (u, v) in zip(arch, arch[1:]):
            length = hypot(x - u, y - v)
            if length < 8:
                continue
            for k in range(4, int(length), max(4, 9 - i)):
                f = k / length
                px, py = x + (u - x) * f, y + (v - y) * f
                nx, ny = (y - v) / length, (u - x) / length
                step = 4 - i * .45
                d.line((px - nx * step, py - ny * step, px + nx * step, py + ny * step),
                       fill=mix(dark, depth, rng.uniform(.28, .56)))
                d.point((px + nx * 2, py + ny * 2), fill=mix(depth, glow, .4))
        for direction in (-1, 1):
            x = 108 + direction * a
            for y in range(top + 76, floor, 10):
                d.line((x - 3, y, x + 3, y), fill=mix(depth, glow, .18))
                if i < 3:
                    d.point((x - direction * 4, y - 4), fill=depth)
    d.polygon([(94, 219), (94, 196), (100, 184), (108, 177), (116, 184), (122, 196), (122, 219)],
              fill=mix(glow, rgb("e9b47a"), .42 if cover else .13))
    if cover:
        d.polygon([(97, 216), (97, 197), (102, 186), (108, 182), (114, 188), (119, 198), (119, 216)], fill="#b38e64")
        d.polygon([(100, 216), (100, 199), (108, 189), (117, 201), (117, 216)], fill="#c5a274")
        for y in range(193, 217):
            span = min(9, (y - 189) // 2)
            for x in range(108 - span, 109 + span):
                light = max(0, 1 - hypot((x - 110) / 13, (y - 214) / 27))
                d.point((x, y), fill=mix(rgb("af875d"), rgb("ffe4a5"), light * .96))
        d.line((96, 219, 122, 219), fill="#ebba77")
        for x, y in ((46, 201), (172, 201), (61, 213), (157, 213)):
            d.line((x, y - 3, x, y + 4), fill="#6f5746")
            d.point((x, y - 2), fill="#f7bd78")
    for i in range(235):
        y = rng.randint(220, h - 1)
        x = rng.randrange(3, w - 4)
        light = max(0, 1 - abs(x - 108) / 102) * (1 - (y - 218) / 210)
        if cover and abs(x - 108) < 16 + (y - 219) * .13:
            light *= 1.28
        d.line((x, y, min(w - 2, x + rng.randint(1, 14)), y), fill=mix(dark, glow, min(1, light) * rng.uniform(.17, .71)))
    if cover:
        for y in range(221, 345, 3):
            x = 108 + round(sin(y * .65) * ((y - 219) / 24))
            span = rng.randrange(2, 15)
            light = mix(dark, rgb("ca9c69"), max(.12, .86 - (y - 221) / 150) * rng.uniform(.46, 1))
            d.line((x - span, y, x + span, y), fill=light)
    # Foreground ledge and torn masonry frame.
    for x, direction in ((0, 1), (215, -1)):
        d.polygon([(x, 0), (x + 19 * direction, 0), (x + 16 * direction, 60), (x + 15 * direction, 216),
                   (x + 28 * direction, 272), (x, 294)], fill=mix(dark, glow, .14))
        for y in range(0, 267, 9):
            edge = rng.randrange(4, 14) + int(7 * abs(cos(y * .018)))
            d.line((x, y, x + direction * edge, y), fill=mix(dark, glow, .24), width=6)
            d.point((x + direction * edge, y - 2), fill=mix(dark, glow, .44))
            d.line((x + 10 * direction, y + 2, x + direction * min(19, edge + 2), y + 2), fill=dark)
        for y in (51, 211, 250):
            d.line((x, y, x + direction * 24, y), fill=mix(dark, glow, .48), width=2)
            d.line((x, y + 3, x + direction * 22, y + 3), fill=mix(dark, glow, .27))
    if cover:
        # Hand-placed stepping stones and the foreground lantern bearer.
        for x, y, width in ((89, 303, 49), (73, 281, 38), (105, 261, 33), (91, 243, 24)):
            d.polygon([(x, y), (x + width - 6, y - 3), (x + width, y + 3), (x + width - 3, y + 8), (x + 4, y + 7)], fill="#232c32", outline="#4a5051")
            for _ in range(width // 2):
                px, py = rng.randrange(x + 4, x + width - 3), rng.randrange(y + 1, y + 6)
                d.point((px, py), fill=rng.choice(("#35404a", "#26343e", "#454b4b")))
            d.line([(x + 9, y + 5), (x + 17, y + 2), (x + 25, y + 3)], fill="#172631")
        for py in range(265, 327):
            for px in range(89, 156):
                light = max(0, 1 - hypot((px - 116) / 34, (py - 293) / 29))
                if light > .2:
                    base = im.getpixel((px, py))[:3]
                    d.point((px, py), fill=mix(base, rgb("e0a260"), light * light * .30))
        player = fenerci("Kuzey", 0)
        im.alpha_composite(player, (89, 270))
        for i in range(24):
            x, y = rng.randint(112, 141), rng.randint(286, 320)
            if hypot(x - 116, (y - 293) * .75) < 17:
                d.point((x, y), fill=rng.choice(("#976745", "#624a3a", "#b47f51")))
    im.save(UI / (name + ".png"))


def trims():
    im, d = plane(40, 40)
    d.polygon([(0, 7), (3, 7), (3, 3), (7, 3), (7, 0), (32, 0), (32, 3), (36, 3), (36, 7),
               (39, 7), (39, 32), (36, 32), (36, 36), (32, 36), (32, 39), (7, 39), (7, 36),
               (3, 36), (3, 32), (0, 32)], fill="#392f35")
    d.polygon([(2, 8), (6, 8), (6, 5), (8, 5), (8, 2), (31, 2), (31, 5), (34, 5), (34, 8),
               (37, 8), (37, 31), (34, 31), (34, 34), (31, 34), (31, 37), (8, 37), (8, 34),
               (5, 34), (5, 31), (2, 31)], fill="#151d28", outline="#b18a64")
    d.line((9, 4, 30, 4), fill="#634c48")
    d.line((9, 35, 30, 35), fill="#4d4149")
    for x, y in ((7, 7), (32, 7), (7, 32), (32, 32)):
        d.point((x, y), fill="#d3ad73")
    im.save(UI / "Panel.png")
    im, d = plane(144, 64)
    for y in range(64):
        for x in range(144):
            envelope = sin(x / 143 * 3.1416) ** 2 * sin(y / 63 * 3.1416) ** 2
            grain = .6 + .21 * sin(x * .12 + y * .33) + .18 * cos(x * .063 - y * .25)
            d.point((x, y), fill=(92, 126, 144, round(envelope * grain * 95)))
    im.save(NEW / "KapakPus.png")
    im, d = plane(24, 9)
    for x in (6, 17):
        d.polygon([(x - 3, 4), (x, 2), (x + 3, 3), (x + 2, 5), (x - 1, 6)], fill="#a44b3e")
        d.point((x, 4), fill="#ffac72")
    im.save(NEW / "KapakGoz.png")


if __name__ == "__main__":
    masonry()
    platforms()
    water()
    for pose, count in dict(Bekle=4, Dogu=4, Bati=4, Kuzey=4, Guney=4, Zipla=3, Inis=3, Olum=5).items():
        for frame in range(count):
            fenerci(pose, frame).save(UI / f"{pose}{frame}.png")
    relic("BronzAdak", "bronze", 9)
    relic("KokluParmaklik", "bough", 41)
    relic("KirikHeykel", "statue", 42)
    relic("PasliZincir", "chains", 56)
    wordmark()
    trims()
    vault("KapakSarnic", "0b111b", "776452", True)
    vault("Menu", "0b1420", "304d55", False)
    vault("Sonuc", "150e1b", "56404e", False)
