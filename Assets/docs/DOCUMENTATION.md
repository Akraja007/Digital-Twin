# Factory Digital Twin: Technical Documentation

## Project layout

| Path | Contents |
|---|---|
| `Assets/Scenes/FactoryScene.unity` | The application scene |
| `Assets/Scripts/` | Runtime C# code |
| `Assets/Models/factory_.fbx` | Factory model |
| `Assets/Animation/` | Roof animator controller and clips |
| `Assets/Texture/` | CCTV render texture and "no signal" image |
| `Assets/Settings/` | URP assets for PC and Mobile |

## Architecture

- `AppManager` holds a global `Idle` / `Busy` state. Camera input and interactions are ignored while `Busy`.
- `Interaction` turns a click into a `UnityEvent`. What happens next is wired in the Inspector.
- `RoofTopInteraction` raises `OnRoofLiftedChanged`, and `UIManager` switches between outdoor and indoor UI.

```mermaid
flowchart LR
  Click --> Interaction
  Interaction --> RoofTopInteraction
  Interaction --> CameraMover --> CameraMovement
  Interaction --> CCTVSteam
  Interaction --> UIManager
  RoofTopInteraction -- OnRoofLiftedChanged --> UIManager
  InputSender --> CameraMovement
  AppManager -. state gate .- CameraMovement
  AppManager -. state gate .- Interaction
```

## Script reference

| Script | Responsibility | Key members |
|---|---|---|
| `Core/AppManager` | Singleton state gate | `SetState`, `CanInteract`, `CanMoveCamera` |
| `InputSender` | Reads the `Move` and `Look` actions | `MoveValue`, `RotateValue` |
| `Camera/CameraMovement` | Free-fly movement and 1 s transitions | `MoveToPosition(Vector3)` |
| `Camera/CameraMover` | Marks a destination for the main camera | `MoveHere()` |
| `Interaction` | Click entry point | `OnInteract`, `Interact()` |
| `RoofTopInteraction` | Roof animation and indoor lights | `SetRoofLifted(bool)`, `OnRoofLiftedChanged` |
| `UI/UIManager` | Panel visibility | `UpdateUI`, `ShowCCTVPanel`, `ShowAssemblyLinePanel` |
| `UI/CameraBillboardUI` | Keeps world markers facing the camera | `uiElements` |
| `CCTVSteam` | Toggles the CCTV camera and feed view | `Toggle()` |
| `Wather/OpenMeteoManager` | Location, place name and weather | `Refresh()` |

## Flows

### Roof

1. Clicking the roof calls `SetRoofLifted(true)`; the state becomes `Busy`.
2. The `Roof_Remove` clip calls `LightsOn()`, then `OnAnimationComplete()`.
3. The state returns to `Idle` and the indoor UI appears.
4. **Home** calls `SetRoofLifted(false)`: lights turn off, the camera moves to the roof viewpoint and the `Rood_Add` clip plays.

### Weather

1. On Android, request fine location permission (waits up to 30 s).
2. Read GPS (waits up to 20 s). On failure, use the fallback `13.55, 76.46`.
3. With a GPS fix, get the place name from BigDataCloud reverse geocoding; otherwise show "Factory Location".
4. Request current temperature, humidity and weather code from Open-Meteo (15 s timeout).

Neither service is given an API key. When GPS succeeds, device coordinates are sent to both.

## Adding a viewpoint

1. Create an empty GameObject at the target position and add `CameraMover`.
2. On a button or an `Interaction`, call `MoveHere()`.
3. To make a world marker face the camera, add it to `CameraBillboardUI.uiElements`.

`CameraMover` changes position only; the camera keeps its current rotation.
