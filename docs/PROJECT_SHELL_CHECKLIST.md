# NEXORIA — Project Shell Checklist

Status: Source scaffold prepared; Unity Editor verification pending.

## Repository preparation

- [x] Create an isolated branch for the project shell.
- [x] Add the initial scene-loading utility.
- [x] Add the startup component.
- [x] Document how to assemble the Unity project.
- [ ] Review and merge the branch after the scaffold is verified.

## Unity Editor setup

- [ ] Create the Unity project using a currently supported Editor version.
- [ ] Record the exact Editor version in the repository.
- [ ] Install the matching Android Build Support module.
- [ ] Import the NEXORIA source scaffold.
- [ ] Create and save the Bootstrap scene.
- [ ] Create and save the Aurelis_Graybox scene.
- [ ] Add scenes to Build Settings / Build Profiles in the correct order.
- [ ] Confirm there are no compiler errors.

## First device test

- [ ] Configure Android Player settings.
- [ ] Create a development build.
- [ ] Install and launch on the Poco C55.
- [ ] Confirm Bootstrap opens Aurelis_Graybox.
- [ ] Record launch result, frame pacing, memory use, and device temperature.
- [ ] Fix issues before adding more systems.

## Completion rule

This milestone is complete only when the project opens in Unity without errors and the startup scene transition is verified. Android device validation is a separate required gate before calling the foundation device-tested.
