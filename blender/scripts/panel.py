from asset_tools import Asset, material

asset = Asset("A-12 Panel utama")
steel = material("A12 Baja", (0.18, 0.24, 0.27), metal=0.55)
dark = material("A12 Slot", (0.025, 0.030, 0.035))
brass = material("A12 Kontak", (0.61, 0.40, 0.11), metal=0.75)
amber = material("A12 Indikator", (1.0, 0.35, 0.04), glow=0.35)

asset.box("Kotak panel", (0.58, 0.12, 0.68), (0, 0, 0), steel, 0.018)
for x in (-0.16, 0, 0.16):
    asset.box("Slot sekring", (0.106, 0.012, 0.18), (x, -0.062, -0.02), dark, 0.005)
    for z in (-0.081, 0.041):
        asset.box("Kontak", (0.078, 0.023, 0.025), (x, -0.073, z), brass, 0.003)
    asset.cylinder("Indikator", 0.013, 0.014, (x, -0.069, 0.22), amber, along_y=True)
asset.select()