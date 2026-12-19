"""Create a low-poly crystal pedestal in a dedicated Blender collection.

Only objects in 'Crystal Pedestal Generated' are replaced. Other scene
objects are preserved. Run this script from Blender's Scripting workspace.
"""

import bpy


COLLECTION_NAME = "Crystal Pedestal Generated"


def get_or_create_collection(name):
    """Return the generated-assets collection, creating it when required."""
    collection = bpy.data.collections.get(name)
    if collection is None:
        collection = bpy.data.collections.new(name)
        bpy.context.scene.collection.children.link(collection)
    return collection


def clear_collection(collection):
    """Remove only objects linked to the generated-assets collection."""
    for obj in list(collection.objects):
        bpy.data.objects.remove(obj, do_unlink=True)


def move_to_collection(obj, collection):
    """Move an object into the target collection."""
    for current_collection in list(obj.users_collection):
        current_collection.objects.unlink(obj)
    collection.objects.link(obj)


def create_material(name, color, metallic=0.0, roughness=0.35):
    """Create or update a Principled BSDF material."""
    material = bpy.data.materials.get(name)
    if material is None:
        material = bpy.data.materials.new(name)

    material.diffuse_color = (*color, 1.0)
    material.use_nodes = True
    shader = material.node_tree.nodes.get("Principled BSDF")

    if shader is not None:
        shader.inputs["Base Color"].default_value = (*color, 1.0)
        shader.inputs["Metallic"].default_value = metallic
        shader.inputs["Roughness"].default_value = roughness

    return material


def create_pedestal(collection):
    """Create the octagonal base and the low-poly crystal mesh."""
    bpy.ops.mesh.primitive_cylinder_add(
        vertices=8,
        radius=1.25,
        depth=0.35,
        location=(0.0, 0.0, 0.18),
    )
    base = bpy.context.object
    base.name = "Crystal_Pedestal_Base"
    move_to_collection(base, collection)

    bevel = base.modifiers.new("Soft Bevel", "BEVEL")
    bevel.width = 0.08
    bevel.segments = 1
    base.modifiers.new("Weighted Normals", "WEIGHTED_NORMAL")

    bpy.ops.mesh.primitive_ico_sphere_add(
        subdivisions=1,
        radius=0.8,
        location=(0.0, 0.0, 1.15),
    )
    crystal = bpy.context.object
    crystal.name = "LowPoly_Crystal"
    crystal.scale = (0.65, 0.65, 1.35)
    move_to_collection(crystal, collection)

    base.data.materials.clear()
    base.data.materials.append(
        create_material("Midnight Blue Metal", (0.05, 0.12, 0.24), 0.7)
    )
    crystal.data.materials.clear()
    crystal.data.materials.append(
        create_material("Glowing Cyan Crystal", (0.02, 0.65, 0.95), 0.25, 0.18)
    )

    bpy.ops.object.select_all(action="DESELECT")
    base.select_set(True)
    crystal.select_set(True)
    bpy.context.view_layer.objects.active = crystal


def main():
    """Rebuild the generated pedestal without deleting unrelated scene data."""
    collection = get_or_create_collection(COLLECTION_NAME)
    clear_collection(collection)
    create_pedestal(collection)


if __name__ == "__main__":
    main()
