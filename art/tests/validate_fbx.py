"""Valida los FBX exportados reimportándolos en una escena vacía.

blender --background --factory-startup --python-exit-code 1 \
    --python art/tests/validate_fbx.py -- --dir build/art/models
"""
import argparse
import glob
import os
import sys

import bpy
from mathutils import Vector

TOL = 1e-3

# Límites en ejes de Unity (derecha +X, arriba +Y, frente +Z).
EXPECTED = {
    "TestCube": {
        "max_tris": 48,
        "min": (-0.5, -0.5, -0.5),
        "max": (0.625, 0.75, 1.0),
        "materials": {"TestCube_Body", "TestCube_Front", "TestCube_Up", "TestCube_Right"},
    },
}


def to_unity(v):
    """Blender (frente -Y, arriba +Z, derecha -X) -> Unity (+Z, +Y, +X)."""
    return Vector((-v.x, v.z, -v.y))


def validate(path):
    name = os.path.splitext(os.path.basename(path))[0]
    spec = EXPECTED.get(name)
    if spec is None:
        return [f"{name}: no hay especificación en EXPECTED"]
    bpy.ops.wm.read_factory_settings(use_empty=True)
    bpy.ops.import_scene.fbx(filepath=os.path.abspath(path))
    meshes = [o for o in bpy.context.scene.objects if o.type == "MESH"]
    errors = []
    if not meshes:
        return [f"{name}: el archivo no tiene mallas"]

    points, tris, materials = [], 0, set()
    for obj in meshes:
        mesh = obj.data
        mesh.calc_loop_triangles()
        tris += len(mesh.loop_triangles)
        materials |= {m.name for m in mesh.materials if m}
        world = [obj.matrix_world @ v.co for v in mesh.vertices]
        points += [to_unity(p) for p in world]
        if any(p.area < 1e-8 for p in mesh.polygons):
            errors.append(f"{name}: hay caras degeneradas")
        # Volumen con signo: positivo solo si las normales apuntan hacia afuera.
        volume = sum(
            world[a].dot(world[b].cross(world[c])) / 6.0
            for a, b, c in (t.vertices for t in mesh.loop_triangles)
        )
        if volume <= 0:
            errors.append(f"{name}: normales invertidas (volumen {volume:.3f})")

    low = tuple(min(p[i] for p in points) for i in range(3))
    high = tuple(max(p[i] for p in points) for i in range(3))
    for label, got, want in (("mínimo", low, spec["min"]), ("máximo", high, spec["max"])):
        if any(abs(g - w) > TOL for g, w in zip(got, want)):
            errors.append(f"{name}: {label} {tuple(round(g, 4) for g in got)}, se esperaba {want}")
    if tris > spec["max_tris"]:
        errors.append(f"{name}: {tris} triángulos, máximo {spec['max_tris']}")
    if materials != spec["materials"]:
        errors.append(f"{name}: materiales {sorted(materials)}")
    print(f"[validación] {name}: {tris} triángulos, límites {low} a {high}")
    return errors


def main():
    argv = sys.argv[sys.argv.index("--") + 1:] if "--" in sys.argv else []
    parser = argparse.ArgumentParser()
    parser.add_argument("--dir", default="build/art/models")
    args = parser.parse_args(argv)
    files = sorted(glob.glob(os.path.join(args.dir, "*.fbx")))
    missing = set(EXPECTED) - {os.path.splitext(os.path.basename(f))[0] for f in files}
    errors = [f"falta {m}.fbx" for m in sorted(missing)]
    for path in files:
        errors += validate(path)
    if errors:
        raise SystemExit("Validación fallida:\n  " + "\n  ".join(errors))
    print(f"[validación] {len(files)} archivo(s) correctos")


main()
