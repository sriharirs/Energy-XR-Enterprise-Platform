# Architecture

This document describes how ENERGY XR is structured and why. It describes what is **implemented**; planned extensions are listed separately in [Roadmap.md](Roadmap.md).

## Design Goal

Desktop and future XR experiences should share the same equipment, telemetry and training logic. Only the input and interaction layer should differ.

## Layers

```text
                     ENERGY XR
                         |
              ---------------------
              |                   |
        Desktop input         XR input (not implemented)
        Mouse / Keyboard      Controllers
              |                   |
              ---------------------
                         |
                  InputProvider
                         |
      ------------------------------------------
      |                   |                    |
  Equipment           Telemetry            Training
  selection           simulation           workflow
      |                   |                    |
      ------------------------------------------
                         |
               Facility scene + UI
```

## Components

| Script | Folder | Responsibility |
|---|---|---|
| `InputProvider` | Scripts/Input | Abstract input contract: select, pointer ray, confirm, restart, fault request |
| `DesktopInput` | Scripts/Input | Implements `InputProvider` using the Unity Input System (mouse and keyboard) |
| `EquipmentInfo` | Scripts/Equipment | Data component: ID, name, type, description, operating status |
| `EquipmentSelector` | Scripts/Equipment | Raycasts from the pointer ray and stores the selected `EquipmentInfo` |
| `EquipmentLabel` | Scripts/Equipment | Draws a floating ID label above equipment, coloured by status |
| `SensorData` | Scripts/Telemetry | Simulates temperature, pressure, vibration and level; evaluates status; tints the equipment |
| `InspectionWorkflow` | Scripts/Training | Five-step inspection state machine; exposes progress and result |
| `SimpleInfoPanel` | Scripts/UI | Shows the selected equipment, status and readings; forwards fault requests |
| `InspectionPanel` | Scripts/UI | Shows the current task, progress and completion summary |
| `HeaderBar` | Scripts/UI | Title bar |
| `UITheme` | Scripts/UI | Shared colours and drawing helpers |

## Data Flow

1. `DesktopInput` reads the mouse and keyboard.
2. `EquipmentSelector` asks `InputProvider` whether select was pressed and for the pointer ray, performs a physics raycast, and finds the `EquipmentInfo` on the hit object or its parent.
3. `SensorData` (on each equipment object) generates readings once per second using smooth noise around base values, evaluates them against threshold values, and writes the resulting status into `EquipmentInfo.operatingStatus`.
4. `SimpleInfoPanel` and `EquipmentLabel` read `EquipmentInfo` and `SensorData` to display information.
5. `InspectionWorkflow` reads the current selection, the equipment status and confirm/restart input to advance through its steps.

## Status Evaluation

`SensorData` compares each reading with demonstration thresholds:

- **Critical** if any reading reaches its critical threshold.
- **Warning** if any reading reaches its warning threshold.
- **Operational** otherwise.

These thresholds are illustrative values for the prototype, not real operating limits. A fault level (0, 1 or 2) can be injected through input to offset the readings and demonstrate alerts.

## Inspection Workflow

`InspectionWorkflow` holds the task list and a current step index. Workflow logic is kept separate from presentation: `InspectionPanel` only reads the workflow's state. The checkpoints are:

1. Select the target equipment (P-101).
2. Review the equipment information (confirm).
3. Inspect the sensor readings (confirm).
4. Identify the Warning status after a simulated fault.
5. Submit the inspection (confirm).

Completion produces a summary (scenario, equipment, tasks completed, result).

## Extension Point for VR

To add VR, create a class such as `XRInput : InputProvider` that maps:

- the controller ray to `PointerRay`,
- the trigger to `SelectPressed`,
- a button to `ConfirmPressed` and `RestartPressed`,
- a menu or button combination to `FaultRequest`.

Then reference it from `EquipmentSelector`, `SimpleInfoPanel` and `InspectionWorkflow` instead of `DesktopInput`. The planned integration uses OpenXR and the XR Interaction Toolkit. This has **not** been implemented or tested.

## Known Architectural Limitations

- The UI uses immediate-mode GUI (`OnGUI`), which is screen-space and unsuitable for VR. A VR version needs world-space Unity UI or UI Toolkit.
- Components are wired through Inspector references rather than a service or event system; this is acceptable at this scale but would be replaced as the project grows.
- Telemetry is generated locally. The data source is isolated in `SensorData`, so it could later be replaced by a feed from a message broker or API.
