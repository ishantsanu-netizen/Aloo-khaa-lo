# Aurelis District 1 — Graybox Design Document

**Project:** NEXORIA (working title)  
**Game target:** Trial V1, Android  
**Engine:** Unity  
**Primary device target:** Poco C55  
**Status:** Design baseline finalized from the 70-question Aurelis Graybox sequence  
**Repository branch:** `foundation/project-shell`

---

## 1. Purpose and scope

This document converts the 70 Aurelis Graybox decisions into a practical design baseline for the first playable blockout of **Aurelis District 1: Industrial Frontier**.

**Trial V1 contains one district only.** The wider Aurelis plan anticipates six major districts, but District 2 and the remaining districts are future-update content. Do not build or imply that they are part of the V1 playable map.

The graybox should establish navigable space, scale, landmarks, vertical circulation, exploration gates, and the opening story route. It is not a final-art specification and does not claim that the district has already been implemented or tested in Unity.

## 2. District identity

- **Name:** Industrial Frontier
- **Role:** The first playable district of Aurelis in Trial V1.
- **Visual identity:** Dark industrial wasteland, experimental science-fiction architecture, neon accents, fog, and mysterious silhouettes.
- **Condition:** Dangerous restricted zone with security systems and unexplained activity.
- **Controlling authority:** A private corporation with a heavy corporate military presence.
- **Primary landmark:** A giant mechanical corporate megastructure with suspended industrial platforms.
- **Secondary landmark:** A giant abandoned power station.
- **Atmosphere:** Dark, foggy, mysterious, and tense; the opening reveal takes place at night.

## 3. World layout and scale

The district is intended to feel large and exploratory, with several connected subareas and meaningful verticality. Its boundaries and internal routes should use a hybrid organic layout: irregular natural edges combined with interconnected industrial sections.

The overall district composition combines:

1. A central industrial megastructure.
2. Multiple industrial sectors with distinct functions.
3. Elevated platforms and underground exploration.
4. Natural terrain such as mountains, forests, and river corridors.
5. Abandoned wasteland surrounding active or restricted industrial infrastructure.

The wider Aurelis world is planned around six major districts, individually defined, but only the Industrial Frontier is in the Trial V1 scope.

### Traversal and access

Use a hybrid access model:
- Open spaces support free exploration.
- Story-gated facilities unlock through narrative progress.
- Restricted corporate locations remain inaccessible until the appropriate conditions are met.
- Hidden routes and discoveries reward careful exploration.

The district's circulation should combine roads, natural routes, and suitable public or industrial transport links. Suspended platforms use a mix of:
- Elevators and lifts.
- Bridges and walkways.
- Transport pods.
- Ladders, scaffolding, and traversal routes.

Different platforms may support industrial machinery, corporate security, research laboratories, or energy infrastructure. Their support systems should vary by location: steel pillars, cables, mechanical arms, fictional energy systems, and structures integrated into mountain terrain.

## 4. Landmark specifications

### 4.1 Corporate megastructure

The dominant skyline feature is a giant mechanical megastructure surrounded by suspended industrial platforms. Its architecture should feel experimental and unfamiliar rather than like a conventional factory.

Graybox requirements:
- Establish a clear silhouette visible from the opening river crossing.
- Make the central structure readable from multiple district viewpoints.
- Give platforms distinct heights and functions.
- Provide a legible network of lifts, bridges, pods, ladders, and maintenance paths.
- Reserve restricted access points for later story progression.

### 4.2 Abandoned power station

The secondary landmark is a giant abandoned power station. Its recognizable components include:
- Cooling towers.
- A reactor chamber.
- A turbine hall.
- Suspended energy conduits.

The station is unstable. Its condition has multiple contributing causes: technical failures, experimental energy technology, corporate negligence, and unexplained external events. Represent instability through environmental storytelling and controlled effects rather than constant high-cost simulation.

### 4.3 Distortion fields

Experimental energy technology produces distortion fields that fluctuate unpredictably in selected areas.

The intended player-facing effects combine:
- Visual distortion.
- Changes in environmental behaviour.
- Distinctive audio.
- Spatial or route changes.
- Gameplay ability interactions.

These effects must be budgeted carefully for the Poco C55 target. Use authored, bounded effects and avoid expensive always-on world-wide simulation.

