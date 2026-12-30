"""A-10 Pintu brankas - daun, bingkai, engsel, dan empat slot kunci untuk ruang brankas Lantai 2.

Daun pintu dan bingkai diekspor sebagai objek terpisah dalam GLB yang sama.
"""

import os
import math
import bpy

EXPORT_PATH = os.path.join(
    os.path.dirname(os.path.abspath(__file__)), "..", "..", "godot", "assets", "models", "pintu_brankas.glb"
)


def clear_scene():
    bpy.ops.object.select_all(action="SELECT")
    bpy.ops.object.delete()
    for block in (bpy.data.meshes, bpy.data.materials):
        for item in list(block):
            if item.users == 0:
                block.remove(item)


def make_material(name, color, metallic=0.5, roughness=0.4):
    mat = bpy.data.materials.new(name)
    mat.use_nodes = True
    bsdf = mat.node_tree.nodes.get("Principled BSDF")
    bsdf.inputs["Base Color"].default_value = (*color, 1.0)
    bsdf.inputs["Metallic"].default_value = metallic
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


def add_cylinder(name, radius, depth, location, rotation, material, vertices=20):
    bpy.ops.mesh.primitive_cylinder_add(vertices=vertices, radius=radius, depth=depth, location=location, rotation=rotation)
    obj = bpy.context.active_object
    obj.name = name
    obj.data.materials.append(material)
    return obj


def main():
    clear_scene()
    plate = make_material("brankas_pelat", (0.3, 0.33, 0.38), metallic=0.8, roughness=0.3)
    frame = make_material("brankas_bingkai", (0.24, 0.26, 0.3), metallic=0.6, roughness=0.45)
    gold = make_material("brankas_slot", (0.7, 0.54, 0.2), metallic=0.8, roughness=0.3)

    door_width, door_thickness, door_height = 1.0, 0.12, 2.5
    add_box("Daun", (door_width, door_thickness, door_height), (0, 0, door_height / 2), plate)

    frame_post = 0.2
    frame_depth = 0.18
    frame_left = add_box("Bingkai_Kiri", (frame_post, frame_depth, door_height + 0.3), (-(door_width / 2 + frame_post / 2), 0, (door_height + 0.3) / 2), frame)
    frame_right = add_box("Bingkai_Kanan", (frame_post, frame_depth, door_height + 0.3), (door_width / 2 + frame_post / 2, 0, (door_height + 0.3) / 2), frame)
    frame_top = add_box("Bingkai_Atas", (door_width + frame_post * 2, frame_depth, 0.25), (0, 0, door_height + 0.125), frame)

    for i, z in enumerate((0.45, 2.05)):
        add_cylinder(
            f"Engsel_{i + 1}",
            0.045,
            0.2,
            (-(door_width / 2 + 0.02), 0, z),
            (0, 0, 0),
            frame,
            vertices=12,
        )

    slot_width, slot_height = 0.13, 0.18
    for i, x in enumerate((-0.3, -0.1, 0.1, 0.3)):
        add_box(
            f"Slot_{i + 1}",
            (slot_width, 0.03, slot_height),
            (x, -(door_thickness / 2) - 0.015, 2.1),
            gold,
        )

    # Roda gagang di depan daun pintu.
    add_cylinder("Gagang", 0.18, 0.06, (0.28, -(door_thickness / 2) - 0.06, 1.3), (math.pi / 2, 0, 0), frame)

    bpy.ops.object.select_all(action="SELECT")
    os.makedirs(os.path.dirname(EXPORT_PATH), exist_ok=True)
    bpy.ops.export_scene.gltf(filepath=EXPORT_PATH, export_format="GLB", export_apply=True)
    print(f"A-10 pintu_brankas diekspor ke {EXPORT_PATH}")


if __name__ == "__main__":
    main()
