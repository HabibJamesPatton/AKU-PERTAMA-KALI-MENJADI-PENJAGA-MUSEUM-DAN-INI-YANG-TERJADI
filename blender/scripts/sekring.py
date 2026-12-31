from asset_tools import Asset, material

asset = Asset("A-11 Sekring")
ceramic = material("A11 Keramik", (0.79, 0.72, 0.57))
metal = material("A11 Kontak", (0.49, 0.52, 0.56), metal=0.8)
amber = material("A11 Pita", (0.95, 0.37, 0.05))

asset.cylinder("Selongsong", 0.019, 0.090, (0, 0, 0.060), ceramic)
for z in (0.010, 0.110):
    asset.cylinder("Tutup logam", 0.022, 0.020, (0, 0, z), metal)
asset.cylinder("Pita amber", 0.0195, 0.012, (0, 0, 0.060), amber)
asset.select()