from math import pi
from asset_tools import Asset, material

VARIAN = 1  # Pilih 1 sampai 4 sebelum mengekspor.
colors = (
    (0.78, 0.39, 0.13), (0.15, 0.65, 0.65),
    (0.68, 0.20, 0.24), (0.49, 0.39, 0.74),
)
asset = Asset(f"A-13 Kunci segel {VARIAN}")
brass = material("A13 Kuningan", (0.55, 0.31, 0.09), metal=0.7)
symbol = material(f"A13 Simbol {VARIAN}", colors[VARIAN - 1])

asset.box("Batang", (0.025, 0.015, 0.095), (0, 0, 0.054), brass, 0.003)
asset.box("Gigi", (0.034, 0.015, 0.02), (0.012, 0, 0.02), brass, 0.002)
asset.cylinder("Kepala segel", 0.045, 0.018, (0, 0, 0.126), brass, sides=12, along_y=True)
if VARIAN in (1, 2):
    sides = 24 if VARIAN == 1 else 3
    asset.cylinder("Simbol timbul", 0.023, 0.008, (0, -0.012, 0.126),
                   symbol, sides=sides, along_y=True)
else:
    badge = asset.box("Simbol timbul", (0.031, 0.008, 0.031),
                      (0, -0.012, 0.126), symbol, 0.002)
    if VARIAN == 4:
        badge.rotation_euler.y = pi / 4
asset.select()