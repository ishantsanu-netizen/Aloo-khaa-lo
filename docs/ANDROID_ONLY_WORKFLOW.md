# NEXORIA — Android-Only Development Workflow

Status: Active workflow while the creator has access to an Android phone only.

## Objective

Keep development moving without claiming that the Unity Editor, Android compiler, or game runtime is available on the phone. Use GitHub as the source headquarters and prepare small, reviewable Unity-ready source changes.

## What we can do now

- Maintain project decisions, technical specifications, and milestone checklists.
- Create and review C# source files intended for Unity.
- Implement engine-independent gameplay logic where practical.
- Prepare original concept art and asset specifications.
- Design scene hierarchies, UI flows, quests, NPC data, and world layouts.
- Review repository changes and keep them organized in feature branches.
- Prepare step-by-step import and test instructions for later Unity use.

## What remains blocked until a compatible Unity environment is available

- Creating and saving actual Unity scenes and prefabs.
- Resolving Unity packages and compiling against the selected Editor version.
- Running Play Mode and Unity Test Runner.
- Producing a verified Android APK/AAB from Unity.
- Profiling frame time, memory, battery, and thermal behavior on the Poco C55.

A mobile code editor or browser IDE may help edit text, but it is not a substitute for the Unity Editor and Android build toolchain.

## Phone-first workflow

1. Keep each feature in a focused branch or small commit.
2. Prefer small C# files with minimal dependencies.
3. Keep gameplay rules separate from MonoBehaviours and scene objects.
4. Include a short README or test notes for each system.
5. Fetch changed files from GitHub after writing to verify repository contents.
6. Do not merge into main until the creator has reviewed the milestone.
7. When a Unity environment becomes available, import the source, compile, test, then record the exact Editor version and results.

## Immediate source milestones

1. Project shell and scene bootstrap.
2. Core elemental data and reaction lookup.
3. Health and damage rules.
4. Player input design for touch controls.
5. Quest objective data model.
6. Save-data schema and versioning.
7. Aurelis graybox specification.

## Quality gate

Every source-only milestone must be labelled **prepared, not Unity-tested** until it has been compiled and exercised in the Unity Editor. Device performance claims require a real device test.
