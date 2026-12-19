import bpy
import math

# Clear the scene
bpy.ops.object.select_all(action='SELECT')
bpy.ops.object.delete(use_global=False)

# Low-poly pedestal base
bpy.ops.mesh.primitive_cylinder_add(vertices=8, radius=1.25, depth=0.35, location=(0, 0, 0.18))
base = bpy.context.object
base.name = "Crystal_Pedestal_Base"
base_bevel = base.modifiers.new("Soft bevel", "BEVEL")
base_bevel.width = 0.08
base_bevel.segments = 1
base.modifiers.new("Weighted normals", "WEIGHTED_NORMAL")

# Crystal (icosphere with a stretched silhouette)
bpy.ops.mesh.primitive_ico_sphere_add(subdivisions=1, radius=0.8, location=(0, 0, 1.15))
crystal = bpy.context.object
crystal.name = "LowPoly_Crystal"
crystal.scale = (0.65, 0.65, 1.35)

# Materials
def make_material(name, color, metallic=0.0, roughness=0.35):
    mat = bpy.data.materials.new(name)
    mat.diffuse_color = (*color, 1)
    mat.use_nodes = True
    bsdf = mat.node_tree.nodes.get("Principled BSDF")
    bsdf.inputs["Base Color"].default_value = (*color, 1)
    bsdf.inputs["Metallic"].default_value = metallic
    bsdf.inputs["Roughness"].default_value = roughness
    return mat

base.data.materials.append(make_material("Midnight blue metal", (0.05, 0.12, 0.24), 0.7))
crystal.data.materials.append(make_material("Glowing cyan crystal", (0.02, 0.65, 0.95), 0.25, 0.18))

# Select the crystal and base for easy export
bpy.ops.object.select_all(action='DESELECT')
base.select_set(True)
crystal.select_set(True)
bpy.context.view_layer.objects.active = crystal
