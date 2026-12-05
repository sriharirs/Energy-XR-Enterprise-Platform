# Features

This list separates what is implemented from what is not, so the prototype is not mistaken for a production platform.

## Implemented

| Feature | Description |
|---|---|
| 3D LNG facility | Small industrial scene built from Unity primitives: tanks T-101 and T-102, pump P-101, valve V-101, piping, pipe supports, control panel CP-101 and safety rails |
| Equipment selection | Left-click selection using a camera raycast |
| Equipment information | Panel showing ID, name, type, status and description |
| Simulated telemetry | Temperature, pressure, vibration and (tank only) level, updated every second with smooth variation |
| Status and alerts | Operational, Warning and Critical states derived from the readings; shown in the panel, on labels and as a colour tint on the equipment |
| Fault injection | Keys `1`, `2`, `3` set the selected equipment to Normal, Warning or Critical |
| Floating labels | Equipment ID labels above each item, coloured by status |
| Guided inspection | Five-checkpoint "LNG Facility - Routine Equipment Inspection" scenario with progress tracking |
| Completion summary | Scenario, equipment inspected, tasks completed and PASS result; `R` restarts |
| Input abstraction | `InputProvider` / `DesktopInput` separate input from shared logic |
| Industrial UI styling | Dark title bar, themed panels and status colours |

## Equipment Reference

| ID | Name | Type | Telemetry shown |
|---|---|---|---|
| T-101 | Storage Tank | Tank | Temperature, pressure, vibration, level |
| P-101 | Transfer Pump | Pump | Temperature, pressure, vibration |
| V-101 | Control Valve | Valve | Temperature, pressure, vibration |

All values are illustrative simulation data.

## Not Implemented

- VR / OpenXR configuration, XR Interaction Toolkit or XR Device Simulator
- Testing on a physical headset
- Standalone Windows build
- Live IoT, PLC or SCADA connectivity
- Remote expert assistance or video calls
- LMS or xAPI integration
- Enterprise device management (MDM/UEM)
- User accounts, authentication, cloud backend or persistent training records
- Scoring beyond completion of the five checkpoints
- Automated tests
