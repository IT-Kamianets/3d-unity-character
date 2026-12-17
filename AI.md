# AI.md: 3d-unity-character (for coding agents)

`com.itkamianets.3d-unity-character` is the reusable player character of the IT-Kamianets 3D Engine: walking,
sprinting, jumping, crouching, ground detection, slopes and steps on Unity's `CharacterController`. It reads no
input and owns no camera: whatever controls it (a constructor's controls package, an AI, the network) gives it a
`CharacterCommand`. Namespace `ITKamianets.Engine.Character`, assemblies `ITKamianets.Engine.Character` (Runtime,
references Core), `ITKamianets.Engine.Character.Editor` (empty so far). Depends on `3d-unity-core` and the Unity
physics and animation modules (declared in `package.json`). Unity 6000.6. Version in `package.json`.

## Public API by file

| File | Public API |
| --- | --- |
| `Runtime/CharacterMotor.cs` | `CharacterMotor : MonoBehaviour` (requires `CharacterController`, one per object; origin at the feet): `SetCommand(in CharacterCommand)`, `ConsumeCommand()`, `Simulate(command, deltaTime)`, `Resimulate(command, deltaTime)` (no events), `Teleport(position, yaw)`, `GetState()` / `SetState(in CharacterState)`; events `Jumped`, `Landed(float impactSpeed)`, `LeftGround`, `CrouchChanged(bool)`; read-only `Velocity`, `IsGrounded`, `IsOnSteepSlope`, `IsCrouching`, `IsSprinting`, `GroundNormal`, `GroundCollider`, `Yaw`, `EyeHeight`, `EyePosition`, `Settings`; `SimulateInUpdate` (default on). |
| `Runtime/CharacterCommand.cs` | `struct CharacterCommand`: `Move` (world-space direction), `Yaw` (degrees), `Sprint`, `Jump` (true on the press step), `Crouch` (held). |
| `Runtime/CharacterSettings.cs` | `[Serializable] class CharacterSettings`: `WalkSpeed`, `SprintSpeed`, `CrouchSpeed`, `Acceleration`, `Deceleration`, `AirAcceleration`, `JumpHeight`, `Gravity`, `MaxFallSpeed`, `CoyoteTime`, `JumpBuffer`, `SlopeLimit`, `StepHeight`, `SlideSpeed`, `GroundLayers`, `Radius`, `StandingHeight`, `CrouchingHeight`, eye heights and `EyeHeightSpeed`. Meters and meters per second. |
| `Runtime/CharacterState.cs` | `struct CharacterState`: `Position`, `Yaw`, `Velocity`, `IsGrounded`, `IsCrouching`, `SinceGrounded` (coyote timer), `SinceJumpRequested` (jump buffer). |
| `Runtime/CharacterAnimator.cs` | `CharacterAnimator : MonoBehaviour` (requires the motor, execution order 100): feeds the model's Animator `Forward`, `Right`, `Speed`, `Grounded`, `Crouching`, `VerticalSpeed`; static parameter hashes; skips parameters the controller lacks. |
| `Runtime/IAimSource.cs` | `interface IAimSource { bool TryGetAimRay(out Ray ray); }`: a VR hand or turret barrel that gameplay asks for the aim, falling back to its own default when none or false. |
| `Runtime/*.asmdef`, `Editor/*.asmdef`, `Tests/*` | The assemblies. `Tests/Editor/CharacterMotorTests.cs` covers slope speed and wall contact; `Editor` and `Tests/Runtime` hold only asmdefs. |

## Usage rules

- Control the character only through `CharacterCommand`: `SetCommand` each frame, or `Simulate` / `ConsumeCommand`
  on a fixed tick with `SimulateInUpdate` off. Never read input or a camera inside this package; a constructor's
  controls package builds the command (for example forward is where the camera looks).
- Networked characters: the server and the client prediction run the same `Simulate(command, deltaTime)` steps;
  correct a predicted character with `SetState` and replay newer commands with `Resimulate`, so sounds and effects
  do not play twice.
- Other packages read the character, they do not change it: `EyePosition` for a first-person camera, the events
  and `GroundCollider` for footsteps, `Velocity` and `IsSprinting` for animation.
- Do not add game rules, input or camera code. Keep the only engine dependency `3d-unity-core`; the character no
  longer depends on `3d-unity-input`.
- Put the model's clips without root motion on the Animator: the motor moves the character.

## Traps

- `Jump` is a press, not a hold. It is remembered briefly (jump buffer) inside the motor; `SetCommand` keeps a
  press until the next step takes it, and `ConsumeCommand` clears it. Set `Jump` on the step it was pressed only.
- The transform origin is at the feet, not the capsule centre.
- `Resimulate` raises no events; `SetState` raises none either. Only `Simulate` does.
- The motor keeps the horizontal speed apart from `Velocity`, so speed on slopes does not depend on the frame rate.
  Do not feed `Velocity` back as the next planar speed.
- The body must not ignore short steps: the controller's minimum move distance is set to 0 for this reason (the
  character stood still above about 300 frames a second otherwise).
- `CharacterAnimator` runs after the motor each frame (execution order 100); keep it that way, or it shows the
  previous frame's speed.
- Every visible file or folder in this package needs its `.meta` with a unique guid, committed. Create C# files
  in Unity (it writes the `.meta`), or copy the guid format by hand and check with
  `node .release/check-package.mjs`. Never rename a file without its `.meta`: references use the guid.

## Verification honesty

CI does not run Unity (no license): C# is not compiled and `Tests/` do not run there. CI checks the changeset,
`package.json`, the `.meta` pairs and the release step. Compile and run the Test Runner (EditMode and PlayMode)
in Unity 6000.6 before opening a pull request and say so in it.

## Releasing

Not by hand. Add `.changeset/<topic>.md`; the owner merges; the "chore(release): publish" pull request bumps
`package.json` and writes `CHANGELOG.md`; merging it creates the tag `v<version>` and a GitHub release.
See `AGENTS.md` and `CONTRIBUTING.md`.
