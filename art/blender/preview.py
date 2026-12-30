"""Vista previa con Cycles por CPU: el runner no tiene GPU ni pantalla."""
import math
import os

import bpy
from mathutils import Vector


def render(path, target=(0.0, 0.0, 0.0), distance=4.0, size=(960, 720), samples=32):
    os.makedirs(os.path.dirname(path), exist_ok=True)
    scene = bpy.context.scene
    scene.render.engine = "CYCLES"
    scene.cycles.device = "CPU"
    scene.cycles.samples = samples
    scene.cycles.seed = 0
    scene.cycles.use_denoising = False
    scene.render.resolution_x, scene.render.resolution_y = size
    scene.render.resolution_percentage = 100
    scene.render.image_settings.file_format = "PNG"
    # Sin fecha ni tiempo de render en los metadatos, para que el PNG sea reproducible.
    for prop in scene.render.bl_rna.properties:
        if prop.identifier.startswith("use_stamp") and not prop.is_readonly:
            setattr(scene.render, prop.identifier, False)
    scene.view_settings.view_transform = "Standard"

    world = bpy.data.worlds.new("PreviewWorld")
    if world.node_tree is None:
        world.use_nodes = True
    background = next(n for n in world.node_tree.nodes if n.type == "BACKGROUND")
    background.inputs["Color"].default_value = (0.55, 0.7, 0.9, 1.0)
    background.inputs["Strength"].default_value = 0.6
    scene.world = world

    sun = bpy.data.objects.new("PreviewSun", bpy.data.lights.new("PreviewSun", "SUN"))
    sun.data.energy = 3.0
    sun.rotation_euler = (math.radians(40), 0.0, math.radians(-35))
    scene.collection.objects.link(sun)

    # Mira desde delante, arriba y la derecha del modelo.
    camera = bpy.data.objects.new("PreviewCamera", bpy.data.cameras.new("PreviewCamera"))
    direction = Vector((-0.6, -0.65, 0.47)).normalized()
    camera.location = Vector(target) + direction * distance
    camera.rotation_euler = (-direction).to_track_quat("-Z", "Y").to_euler()
    scene.collection.objects.link(camera)
    scene.camera = camera

    scene.render.filepath = os.path.abspath(path)
    bpy.ops.render.render(write_still=True)
