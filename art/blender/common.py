"""Utilidades compartidas por todos los scripts de arte.

Convenio de ejes
----------------
En Blender se modela con el frente hacia -Y, arriba +Z y la DERECHA del
personaje hacia -X (vista frontal estándar de Blender).
La exportación FBX hornea la conversión de ejes en la malla, de modo que en
Unity el frente queda en +Z, arriba en +Y y la derecha en +X, con la raíz sin
rotación y con escala 1.
"""
import datetime
import hashlib
import os
import types

import bpy

BLENDER_VERSION = (5, 2, 6)


def check_version():
    if tuple(bpy.app.version) != BLENDER_VERSION:
        raise RuntimeError(
            f"Se esperaba Blender {BLENDER_VERSION}, pero corre {tuple(bpy.app.version)}"
        )


def reset_scene():
    """Deja una escena vacía, en metros y a 30 FPS."""
    bpy.ops.wm.read_factory_settings(use_empty=True)
    scene = bpy.context.scene
    scene.unit_settings.system = "METRIC"
    scene.unit_settings.scale_length = 1.0
    scene.render.fps = 30
    scene.render.fps_base = 1.0
    return scene


def material(name, rgb):
    mat = bpy.data.materials.new(name)
    mat.diffuse_color = (*rgb, 1.0)
    # En Blender 5.x los materiales siempre usan nodos y traen un Principled BSDF.
    if mat.node_tree is None:
        mat.use_nodes = True
    bsdf = next(n for n in mat.node_tree.nodes if n.type == "BSDF_PRINCIPLED")
    bsdf.inputs["Base Color"].default_value = (*rgb, 1.0)
    bsdf.inputs["Roughness"].default_value = 0.8
    return mat


def _make_fbx_deterministic():
    """El exportador usa la hora actual y hash() (con sal aleatoria por proceso).

    Se fijan ambos para que dos corridas generen archivos idénticos byte a byte.
    """
    from io_scene_fbx import export_fbx_bin, fbx_utils

    class FixedDatetime(datetime.datetime):
        @classmethod
        def now(cls, tz=None):
            return cls(2026, 1, 1, tzinfo=tz)

    def stable_hash(key):
        if not isinstance(key, (str, tuple)):
            return hash(key)
        return int.from_bytes(hashlib.sha256(repr(key).encode()).digest()[:7], "big")

    export_fbx_bin.datetime = types.SimpleNamespace(datetime=FixedDatetime)
    fbx_utils.hash = stable_hash


def export_fbx(path, objects):
    """Exporta solo `objects` con los ajustes que espera Unity."""
    _make_fbx_deterministic()
    os.makedirs(os.path.dirname(path), exist_ok=True)
    for obj in bpy.context.scene.objects:
        obj.select_set(obj in objects)
    bpy.context.view_layer.objects.active = objects[0]
    result = bpy.ops.export_scene.fbx(
        filepath=path,
        use_selection=True,
        object_types={"MESH", "ARMATURE"},
        global_scale=1.0,
        apply_unit_scale=True,
        # Lleva la conversión m -> cm a las unidades del archivo: escala 1 en Unity.
        apply_scale_options="FBX_SCALE_UNITS",
        axis_forward="-Z",
        axis_up="Y",
        use_space_transform=True,
        bake_space_transform=True,
        use_mesh_modifiers=True,
        mesh_smooth_type="FACE",
        add_leaf_bones=False,
        use_armature_deform_only=True,
        bake_anim=False,
        path_mode="STRIP",
        embed_textures=False,
    )
    if result != {"FINISHED"}:
        raise RuntimeError(f"Falló la exportación de {path}: {result}")
