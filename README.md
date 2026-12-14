# AgroTwin — Agricultural Digital Twin Simulation

**AgroTwin** is a Unity 3D-based agricultural digital twin prototype developed within the scope of Agricultural Technologies.

The project simulates agricultural production processes, crop growth dynamics, and environmental conditions in a 3D environment. It brings together planting planning, wheat growth, and environmental scenarios such as wind, frost, and drought.

## Key Features

- **Agricultural Planting Management:** Manages planting plans and environmental parameters across the simulated terrain.
- **Crop Growth Simulation:** Models wheat development and growth dynamics under different environmental conditions.
- **Crop Health Monitoring:** Simulates crop vitality and its response to changing environmental conditions.
- **Environmental Simulations:** Includes wind, frost, and drought scenarios to explore their effects on agricultural production.
- **Interactive User Interface:** Provides simulation data monitoring and scene navigation through an interactive interface.

## Technologies

| Category | Technologies |
|---|---|
| Game Engine | Unity 3D |
| Rendering Pipeline | Universal Render Pipeline (URP) |
| Programming Language | C# |
| Terrain & Environment | Procedural Terrain Painter |
| UI Components | TextMesh Pro |

## Project Structure

```text
AgroTwin/
├── Assets/
│   ├── Scripts/
│   │   ├── TarimEkimMerkezi.cs
│   │   ├── BuğdayBuyume.cs
│   │   ├── BuğdayCanli.cs
│   │   ├── BugdayRuzgari.cs
│   │   └── UIManager.cs
│   └── Scenes/
│       ├── Scene_Login
│       └── Scene_Main
├── Packages/
└── ProjectSettings/
```

## Getting Started

1. Clone or download this repository.
2. Open Unity Hub.
3. Select **Add Project** and choose the downloaded project directory.
4. Open the project using a compatible Unity Editor version.
5. Open `Scene_Login` or `Scene_Main` from the `Assets/Scenes/` directory.
6. Run the scene to explore the simulation.

## Project Scope

AgroTwin is an academic prototype designed to explore the integration of digital twin concepts into agricultural applications.

It provides a 3D simulation environment for examining crop development, planting processes, and the potential effects of environmental conditions on agricultural production.

## Development

This project was developed as part of an academic Agricultural Technologies project, combining simulation, software development, and agricultural modeling.

---

**Project:** AgroTwin  
**Domain:** Agricultural Technologies · Digital Twin · Simulation  
**Engine:** Unity 3D  
**Language:** C#
