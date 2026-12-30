"""A-08 Meja arsip - meja dengan laci untuk penempatan salah satu kunci segel Lantai 2."""

import os
import bpy

EXPORT_PATH = os.path.join(
    os.path.dirname(os.path.abspath(__file__)), "..", "..", "godot", "assets", "models", "meja_arsip.glb"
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
    wood = make_material("meja_kayu", (0.33, 0.22, 0.13), roughness=0.85)
    drawer_mat = make_material("meja_laci", (0.27, 0.18, 0.11), roughness=0.85)
    metal = make_material("meja_handle", (0.55, 0.52, 0.46), metallic=0.8, roughness=0.35)

    width, depth, top_height = 1.6, 0.75, 0.75
    top_thickness = 0.06

    add_box("Daun_Meja", (width, depth, top_thickness), (0, 0, top_height - top_thickness / 2), wood)

    leg = 0.08
    for ix in (-1, 1):
        for iy in (-1, 1):
            add_box(
                f"Kaki_{'Kiri' if ix < 0 else 'Kanan'}_{'Depan' if iy < 0 else 'Belakang'}",
                (leg, leg, top_height - top_thickness),
                (ix * (width / 2 - leg), iy * (depth / 2 - leg), (top_height - top_thickness) / 2),
                wood,
            )

    for i, x in enumerate((-0.36, 0.36)):
        add_box(
            f"Laci_{i + 1}",
            (0.55, depth - 0.16, 0.2),
            (x, 0, top_height - top_thickness - 0.13),
            drawer_mat,
        )
        add_box(
            f"Pegangan_Laci_{i + 1}",
            (0.2, 0.03, 0.03),
            (x, -(depth / 2 - 0.08) - 0.015, top_height - top_thickness - 0.13),
            metal,
        )

    bpy.ops.object.select_all(action="SELECT")
    os.makedirs(os.path.dirname(EXPORT_PATH), exist_ok=True)
    bpy.ops.export_scene.gltf(filepath=EXPORT_PATH, export_format="GLB", export_apply=True)
    print(f"A-08 meja_arsip diekspor ke {EXPORT_PATH}")


if __name__ == "__main__":
    main()
