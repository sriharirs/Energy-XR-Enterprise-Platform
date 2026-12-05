# ENERGY XR – Industrial Operations & Training Proof of Concept

ENERGY XR is a Unity-based proof of concept exploring how extended reality can support industrial equipment inspection, operational awareness and workforce training in an LNG processing environment.

The prototype combines an interactive 3D facility, equipment information, simulated IoT telemetry, operational alerts and a guided inspection workflow. It runs as a desktop application today, and its input handling is separated from the business logic so that XR controller input can be added later.

> **Status:** desktop MVP with a VR-ready input architecture. VR/OpenXR is **not** configured or tested. All sensor data is simulated.

## Screenshots

| Facility overview | Equipment inspection |
|---|---|
| ![Overview](Screenshots/01-overview.png) | ![Equipment selected](Screenshots/02-equipment-selected.png) |

| Warning state | Inspection completed |
|---|---|
| ![Warning state](Screenshots/03-warning-state.png) | ![Inspection complete](Screenshots/04-inspection-complete.png) |

## Key Features

- Interactive 3D LNG facility built from Unity primitives: storage tanks, transfer pump, control valve, piping, supports, control panel and safety rails.
- Click-to-select equipment (T-101 Storage Tank, P-101 Transfer Pump, V-101 Control Valve) with an information panel showing ID, name, type, status and description.
- Simulated IoT telemetry per equipment item: temperature, pressure and vibration, plus level for the tank. Values drift continuously around a base value.
- Equipment status (Operational, Warning, Critical) calculated from the readings against demonstration thresholds. Status is shown in the panel, on floating equipment labels and by tinting the equipment in the 3D scene.
- Keyboard fault injection to demonstrate alerts (see Controls).
- Guided inspection workflow ("LNG Facility - Routine Equipment Inspection") with five checkpoints, progress tracking and a completion summary with a PASS result.
- Input abstraction layer (`InputProvider`) separating mouse/keyboard handling from equipment, telemetry and training logic.

## Controls

| Input | Action |
|---|---|
| Left mouse click | Select equipment |
| `1` / `2` / `3` | Set the selected equipment to Normal / Warning / Critical (demo fault injection) |
| `Space` | Continue to the next inspection step (where prompted) |
| `R` | Restart the inspection after completion |

## Inspection Walkthrough

1. Click the Transfer Pump (P-101).
2. Press `Space` after reviewing the equipment information.
3. Press `Space` after inspecting the sensor readings.
4. Press `2` to simulate a fault and identify the Warning status.
5. Press `Space` to submit. The summary screen shows the tasks completed and the result.

## Running the Project

**Requirements**

- Unity 6.1 (developed with 6000.1.2f1) with the Universal Render Pipeline
- Unity Input System package (included in the project)

**Steps**

1. Clone the repository.
2. Open Unity Hub, choose **Add → Add project from disk** and select the cloned folder.
3. Open the scene `Assets/Scenes/EnergyXR_Main`.
4. In the **Game** view, select **Full HD (1920x1080)** and set **Scale** so the whole screen is visible.
5. Press **Play** and click inside the Game view so keyboard input is received.

## Project Structure

```text
Assets/
    Art/Materials/          Materials (e.g. ground)
    Scenes/                 EnergyXR_Main scene
    Scripts/
        Equipment/          EquipmentInfo, EquipmentSelector, EquipmentLabel
        Telemetry/          SensorData (simulated readings and status)
        Training/           InspectionWorkflow
        Input/              InputProvider (abstract), DesktopInput
        UI/                 SimpleInfoPanel, InspectionPanel, HeaderBar, UITheme
Documentation/              Architecture, Features, Roadmap
Screenshots/                Images used in this README
```

## Architecture Summary

```text
Input layer           DesktopInput (mouse / keyboard)  |  XR input (future)
                                  |
                          InputProvider (abstract)
                                  |
          -----------------------------------------------
          |                      |                      |
   Equipment selection     Telemetry simulation    Inspection workflow
   (EquipmentSelector)     (SensorData)            (InspectionWorkflow)
          |                      |                      |
          -----------------------------------------------
                                  |
                  UI: info panel, inspection panel, labels
```

Equipment, telemetry and training logic read input only through `InputProvider`. Adding VR means implementing a new `InputProvider` (controller ray, trigger and buttons) rather than changing the shared logic. See [Documentation/Architecture.md](Documentation/Architecture.md) for details.

## Limitations

- This is a proof of concept, not a production platform.
- Sensor values are **simulated**. The project does not connect to live industrial equipment, PLCs or IoT platforms.
- Warning and Critical thresholds are **demonstration values**, not real plant safety limits or engineering recommendations.
- VR/OpenXR is **not** configured and the application has **not** been tested on a headset. The architecture is prepared for it; the implementation is not.
- No standalone Windows build has been produced or tested. The project is run from the Unity Editor.
- The UI uses Unity's immediate-mode GUI (`OnGUI`) for speed of development. A production or VR version would move to Unity UI or UI Toolkit with world-space panels.
- No enterprise device management, LMS/xAPI integration, authentication, cloud backend or remote expert assistance is implemented.

## Future Roadmap

See [Documentation/Roadmap.md](Documentation/Roadmap.md). Planned directions include OpenXR interaction, world-space UI, live IoT data integration, LMS/xAPI reporting, remote expert assistance and enterprise device management.

## Author

Srihari Ramasubramony – Unity / C# developer.
