"""
Blender 3D Medical Anatomy Model Generator
==========================================
Generates smooth, subdivided, shaded 3D anatomical meshes in Blender and exports
them as Unity-ready FBX files into ../Assets/Resources/Models/.

Usage:
  1. Open Blender 3.6+ or 4.x
  2. Run from command line:
       blender --background --python generate_anatomy_models.py
     OR open in Blender's Scripting tab and click 'Run Script'.
"""

import math
import os
import bpy


OUTPUT_DIR = os.path.abspath(
    os.path.join(os.path.dirname(__file__), "..", "Assets", "Resources", "Models")
)


def clear_scene():
    bpy.ops.wm.read_factory_settings(use_empty=True)


def make_material(name, rgba, roughness=0.45, alpha=1.0):
    mat = bpy.data.materials.new(name=name)
    mat.use_nodes = True
    bsdf = mat.node_tree.nodes.get("Principled BSDF")
    if bsdf:
        bsdf.inputs["Base Color"].default_value = (rgba[0], rgba[1], rgba[2], 1.0)
        bsdf.inputs["Roughness"].default_value = roughness
        if "Alpha" in bsdf.inputs:
            bsdf.inputs["Alpha"].default_value = alpha
    if alpha < 1.0:
        mat.blend_method = "BLEND"
    return mat


def add_smooth_sphere(name, location, scale, mat, subdiv=2, rotation=(0, 0, 0)):
    bpy.ops.mesh.primitive_uv_sphere_add(segments=28, ring_count=18, location=location, rotation=rotation)
    obj = bpy.context.active_object
    obj.name = name
    obj.scale = scale
    bpy.ops.object.shade_smooth()
    if subdiv > 0:
        mod = obj.modifiers.new(name="Subsurf", type="SUBSURF")
        mod.levels = subdiv
        mod.render_levels = subdiv
    obj.data.materials.append(mat)
    return obj


def add_smooth_cylinder(name, location, radius, depth, mat, rotation=(0, 0, 0)):
    bpy.ops.mesh.primitive_cylinder_add(vertices=24, radius=radius, depth=depth, location=location, rotation=rotation)
    obj = bpy.context.active_object
    obj.name = name
    bpy.ops.object.shade_smooth()
    obj.data.materials.append(mat)
    return obj


def export_fbx(filename):
    os.makedirs(OUTPUT_DIR, exist_ok=True)
    filepath = os.path.join(OUTPUT_DIR, f"{filename}.fbx")
    bpy.ops.export_scene.fbx(
        filepath=filepath,
        use_selection=False,
        apply_scale_options="FBX_SCALE_UNITS",
        bake_space_transform=True,
        object_types={"MESH"},
    )
    print(f"Exported: {filepath}")


def build_heart():
    clear_scene()
    muscle = make_material("HeartMuscle", (0.82, 0.16, 0.24), roughness=0.35)
    atrium = make_material("HeartAtrium", (0.68, 0.12, 0.20), roughness=0.40)
    artery = make_material("Aorta", (0.90, 0.22, 0.26), roughness=0.38)
    vein = make_material("VenaCava", (0.22, 0.44, 0.85), roughness=0.40)

    add_smooth_sphere("LeftVentricle", (0.06, 0.0, -0.04), (0.20, 0.18, 0.28), muscle, rotation=(0, 0.25, 0))
    add_smooth_sphere("RightVentricle", (-0.08, 0.04, -0.02), (0.17, 0.16, 0.23), muscle, rotation=(0, 0.15, 0))
    add_smooth_sphere("RightAtrium", (-0.14, 0.0, 0.15), (0.13, 0.12, 0.12), atrium)
    add_smooth_sphere("LeftAtrium", (0.12, -0.03, 0.16), (0.13, 0.12, 0.12), atrium)
    add_smooth_cylinder("AscendingAorta", (0.02, 0.01, 0.26), 0.055, 0.22, artery, rotation=(0, -0.2, 0))
    add_smooth_cylinder("SuperiorVenaCava", (-0.15, -0.01, 0.28), 0.048, 0.24, vein)
    add_smooth_cylinder("PulmonaryTrunk", (-0.03, 0.08, 0.22), 0.048, 0.20, vein, rotation=(0.35, 0.2, 0))
    export_fbx("Heart")


def build_brain():
    clear_scene()
    cortex = make_material("CerebralCortex", (0.92, 0.67, 0.72), roughness=0.52)
    cerebellum = make_material("Cerebellum", (0.78, 0.52, 0.58), roughness=0.55)
    stem = make_material("BrainStem", (0.89, 0.80, 0.74), roughness=0.45)

    add_smooth_sphere("LeftHemisphere", (0.13, 0.0, 0.08), (0.16, 0.28, 0.21), cortex)
    add_smooth_sphere("RightHemisphere", (-0.13, 0.0, 0.08), (0.16, 0.28, 0.21), cortex)
    add_smooth_sphere("CerebellumL", (0.09, -0.17, -0.12), (0.10, 0.10, 0.09), cerebellum)
    add_smooth_sphere("CerebellumR", (-0.09, -0.17, -0.12), (0.10, 0.10, 0.09), cerebellum)
    add_smooth_cylinder("BrainStem", (0.0, -0.04, -0.22), 0.045, 0.22, stem, rotation=(0.2, 0, 0))
    export_fbx("Brain")


