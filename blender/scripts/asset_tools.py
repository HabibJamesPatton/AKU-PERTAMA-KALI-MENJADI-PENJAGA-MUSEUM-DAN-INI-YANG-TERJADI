import bpy
from math import pi


def material(name, rgb, metal=0, rough=0.45, glow=0):
    mat = bpy.data.materials.get(name) or bpy.data.materials.new(name)
    mat.diffuse_color = (*rgb, 1)
    mat.use_nodes = True
    shader = mat.node_tree.nodes.get("Principled BSDF")
    shader.inputs["Base Color"].default_value = (*rgb, 1)
    shader.inputs["Metallic"].default_value = metal
    shader.inputs["Roughness"].default_value = rough
    shader.inputs["Emission Color"].default_value = (*rgb, 1)
    shader.inputs["Emission Strength"].default_value = glow
    return mat


class Asset:
    def __init__(self, name):
        self.collection = bpy.data.collections.new(name)
        bpy.context.scene.collection.children.link(self.collection)
        self.parts = []

    def _part(self, name, mat):
        obj = bpy.context.object
        obj.name = name
        obj.data.materials.append(mat)
        self.collection.objects.link(obj)
        for collection in tuple(obj.users_collection):
            if collection != self.collection:
                collection.objects.unlink(obj)
        self.parts.append(obj)
        return obj

    def box(self, name, size, location, mat, bevel=0):
        bpy.ops.mesh.primitive_cube_add(size=1, location=location)
        bpy.context.object.scale = size
        bpy.ops.object.transform_apply(location=False, rotation=False, scale=True)
        obj = self._part(name, mat)
        if bevel:
            modifier = obj.modifiers.new("Bevel", "BEVEL")
            modifier.width = bevel
            modifier.segments = 2
        return obj

    def cylinder(self, name, radius, depth, location, mat, sides=24, along_y=False):
        rotation = (pi / 2, 0, 0) if along_y else (0, 0, 0)
        bpy.ops.mesh.primitive_cylinder_add(
            vertices=sides, radius=radius, depth=depth,
            location=location, rotation=rotation
        )
        return self._part(name, mat)

    def select(self):
        bpy.ops.object.select_all(action="DESELECT")
        for obj in self.parts:
            obj.select_set(True)
        bpy.context.view_layer.objects.active = self.parts[0]