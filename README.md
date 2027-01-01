# Windows AI Assistant

A Windows 10/11 desktop assistant starter built with WPF and .NET 8.

## Current prototype

- Dark, minimal desktop interface.
- Animated ambient assistant orb (visual prototype only).
- Basic text input and UI state.
- GitHub Actions workflow to publish a self-contained Windows x64 build.

## Build from GitHub

Every push to `main` starts the workflow in **Actions → Build Windows AI Assistant**. You can also start it manually with **Run workflow**.

When the workflow succeeds, download the `Windows-AI-Assistant-win-x64` artifact from the run summary. Extract the ZIP and launch `WindowsAIAssistant.exe`.

The build is self-contained and does not require installing the .NET runtime on the target PC.

## Important prototype limits

Voice capture, speech playback, AI provider connections, local models, memory, and Windows automation are not connected yet. The microphone button and orb are currently UI demonstrations, not real voice interaction. Those features will be added as separate, permission-controlled modules.
