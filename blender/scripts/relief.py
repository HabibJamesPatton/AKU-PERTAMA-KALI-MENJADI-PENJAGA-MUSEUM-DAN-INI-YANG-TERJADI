"""A-09 Relief galeri - bidang batu dengan pola geometri timbul untuk galeri kuno Lantai 2."""

import os
import math
import bpy

EXPORT_PATH = os.path.join(
    os.path.dirname(os.path.abspath(__file__)), "..", "..", "godot", "assets", "models", "relief.glb"
)


def clear_scene():
    bpy.ops.object.select_all(action="SELECT")
    bpy.ops.object.delete()
    for block in (bpy.data.meshes, bpy.data.materials):
        for item in list(block):
            if item.users == 0:
                block.remove(item)


def make_material(name, color, roughness=0.9):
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
    stone = make_material("relief_batu", (0.4, 0.38, 0.34), roughness=0.92)
    raised = make_material("relief_timbul", (0.55, 0.48, 0.36), roughness=0.9)

    width, height, thickness = 3.2, 1.8, 0.14
    panel = add_box("Bidang_Batu", (width, thickness, height), (0, 0, height / 2), stone)

    # Bingkai timbul mengelilingi panel.
    frame = 0.16
    frame_depth = thickness + 0.07
    add_box("Bingkai_Atas", (width, frame_depth, frame), (0, 0, height - frame / 2), raised)
    add_box("Bingkai_Bawah", (width, frame_depth, frame), (0, 0, frame / 2), raised)
    add_box("Bingkai_Kiri", (frame, frame_depth, height - frame * 2), (-(width / 2 - frame / 2), 0, height / 2), raised)
    add_box("Bingkai_Kanan", (frame, frame_depth, height - frame * 2), (width / 2 - frame / 2, 0, height / 2), raised)

    # Pola geometri: tiga lajur balok dan belah ketupat.
    columns = 7
    for row, z in enumerate((0.55, 0.9, 1.25)):
        for col in range(columns):
            x = -1.05 + col * 0.35
            if (row + col) % 2 == 0:
                add_box(
                    f"Pola_Timbul_{row + 1}_{col + 1}",
                    (0.22, thickness + 0.06, 0.22),
                    (x, -0.03, z),
                    raised,
                )
            else:
                bpy.ops.mesh.primitive_cube_add(size=1, location=(x, -0.03, z))
                diamond = bpy.context.active_object
                diamond.name = f"Pola_Belah_{row + 1}_{col + 1}"
                diamond.scale = (0.17, thickness + 0.06, 0.17)
                diamond.rotation_euler[1] = math.radians(45)
                bpy.ops.object.transform_apply(location=False, rotation=True, scale=True)
                diamond.data.materials.append(raised)

    # Rel dasar untuk menegaskan garis relief.
    add_box("Garis_Dasar", (width - frame * 2, thickness + 0.05, 0.06), (0, -0.025, 0.25), raised)

    bpy.ops.object.select_all(action="SELECT")
    os.makedirs(os.path.dirname(EXPORT_PATH), exist_ok=True)
    bpy.ops.export_scene.gltf(filepath=EXPORT_PATH, export_format="GLB", export_apply=True)
    print(f"A-09 relief diekspor ke {EXPORT_PATH}")


if __name__ == "__main__":
    main()
