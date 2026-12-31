from math import radians
from asset_tools import Asset, material

asset = Asset("A-14 Konsol pengaman")
steel = material("A14 Rangka", (0.13, 0.19, 0.21), metal=0.45)
trim = material("A14 Bingkai", (0.035, 0.05, 0.06))
screen = material("A14 Layar", (0.06, 0.45, 0.37), glow=0.4)
green = material("A14 Tombol", (0.10, 0.78, 0.21), glow=0.25)

asset.box("Alas", (0.69, 0.47, 0.10), (0, 0, 0.05), steel, 0.025)
asset.box("Badan", (0.46, 0.34, 0.81), (0, 0, 0.48), steel, 0.028)
asset.box("Rumah layar", (0.73, 0.46, 0.15), (0, 0, 0.92), trim, 0.020)
display = asset.box("Layar", (0.49, 0.23, 0.020), (0, 0.07, 1.008), screen, 0.006)
display.rotation_euler.x = radians(4)
asset.cylinder("Tombol aktif", 0.042, 0.026, (0.23, -0.13, 1.005), green)
asset.select()