from asset_tools import Asset, material

asset = Asset("A-15 Senter")
grip = material("A15 Pegangan", (0.035, 0.044, 0.052))
metal = material("A15 Aluminium", (0.22, 0.29, 0.33), metal=0.78)
lens = material("A15 Lensa", (0.47, 0.73, 0.92), rough=0.16)

asset.cylinder("Gagang", 0.031, 0.160, (0, -0.023, 0), grip, along_y=True)
asset.cylinder("Tutup belakang", 0.033, 0.018, (0, -0.103, 0), metal, along_y=True)
asset.cylinder("Kepala", 0.045, 0.065, (0, 0.079, 0), metal, along_y=True)
asset.cylinder("Bingkai lensa", 0.048, 0.012, (0, 0.111, 0), grip, along_y=True)
asset.cylinder("Lensa", 0.037, 0.004, (0, 0.118, 0), lens, along_y=True)
asset.box("Tombol", (0.019, 0.023, 0.009), (0, 0.012, 0.031), metal, 0.002)
asset.select()