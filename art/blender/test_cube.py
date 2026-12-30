"""Cubo de 1 m para verificar escala y orientación entre Blender y Unity.

Tres salientes rompen la simetría, y así cualquier giro o espejo se detecta:
  frente  -> azul,  sobresale 0,50 m
  arriba  -> verde, sobresale 0,25 m
  derecha -> rojo,  sobresale 0,125 m
"""
import bmesh
import bpy
from mathutils import Matrix, Vector

import common

NAME = "TestCube"

# nombre, color, centro y tamaño en ejes de Blender (frente -Y, arriba +Z, derecha -X)
MARKERS = (
    ("Front", (0.05, 0.25, 0.95), (0.0, -0.75, 0.0), (0.2, 0.5, 0.2)),
    ("Up", (0.05, 0.75, 0.15), (0.0, 0.0, 0.625), (0.2, 0.2, 0.25)),
    ("Right", (0.95, 0.10, 0.08), (-0.5625, 0.0, 0.0), (0.125, 0.2, 0.2)),
)


def _add_box(bm, center, size, material_index):
    matrix = Matrix.Translation(Vector(center)) @ Matrix.Diagonal((*size, 1.0))
    geom = bmesh.ops.create_cube(bm, size=1.0, matrix=matrix)
    for face in {f for v in geom["verts"] for f in v.link_faces}:
        face.material_index = material_index


def build():
    mesh = bpy.data.meshes.new(NAME)
    mesh.materials.append(common.material("TestCube_Body", (0.85, 0.85, 0.82)))
    bm = bmesh.new()
    _add_box(bm, (0, 0, 0), (1, 1, 1), 0)
    for index, (name, color, center, size) in enumerate(MARKERS, start=1):
        mesh.materials.append(common.material(f"TestCube_{name}", color))
        _add_box(bm, center, size, index)
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    bm.to_mesh(mesh)
    bm.free()
    obj = bpy.data.objects.new(NAME, mesh)
    bpy.context.scene.collection.objects.link(obj)
    return [obj]
