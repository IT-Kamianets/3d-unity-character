# Changelog

All notable changes to this package will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## 0.2.0

Fixes from the November 2026 code review:

- Speed on slopes no longer depends on the frame rate.
- `Resimulate` steps the motor without raising events, for replaying commands.
- `CharacterAnimator` runs after the motor each frame.
- Engine dependencies are declared in `package.json`, so a registry resolves the whole tree.

## [Unreleased]

### Fixed

- The character can walk at a high frame rate: the body no longer ignores steps shorter than the controller's default minimum move distance, which kept it standing still above about 300 frames a second.

### Added

- `IAimSource`: an aim ray for gameplay, e.g. a VR hand.

### Added

- `CharacterAnimator`: movement → standard Animator parameters.

### Added

- Initial Unity package structure (`Runtime`, `Editor`, `Tests` assemblies).
- `CharacterMotor`: command-driven movement on `CharacterController` — walk, sprint, crouch, jump (coyote time, jump buffer), slopes, steps, steep-slope sliding.
- `CharacterCommand`, `CharacterSettings`, `CharacterState` (`GetState`/`SetState`), `Teleport`.
- Events `Jumped`, `Landed`, `LeftGround`, `CrouchChanged`; `EyePosition`/`EyeHeight` for cameras.

- `ConsumeCommand()` for stepping on a fixed tick (keeps a jump pressed between steps).
- `CharacterState` carries the coyote-time and jump-buffer timers, so a restored state replays exactly.

### Changed

- No longer depends on `3d-unity-input`: the character is driven by commands, input belongs to the constructor's controls package.
