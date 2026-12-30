"""Crea los .meta que falten, con un GUID estable derivado de la ruta.

Uso: python3 tools/make_metas.py
Nunca modifica un .meta existente. Unity completa los campos restantes al importar.
"""
import hashlib
import os

ROOT = os.path.join(os.path.dirname(os.path.dirname(os.path.abspath(__file__))), "game")

for folder, dirs, files in os.walk(os.path.join(ROOT, "Assets")):
    dirs.sort()
    for name in sorted(dirs + files):
        path = os.path.join(folder, name)
        if name.endswith(".meta") or name.startswith(".") or os.path.exists(path + ".meta"):
            continue
        if os.path.isdir(path) and not os.listdir(path):
            continue  # Git no guarda carpetas vacías
        rel = os.path.relpath(path, ROOT).replace(os.sep, "/")
        guid = hashlib.md5(("jueguito-fushibol:" + rel).encode()).hexdigest()
        text = f"fileFormatVersion: 2\nguid: {guid}\n"
        if os.path.isdir(path):
            text += "folderAsset: yes\nDefaultImporter:\n  externalObjects: {}\n"
        with open(path + ".meta", "w", newline="\n") as handle:
            handle.write(text)
        print("creado", rel + ".meta")
