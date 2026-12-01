# Gravity Break

A Unity 6 2D shooter prototype built entirely from colored rectangles and standard GameObjects. No imported art is required.

## Play

Open `Assets/Scenes/SampleScene.unity` and press **Play**. All three factory rooms are saved directly in the scene hierarchy and are editable before Play. The scene is already included in Build Settings.

| Control | Action |
| --- | --- |
| A / D or left / right arrows | Move |
| Space | Jump away from the current surface |
| E or Q | Flip personal gravity while standing on the floor or ceiling |
| Mouse / hold left button | Aim / shoot |
| Esc | Pause / resume |
| R | Restart the entire mission |

You have five health points. Robots take three shots to destroy and flash yellow before firing. Damage grants one second of invulnerability; red environmental hazards are lethal. Shoot each amber relay to turn it green and open its gate. Restore all three relays, then enter the green lift. There are no checkpoints in this initial prototype.

## Rooms

1. **Gravity Lab:** flip before the gap, travel along the ceiling, and shoot the elevated switch above the cover.
2. **Security Bay:** fight floor and ceiling robots, use cover or gravity to avoid fire, and shoot the second relay.
3. **Extraction:** cross the reactor gap via the ceiling, flip back before the red ceiling strip, shoot the final relay, and reach the lift.

## Edit the level and add assets

### Drag-and-drop building prefabs

Find these under `Assets/GravityBreak/Prefabs` in the Project window. Drag a prefab into the Scene view or Hierarchy, then move, duplicate, or resize it with its Transform. All pivots are centered; dimensions below are in Unity units. For a floor whose top is at Y = 0, place the default Floor at Y = -0.5.

| Folder | Prefab | Default size | Setup |
| --- | --- | --- | --- |
| Geometry | Floor | 8 × 1 | Solid floor |
| Geometry | Ceiling | 8 × 1 | Solid ceiling for inverted gravity |
| Geometry | Wall | 1 × 6 | Solid wall |
| Geometry | Platform | 4 × 0.5 | Solid on both sides; supports normal and inverted gravity |
| Geometry | Block | 2 × 2 | Solid obstacle or cover |
| Geometry | Step | 2 × 1 | Solid step for building stairs |
| Geometry | Pillar | 2 × 4 | Tall solid obstacle or support |
| Decoration | BackgroundPanel | 8 × 6 | Background renderer, sorting order -10, no collision |
| Decoration | WallPanel | 0.055 × 11 | Vertical factory-wall trim matching the rooms; sorting order -9, no collision |
| Hazards | HazardStrip | 4 × 0.3 | Red trigger; lethal to the soldier in the existing game |

Geometry prefabs have a SpriteRenderer, PrototypeShape, and BoxCollider2D, with no Rigidbody2D, so they stay fixed. Scaling X/Y resizes both the rectangle and its collider. Use a 0.5-unit movement snap to align the pieces. HazardStrip also has FactoryHazard and needs the existing GravityGame/Soldier setup for gameplay; geometry and decoration work in an otherwise empty 2D scene. The Platform is intentionally not a one-way platform, so the soldier can land on its underside when gravity is reversed.

### Existing scene

Expand **Gravity Break** in the hierarchy of `SampleScene`. It contains **Room 1 - Gravity Lab**, **Room 2 - Security Bay**, **Room 3 - Extraction**, the boundary walls, and **Soldier > Blaster**. Floors, ceilings, cover, robots, switches, gates, hazards, signs, and the lift are saved GameObjects. The soldier and all gate references are already assigned; Play mode uses these objects without generating another level.

The optional **Gravity Break > Create Editable Prototype Scene** command rebuilds the original layout in `Assets/Scenes/GravityBreak.unity` and makes it the build scene. You do not need to run it to edit or play the existing scene. Save a copy before regenerating a scene you have customized.

To use artwork, remove `PrototypeShape` from an object and assign your sprite to its SpriteRenderer, or disable the placeholder renderer and add an art child. Keep the physics collider and gameplay component on the original object. Adjust collider dimensions separately from artwork. The soldier renderer is tinted for damage feedback; robots and switches are tinted for their state.

`GravityPlayer` exposes speed, jump strength, gravity strength and firing interval. `SecurityRobot` exposes health, range and firing interval. `PowerSwitch.door` identifies the gate to open. Room geometry is in `PrototypeLevel.Build`; the editable scene retains its changes because it already references an existing soldier.

Gravity flips reverse `Rigidbody2D.gravityScale`. Contact normals determine whether the soldier is supported in the current gravity direction; walls and midair input do not allow a flip. Projectiles use physics ray sweeps to avoid skipping thin targets. Controls use the installed Unity Input System.

## Verification

Runtime and editor scripts were compiled against the installed Unity 6000.3.10f1 assemblies. The saved hierarchy's serialized IDs and local references were checked, including the player, blaster, and gate connections. Automated Unity startup exited before project compilation, so scene import and in-editor playtesting remain unverified. Check floor-to-ceiling and ceiling-to-floor flips, blocked midair flips, all three gates, robot damage, hazard deaths, extraction, pause and restart when opening the project.