def build_lungs():
    clear_scene()
    lung_mat = make_material("LungTissue", (0.91, 0.53, 0.58), roughness=0.55)
    trachea_mat = make_material("Trachea", (0.85, 0.90, 0.94), roughness=0.40)

    add_smooth_cylinder("Trachea", (0.0, 0.0, 0.26), 0.04, 0.28, trachea_mat)
    add_smooth_cylinder("RightBronchus", (-0.08, 0.0, 0.10), 0.03, 0.16, trachea_mat, rotation=(0, -0.9, 0))
    add_smooth_cylinder("LeftBronchus", (0.08, 0.0, 0.10), 0.03, 0.16, trachea_mat, rotation=(0, 0.9, 0))

    add_smooth_sphere("RightLungUpper", (-0.21, 0.0, 0.09), (0.14, 0.14, 0.16), lung_mat)
    add_smooth_sphere("RightLungLower", (-0.22, 0.0, -0.12), (0.16, 0.16, 0.18), lung_mat)
    add_smooth_sphere("LeftLungUpper", (0.21, 0.0, 0.08), (0.13, 0.14, 0.16), lung_mat)
    add_smooth_sphere("LeftLungLower", (0.23, 0.0, -0.12), (0.15, 0.15, 0.17), lung_mat)
    export_fbx("Lungs")


def build_liver():
    clear_scene()
    liver_mat = make_material("LiverTissue", (0.55, 0.17, 0.17), roughness=0.35)
    gb_mat = make_material("Gallbladder", (0.18, 0.58, 0.28), roughness=0.30)

    add_smooth_sphere("RightLobe", (-0.13, 0.0, 0.02), (0.23, 0.17, 0.18), liver_mat, rotation=(0, -0.25, 0))
    add_smooth_sphere("LeftLobe", (0.15, 0.02, 0.06), (0.20, 0.13, 0.11), liver_mat, rotation=(0, 0.32, 0))
    add_smooth_sphere("Gallbladder", (-0.09, 0.09, -0.11), (0.05, 0.08, 0.05), gb_mat, rotation=(0.6, 0, 0.3))
    export_fbx("Liver")


def build_kidneys():
    clear_scene()
    kidney_mat = make_material("KidneyCortex", (0.60, 0.21, 0.23), roughness=0.38)
    adrenal_mat = make_material("Adrenal", (0.91, 0.75, 0.31), roughness=0.45)
    ureter_mat = make_material("Ureter", (0.90, 0.84, 0.72), roughness=0.45)

    for side, z_off in ((-1, -0.03), (1, 0.03)):
        x = side * 0.22
        add_smooth_sphere(f"Kidney_{side}", (x, 0.0, z_off), (0.10, 0.08, 0.18), kidney_mat)
        add_smooth_sphere(f"Adrenal_{side}", (x, 0.0, z_off + 0.19), (0.06, 0.05, 0.04), adrenal_mat)
        add_smooth_cylinder(f"Ureter_{side}", (x - side * 0.07, 0.0, z_off - 0.18), 0.015, 0.28, ureter_mat)
    export_fbx("Kidneys")


def build_stomach():
    clear_scene()
    stomach_mat = make_material("StomachWall", (0.86, 0.45, 0.42), roughness=0.42)
    add_smooth_cylinder("Esophagus", (-0.04, 0.0, 0.26), 0.04, 0.22, stomach_mat)
    add_smooth_sphere("Fundus", (0.11, 0.0, 0.18), (0.14, 0.12, 0.13), stomach_mat)
    add_smooth_sphere("Body", (0.06, 0.0, 0.02), (0.16, 0.13, 0.18), stomach_mat, rotation=(0, -0.3, 0))
    add_smooth_sphere("Pylorus", (-0.12, 0.0, -0.12), (0.12, 0.10, 0.09), stomach_mat)
    export_fbx("Stomach")


def build_skeleton():
    clear_scene()
    bone_mat = make_material("BoneIvory", (0.92, 0.89, 0.81), roughness=0.58)
    add_smooth_sphere("Skull", (0, 0, 0.78), (0.11, 0.12, 0.12), bone_mat)
    for i in range(12):
        z = 0.60 - i * 0.055
        add_smooth_cylinder(f"Vertebra_{i}", (0, -0.05, z), 0.032, 0.035, bone_mat)
    for r in range(6):
        z = 0.49 - r * 0.05
        add_smooth_sphere(f"RibL_{r}", (-0.11, 0.02, z), (0.09, 0.09, 0.018), bone_mat)
        add_smooth_sphere(f"RibR_{r}", (0.11, 0.02, z), (0.09, 0.09, 0.018), bone_mat)
    add_smooth_sphere("PelvisL", (-0.10, 0.0, -0.09), (0.09, 0.07, 0.08), bone_mat)
    add_smooth_sphere("PelvisR", (0.10, 0.0, -0.09), (0.09, 0.07, 0.08), bone_mat)
    add_smooth_cylinder("FemurL", (-0.11, 0.0, -0.34), 0.028, 0.38, bone_mat)
    add_smooth_cylinder("FemurR", (0.11, 0.0, -0.34), 0.028, 0.38, bone_mat)
    add_smooth_cylinder("TibiaL", (-0.11, 0.0, -0.68), 0.022, 0.34, bone_mat)
    add_smooth_cylinder("TibiaR", (0.11, 0.0, -0.68), 0.022, 0.34, bone_mat)
    export_fbx("Skeleton")


def main():
    build_heart()
    build_brain()
    build_lungs()
    build_liver()
    build_kidneys()
    build_stomach()
    build_skeleton()
    print("All Blender anatomical models generated successfully!")


if __name__ == "__main__":
    main()
