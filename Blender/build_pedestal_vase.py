# Blender script: builds a museum pedestal with a golden vase.
# Steps: model (pedestal from boxes + bevel, vase as a lathed profile + solidify),
# Smart UV Project unwrap, PBR materials (Principled BSDF), save .blend, export .fbx for Unity.
import bpy
import math
import os

PROJECT = r"C:\Users\Skenderbeu218\Documents\cg-unity-veliu-livareka"
BLEND_DIR = os.path.join(PROJECT, "Blender")
FBX_DIR = os.path.join(PROJECT, "Assets", "_Project", "Models", "Pedestal")
os.makedirs(BLEND_DIR, exist_ok=True)
os.makedirs(FBX_DIR, exist_ok=True)

if bpy.context.object and bpy.context.object.mode != 'OBJECT':
    bpy.ops.object.mode_set(mode='OBJECT')

# ---------- clean scene ----------
bpy.ops.object.select_all(action='SELECT')
bpy.ops.object.delete()


def box(name, size, loc):
    bpy.ops.mesh.primitive_cube_add(size=1, location=loc)
    o = bpy.context.active_object
    o.name = name
    o.scale = size
    bpy.ops.object.transform_apply(location=False, rotation=False, scale=True)
    return o


def only_select(objs, active):
    bpy.ops.object.select_all(action='DESELECT')
    for o in objs:
        o.select_set(True)
    bpy.context.view_layer.objects.active = active


# ---------- pedestal: base slab + column + top slab, bevelled ----------
column = box("Pedestal", (0.6, 0.6, 0.9), (0, 0, 0.55))
base = box("Base", (0.8, 0.8, 0.1), (0, 0, 0.05))
top = box("Top", (0.75, 0.75, 0.06), (0, 0, 1.03))
only_select([column, base, top], column)
bpy.ops.object.join()
pedestal = bpy.context.active_object
bev = pedestal.modifiers.new("Bevel", 'BEVEL')
bev.width = 0.012
bev.segments = 2
bpy.ops.object.modifier_apply(modifier=bev.name)

# ---------- vase: revolve a profile (radius, height) around Z ----------
profile = [
    (0.10, 0.00), (0.14, 0.04), (0.19, 0.14), (0.20, 0.22),
    (0.17, 0.32), (0.10, 0.42), (0.07, 0.48), (0.075, 0.53), (0.10, 0.56),
]
SEG = 32
verts, faces = [], []
for r, z in profile:
    for i in range(SEG):
        a = 2 * math.pi * i / SEG
        verts.append((r * math.cos(a), r * math.sin(a), z))
for k in range(len(profile) - 1):
    for i in range(SEG):
        a = k * SEG + i
        b = k * SEG + (i + 1) % SEG
        c = (k + 1) * SEG + (i + 1) % SEG
        d = (k + 1) * SEG + i
        faces.append((a, b, c, d))
faces.append(tuple(reversed(range(SEG))))  # closed bottom

mesh = bpy.data.meshes.new("Vase")
mesh.from_pydata(verts, [], faces)
mesh.update()
vase = bpy.data.objects.new("Vase", mesh)
bpy.context.collection.objects.link(vase)
vase.location = (0, 0, 1.06)  # sits on the pedestal top
for p in mesh.polygons:
    p.use_smooth = True

only_select([vase], vase)
sol = vase.modifiers.new("Solidify", 'SOLIDIFY')  # wall thickness (open top)
sol.thickness = 0.012
sol.offset = -1
bpy.ops.object.modifier_apply(modifier=sol.name)

# origin of both at the floor centre, so they line up in Unity
bpy.context.scene.cursor.location = (0, 0, 0)
only_select([pedestal, vase], pedestal)
bpy.ops.object.origin_set(type='ORIGIN_CURSOR')

# ---------- UV unwrap (Smart UV Project) ----------
for o in (pedestal, vase):
    only_select([o], o)
    bpy.ops.object.mode_set(mode='EDIT')
    bpy.ops.mesh.select_all(action='SELECT')
    bpy.ops.uv.smart_project(angle_limit=math.radians(66), island_margin=0.02)
    bpy.ops.object.mode_set(mode='OBJECT')


# ---------- PBR materials (Principled BSDF) ----------
def pbr(name, color, metallic, roughness):
    m = bpy.data.materials.new(name)
    m.use_nodes = True
    bsdf = m.node_tree.nodes.get("Principled BSDF")
    bsdf.inputs["Base Color"].default_value = (*color, 1.0)
    bsdf.inputs["Metallic"].default_value = metallic
    bsdf.inputs["Roughness"].default_value = roughness
    return m


pedestal.data.materials.clear()
pedestal.data.materials.append(pbr("PedestalStone", (0.85, 0.83, 0.78), 0.0, 0.55))
vase.data.materials.clear()
vase.data.materials.append(pbr("VaseGold", (1.0, 0.71, 0.29), 1.0, 0.25))

# ---------- save .blend and export .fbx ----------
bpy.ops.wm.save_as_mainfile(filepath=os.path.join(BLEND_DIR, "PedestalVase.blend"))

only_select([pedestal, vase], pedestal)
bpy.ops.export_scene.fbx(
    filepath=os.path.join(FBX_DIR, "PedestalVase.fbx"),
    use_selection=True,
    object_types={'MESH'},
    apply_scale_options='FBX_SCALE_ALL',
    axis_forward='-Z',
    axis_up='Y',
    bake_space_transform=True,
    mesh_smooth_type='FACE',
)
print("Pedestal + vase built, saved and exported.")
