# CCGen · Static Mesh Collision Generator

![CCGen for Unreal Engine](docs/images/CCGen.jpg)

Generate collision in the Unreal Engine Static Mesh Editor. Fit boxes, spheres and convex hulls to LOD 0, build a simplified outer surface, or convert an existing CCGen surface into shapes for physics simulation.

**CCGen 3.6** · Unreal Engine 5.9 · Editor plugin · Win64 / macOS / Linux

[User guide](docs/Guide.md) · [Settings](docs/Guide.md#settings) · [Gallery](docs/Guide.md#examples) · [Troubleshooting](docs/Guide.md#troubleshooting) · [Discord](https://discord.gg/mqV52Qf)

## Installation

Close Unreal Editor and choose one installation method.

- **From [Fab](https://www.fab.com/)** — Add CCGen to your library. In Epic Games Launcher, open **Unreal Engine → Library → Fab Library**, find CCGen and click **Install to Engine**. Select the engine version used by your project (UE 5.9 for this demo) and click **Install**.
- **From another source** — Extract the compatible plugin into `YourProject/Plugins/CCGen`. Create the `Plugins` folder next to your `.uproject` file if needed. The descriptor should be at `YourProject/Plugins/CCGen/CCGen.uplugin`.

For a source-only package, build the project's Editor target with the matching Unreal Engine C++ toolchain before opening the project.

Open your project and enable **CCGen** under **Edit → Plugins**. Restart the editor if prompted. Open a Static Mesh and look for **CCGen** on the toolbar.

## Run the demo

This repository contains the demo project and five sample meshes. **Install CCGen separately** for Unreal Engine 5.9 before opening the project. The demo enables the plugin in `CCGenDemo.uproject`.

1. Open `CCGenDemo.uproject` in UE 5.9. Build the C++ editor target if prompted.
2. Open **Content → Meshes → ControlRig_Diamond_3mm** in the Static Mesh Editor.
3. Click **CCGen → Simple Collision from LOD 0 → Adapt Settings**. Review the suggested values.
4. Click **Generate** and check the openings in **Collision → Simple Collision**.

**Adapt Settings** only suggests values. **Generate** replaces the asset's simple collision. Use **Undo** to revert the change or save the asset to keep it.

![Diamond frame with UE Auto Convex on the left and CCGen on the right](docs/images/02-ControlRig_Diamond_3mm.png)

*The same frame viewed from the same angle. UE Auto Convex uses its default budget. CCGen uses adapted settings to keep the center open. Shape counts differ.*

## Which mode should I use?

| Mode | Best for | Simulate Physics |
| --- | --- | --- |
| Simple Collision from LOD 0 | Separate beams, frames and mechanical parts | Yes |
| Hybrid | Movable objects with overlapping geometry | Yes |
| Exterior only | Fixed scenery with a detailed outer surface | No |

[Convert an exterior to simple collision](docs/Guide.md#convert-an-exterior-to-simple-collision) · [Compare all five meshes](docs/Guide.md#examples)

![Forest diorama with UE Auto Convex on the left and CCGen on the right](docs/images/04-Icon_Base.png)

*Forest diorama with **Merge nearby shapes and trim overlaps** enabled in CCGen. These visual comparisons show coverage, not runtime performance.*
