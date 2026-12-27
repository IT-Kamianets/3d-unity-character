# Breaking changes

What games must change when they move to a new version of this package. Newest first. While the package is
`0.x`, a breaking change is a `minor` bump; list it here in the same pull request.

## 0.3.0

Needs Unity 6000.7 or newer. Upgrade the project first, or stay on the previous tag. No API was removed.

## 0.2.0

- Engine dependencies are now declared in `package.json`: add the packages it lists to the game's
  `Packages/manifest.json` with their tags.
- `Resimulate(command, deltaTime)` is new: it steps the motor without raising events, for replaying commands.
- `CharacterAnimator` runs after the motor each frame.

## 0.1.0

First release. The package does not depend on `3d-unity-input`: the character is driven by commands, input
belongs to the constructor's controls package.
