"""A-06 Rak arsip - rak modular 2.0 x 0.6 x 2.6 m untuk lorong arsip Lantai 2."""

import os
import bpy

EXPORT_PATH = os.path.join(
    os.path.dirname(os.path.abspath(__file__)), "..", "..", "godot", "assets", "models", "rak_arsip.glb"
)


def clear_scene():
    bpy.ops.object.select_all(action="SELECT")
    bpy.ops.object.delete()
    for block in (bpy.data.meshes, bpy.data.materials):
        for item in list(block):
            if item.users == 0:
                block.remove(item)


def make_material(name, color, roughness=0.85):
    mat = bpy.data.materials.new(name)
    mat.use_nodes = True
    bsdf = mat.node_tree.nodes.get("Principled BSDF")
    bsdf.inputs["Base Color"].default_value = (*color, 1.0)
    bsdf.inputs["Roughness"].default_value = roughness
    return mat


def add_box(name, size, location, material):
    bpy.ops.mesh.primitive_cube_add(size=1, location=location)
    obj = bpy.context.active_object
    obj.name = name
    obj.scale = size
    bpy.ops.object.transform_apply(location=False, rotation=False, scale=True)
    obj.data.materials.append(material)
    return obj


def main():
    clear_scene()
    wood = make_material("rak_kayu", (0.28, 0.18, 0.11), roughness=0.85)
    steel = make_material("rak_rangka", (0.22, 0.24, 0.27), roughness=0.4)

    width, depth, height = 2.0, 0.6, 2.6
    post = 0.08

    for ix in (-1, 1):
        for iy in (-1, 1):
            add_box(
                f"Tiang_{'Kiri' if ix < 0 else 'Kanan'}_{'Depan' if iy < 0 else 'Belakang'}",
                (post, post, height),
                (ix * (width / 2 - post / 2), iy * (depth / 2 - post / 2), height / 2),
                steel,
            )

    shelf_count = 5
    shelf_thickness = 0.06
    for i in range(shelf_count):
        z = 0.15 + i * (height - 0.35) / (shelf_count - 1)
        add_box(
            f"Papan_{i + 1:02d}",
            (width - post * 2, depth - 0.04, shelf_thickness),
            (0, 0, z),
            wood,
        )

    bpy.ops.object.select_all(action="SELECT")
    os.makedirs(os.path.dirname(EXPORT_PATH), exist_ok=True)
    bpy.ops.export_scene.gltf(filepath=EXPORT_PATH, export_format="GLB", export_apply=True)
    print(f"A-06 rak_arsip diekspor ke {EXPORT_PATH}")


if __name__ == "__main__":
    main()