## 5. Entry route and opening reveal

The district has multiple entrances overall, but the opening story uses one specific route:

1. The protagonist approaches via a river crossing.
2. The crossing is a broken suspension bridge.
3. The bridge is heavily destroyed; only a narrow remaining route connects the two sides.
4. Traversal combines walking, climbing, jumping, and elemental interactions.
5. On reaching the far side, the player receives a panoramic reveal of the Industrial Frontier.
6. The reveal takes place at night, with neon lights, darkness, and mysterious silhouettes.
7. Suspended industrial platforms dominate the skyline.

The bridge should be a controlled introduction to the district's traversal language. Its graybox must communicate the safe route clearly while preserving the feeling of danger.

## 6. Exploration content and access philosophy

The district should balance four encounter types:
- Abandoned facilities.
- Corporate security infrastructure.
- Hidden research facilities.
- Environmental exploration.

Some discoveries are visible immediately; others emerge through exploration or story progression. Do not make every mystery dependent on a marker or explicit prompt.

The district's scale should come from a sequence of distinct subareas and landmark relationships, not simply a large empty footprint. Keep routes readable and avoid visual clutter that hides navigation cues.

## 7. Opening story sequence: distortion and SERVER 404

The first major discovery is a main-story event/cinematic connected to a distortion field.

### Sequence baseline

1. The player reaches the first distortion-field discovery area.
2. A nearby NPC receives or notices a mysterious transmission from **NULL**.
3. NULL communicates through a transmission rather than appearing physically at this stage.
4. NULL's voice dynamically shifts between human-like, distorted, and digital tones.
5. The warning is cryptic and incomplete; it does not explain the danger.
6. A nearby NPC reacts to the transmission and recognizes its signal, but is confused about why it appeared here.
7. The NPC independently investigates nearby equipment.
8. The NPC discovers old **SERVER 404** records hidden inside the equipment.
9. The records reveal only fragmented, incomplete history. The truth remains uncertain.
10. Accessing the records triggers a story cinematic.
11. The first reveal in the archived footage is an unidentified figure whose identity remains hidden.
12. The figure appears only in reflective surfaces; multiple reflective surfaces may show it.
13. Its appearances are brief and unpredictable.
14. NULL interrupts the recording.
15. The interruption contains no spoken words, only an unusual digital signal.
16. The signal uses changing electronic pulses, interference, and audio distortion.
17. The equipment unexpectedly reboots.
18. After restart, multiple screens display different mysterious information.
19. The NPC panics and wants to leave.
20. The protagonist's response is a player choice with consequences.

This sequence should be paced as a deliberate story beat, not as a continuous stream of jump scares. The reflective figure remains unidentified.

## 8. Player choices and consequence rules

The opening decision can affect multiple story dimensions:
- Whether the NPC remains involved in the investigation.
- Whether the protagonist gains access to additional SERVER 404 records.
- NULL's relationship with the protagonist.
- How suspicious the corporation becomes of the protagonist.
- Whether certain locations become accessible later.

Major decisions are **fully permanent**. Do not provide a reset or rollback for major narrative choices.

The game should not explicitly announce or label consequences. Players discover changes naturally through the world, character behaviour, and later story events. Avoid pop-up morality scores or explicit consequence notifications.

The design must make consequences fair and legible through authored changes over time, even when it does not explain them directly. Record the underlying state in the game's narrative logic so later chapters can consistently respect the player's decision.

## 9. NULL design and narrative rules

NULL is a significant mysterious presence whose objective remains completely unknown across multiple chapters.

- NULL remembers every important player decision.
- NULL's behaviour toward the protagonist changes significantly in response to those decisions.
- NULL communicates rarely, only during important story moments.
- Its first physical appearance is brief: it appears for a few seconds and disappears.
- Immediately after that disappearance, there is no obvious discovery or reward. The scene leaves unanswered questions.
- NULL's objective must remain mysterious; do not resolve it in District 1's first chapter.

NULL's communication and appearance should be rare enough to retain significance. Do not turn NULL into a constant companion or routine quest-giver.

## 10. Chapter ending

The first major story chapter concludes with an **exploration discovery**: the protagonist finds a mysterious new location.

