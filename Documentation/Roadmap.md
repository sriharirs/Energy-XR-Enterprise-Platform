# Roadmap

These are proposed extensions, **not** implemented features. They are ordered roughly by how directly they build on the current prototype.

## Near Term

1. **Standalone build and demo video** – Produce and test a Windows build, and record a short walkthrough.
2. **World-space UI** – Replace the immediate-mode GUI with Unity UI or UI Toolkit panels anchored in the scene, ready for VR use.
3. **OpenXR interaction** – Install the XR Interaction Toolkit, configure OpenXR, implement an `XRInput : InputProvider` and test with the XR Device Simulator, then on a headset.
4. **Richer assessment** – Per-step scoring, time taken, and mistakes recorded, instead of completion only.

## Mid Term

5. **Configurable scenarios** – Define inspection procedures and equipment in data files (for example ScriptableObjects or JSON) rather than in code.
6. **Live telemetry adapter** – Replace the simulated source in `SensorData` with a feed from an API or message broker (for example MQTT), keeping the same display logic.
7. **Persistent training records** – Store session results locally, then export them.

## Longer Term

8. **LMS / xAPI connectivity** – Report completions and scores to a learning record store.
9. **Remote expert assistance** – Shared sessions, live video and spatial annotations between a field user and an expert.
10. **Enterprise device management** – Deployment and configuration through MDM/UEM tooling for headset fleets.
11. **Digital twin integration** – Drive the 3D model from engineering data and live asset state.
12. **Cloud analytics and reporting** – Aggregate training and inspection data across users and sites.
