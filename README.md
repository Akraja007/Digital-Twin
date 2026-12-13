# Factory Digital Twin

An interactive 3D factory built in Unity 6 (URP). Fly around the site, lift the roof to see inside, jump to viewpoints, open a CCTV feed and read live local weather.

## Features

- Free-fly camera (move and look) with pitch limits
- Animated roof removal that reveals the interior and turns on indoor lights
- In-world markers that move the camera to the assembly line and camera viewpoints
- CCTV feed toggle with a "no signal" state
- Live temperature, humidity and conditions from [Open-Meteo](https://open-meteo.com/), using device GPS on Android
- Factory overview panel (production, power and efficiency are static placeholder values)

## Requirements

- Unity **6000.3.27f1**
- Universal Render Pipeline 17.3.0 and Input System 1.20.1 (installed from the package manifest)
- Internet access for weather data

## Getting started

```bash
git clone https://github.com/Akraja007/Digital-Twin.git
```

1. Add the folder in Unity Hub and open it with 6000.3.27f1.
2. Open `Assets/Scenes/FactoryScene.unity`.
3. Press Play.

## Controls

| Action | Input |
|---|---|
| Move | WASD, arrow keys, gamepad left stick |
| Look | Mouse or pointer movement, gamepad right stick |
| Interact | Click or tap the roof, markers and buttons |
| Return outside | **Home** button |

## Documentation

See [docs/DOCUMENTATION.md](docs/DOCUMENTATION.md) for architecture and script reference.