The ending should:
- Reward exploration.
- Establish a clear new point of interest.
- Leave the location's deeper purpose unresolved.
- Create a natural narrative reason to continue into a later chapter.

Do not replace this selected ending with a corporate reveal, a SERVER 404 explanation, or a NULL confrontation. Those can remain future story possibilities, but the selected chapter-ending beat is the discovery of a new location.

## 11. Graybox implementation priorities

Build the district in reviewable stages rather than attempting the entire world at once.

### Stage A — Terrain and footprint
- Establish the organic district boundary.
- Block out river, mountain edges, wasteland, and major elevation changes.
- Define the main playable footprint and subarea boundaries.
- Check that the district reads as one connected place.

### Stage B — Landmark silhouettes
- Block out the corporate megastructure.
- Add suspended platforms and their support logic.
- Block out the abandoned power station and its major volumes.
- Validate skyline readability from the river bridge and key viewpoints.

### Stage C — Traversal network
- Build the broken suspension bridge entry route.
- Add primary roads and natural routes.
- Add lifts, bridges, pods, ladders, scaffolding, and underground connections as graybox elements.
- Mark story-gated and restricted access points.

### Stage D — Exploration subareas
- Place representative abandoned facilities.
- Place corporate security infrastructure.
- Place hidden research facilities.
- Add environmental exploration spaces and optional discoveries.

### Stage E — Story route blockout
- Stage the night-time panoramic reveal.
- Block the first distortion-field area.
- Block the NPC equipment investigation and SERVER 404 record discovery.
- Reserve cinematic sightlines and reflective surfaces.
- Block the chapter-ending mysterious location.

### Stage F — Performance and usability pass
- Keep geometry modular and reusable.
- Use level-of-detail and occlusion strategies when the Unity environment becomes available.
- Limit active distortion effects and simultaneous screen/audio effects.
- Test traversal readability, camera framing, loading boundaries, and performance on the Poco C55.
- Do not mark the district production-ready until it has been built and tested in Unity on target hardware.

## 12. Mobile performance principles

The target is a large-feeling district on a modest Android device. Visual ambition must be balanced with predictable frame time and memory use.

Recommended graybox constraints:
- Prioritize silhouette, composition, and navigation before detailed geometry.
- Use modular industrial pieces and repeated structural kits.
- Separate distant skyline dressing from traversable geometry.
- Keep expensive distortion effects local and time-bounded.
- Avoid unnecessary physics on decorative objects.
- Use streaming or staged loading where the final layout requires it.
- Profile on the actual target device before setting final budgets.

No specific polygon, draw-call, texture-memory, or frame-rate budget is claimed by this design document; those values must be measured and set during Unity implementation.

## 13. Out of scope for this document

This document does not define or implement:
- District 2 or any additional V1 district.
- Final art assets, final materials, or final lighting.
- Completed Unity scenes, prefabs, animations, or cinematics.
- Final quest dialogue or the full SERVER 404 mystery.
- A final map coordinate system or exact world dimensions.
- A verified Android build or performance result.

## 14. Acceptance checklist for the first graybox

- [ ] Only Industrial Frontier is included in the Trial V1 playable district.
- [ ] The district has an organic boundary and connected industrial subareas.
- [ ] The river, mountain edges, wasteland, and major elevation changes are represented.
- [ ] The corporate megastructure and suspended platforms form the dominant skyline.
- [ ] The abandoned power station reads as a distinct secondary landmark.
- [ ] The broken suspension bridge provides the opening river-crossing route.
- [ ] The far-side viewpoint supports the night-time panoramic reveal.
- [ ] Multiple traversal types are represented in the blockout.
- [ ] Open, story-gated, restricted, and hidden routes are distinguishable.
- [ ] Representative abandoned, security, research, and environmental exploration spaces exist.
- [ ] The distortion-field story area and SERVER 404 cinematic space are reserved.
- [ ] The chapter-ending mysterious location is represented as an exploration discovery.
- [ ] The layout is reviewed for mobile readability and target-device performance.

## 15. Implementation status

**Design status: Finalized from the 70-question sequence.**  
**Unity implementation status: Not yet built or validated.**

This is the authoritative design baseline for the next Aurelis District 1 graybox planning step. Any future change should be recorded as an explicit revision rather than silently changing these selected decisions.
