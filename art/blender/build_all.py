"""Genera todos los recursos 3D.

blender --background --factory-startup --python-exit-code 1 \
    --python art/blender/build_all.py -- --out build/art
"""
import argparse
import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))

import common  # noqa: E402
import preview  # noqa: E402
import test_cube  # noqa: E402

MODELS = (test_cube,)


def main():
    argv = sys.argv[sys.argv.index("--") + 1:] if "--" in sys.argv else []
    parser = argparse.ArgumentParser()
    parser.add_argument("--out", default="build/art")
    parser.add_argument("--no-preview", action="store_true")
    args = parser.parse_args(argv)
    out = os.path.abspath(args.out)

    common.check_version()
    for module in MODELS:
        common.reset_scene()
        objects = module.build()
        common.export_fbx(os.path.join(out, "models", f"{module.NAME}.fbx"), objects)
        if not args.no_preview:
            preview.render(os.path.join(out, "previews", f"{module.NAME}.png"))
        print(f"[arte] {module.NAME} listo")


main()
