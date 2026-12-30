"""A-07 Kotak arsip - badan, tutup, dan bidang label untuk properti rak Lantai 2."""

import os
import bpy

EXPORT_PATH = os.path.join(
    os.path.dirname(os.path.abspath(__file__)), "..", "..", "godot", "assets", "models", "kotak_arsip.glb"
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
    cardboard = make_material("kotak_karton", (0.36, 0.26, 0.16), roughness=0.9)
    lid = make_material("kotak_tutup", (0.3, 0.21, 0.13), roughness=0.9)
    label = make_material("kotak_label", (0.82, 0.78, 0.68), roughness=0.95)

    width, depth, body_height = 0.6, 0.42, 0.38
    add_box("Badan", (width, depth, body_height), (0, 0, body_height / 2), cardboard)
    add_box("Tutup", (width + 0.02, depth + 0.02, 0.05), (0, 0, body_height + 0.025), lid)
    add_box("Label", (0.26, 0.012, 0.14), (0, -depth / 2 - 0.006, body_height * 0.55), label)

    bpy.ops.object.select_all(action="SELECT")
    os.makedirs(os.path.dirname(EXPORT_PATH), exist_ok=True)
    bpy.ops.export_scene.gltf(filepath=EXPORT_PATH, export_format="GLB", export_apply=True)
    print(f"A-07 kotak_arsip diekspor ke {EXPORT_PATH}")


if __name__ == "__main__":
    main()
