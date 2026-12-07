# Bloomfall opening and navigation

Open the project in Unity **2021.3.10f1**. In the Project panel, open `Assets/Bloomfall/Navigation/Scenes/BloomfallOpening.unity` and press Play. The first enabled scene under **File → Build Settings** is already Bloomfall Opening. For a Windows player, select **PC, Mac & Linux Standalone**, **Windows**, then **Build and Run**. Quit Game closes the built player.

## Scene and Hierarchy setup

The included opening scene has one root GameObject named **Bloomfall Navigation** with the **Menu Navigation** component. The scene and Inspector assignments are already in the project. If recreating the opening scene, create an empty root, attach `MenuNavigation.cs`, enter the scene paths below, and set **Menu Music** and **Frozen Preview**. Use the included opening scene path so Return to Main Menu can load it.

On Play, the root persists across scene loads and creates the **Bloomfall Canvas**. It uses **Screen Space – Overlay**, a **Canvas Scaler** set to **Scale With Screen Size** at **1280 × 720**, and a **Graphic Raycaster**. The script reuses an active scene **EventSystem** or creates one with a **Standalone Input Module** for the project's legacy input settings. Add only one EventSystem per scene. Each screen is a Canvas Group containing standard Unity UI Images, Labels, Buttons, and Sliders. Chapters also use RawImage previews. The live Hierarchy shows the current page beneath the Canvas.

The code assigns each button's Unity Button **On Click** listener when building the page, so the persistent On Click list in the Inspector can be empty. These are the bindings to inspect in the scripts:

| Screen | Button | Action |
| --- | --- | --- |
| Title | Start | `MenuNavigation.OpenMainMenu` |
| Main | Start Game | `MenuNavigation.StartGame`, loads the configured prologue |
| Main | Chapters, Options, Controls | `OpenChapters`, `OpenOptions`, `OpenControls` |
| Main | Quit Game | `MenuNavigation.QuitGame` |
| Chapter Select | Chapter card | Open its configured scene when the chapter is unlocked and in Build Settings |
| Chapter Select | Back | Main Menu |
| Settings | Apply | Save both volume sliders and the selected resolution/mode, then apply |
| Settings, Controls | Back | Return to the Main Menu or Pause, depending on where opened |
| Pause | Resume | Restore the previous gameplay time scale |
| Pause | Restart Checkpoint | Call the current scene's registered checkpoint restart, then resume |
| Pause | Options, Controls | Open the shared settings or movement controls |
| Pause | Return to Main Menu | Load Bloomfall Opening and show Main Menu |
| Results | Continue | Load the next unlocked, available chapter |
| Results | Replay Level | Start the just-completed chapter again |
| Results | Main Menu | Load Bloomfall Opening and show Main Menu |

## Build Settings and Inspector links

Keep Bloomfall Opening first. In **Bloomfall Navigation → Menu Navigation**, **Chapter Scene Paths** is a six-element list. Each configured scene must be enabled in **File → Build Settings → Scenes In Build**. Use the full project asset path, including `.unity`.

| Slot | Chapter | Current scene |
| --- | --- | --- |
| 0 | Underground Roots | `Assets/Scenes/Cave.unity` |
| 1 | Drowned Garden | `Assets/Bloomfall/DrownedGarden/Scenes/DrownedGarden.unity` |
| 2 | Frozen Sanctuary | `Assets/FrozenSanctuary.unity` |
| 3 | Withered Woods | `Assets/Scenes/woods.unity` |
| 4 | Forgotten City | `Assets/Scenes/SampleScene.unity`, the current city scene |
| 5 | Sky Garden | Awaiting the team scene. Leave blank until its real path is available. |

Select **Frozen Preview** from the existing `aurora_forest_arches_background.png` texture. The other preview images and title cover ship under **Navigation/Resources/BloomfallNavigation** and use the team's Bloomfall design-document artwork. Keep their Resources names when moving or replacing art.

### Forgotten Garden and level completion

The shared repository has no playable Forgotten Garden scene, so **Prologue Scene Path** is blank. Start Game gives a clear unavailable message until the real scene is added.

1. Add the team's completed prologue scene to **Scenes In Build**, and paste its asset path into **Prologue Scene Path** on the opening root.
2. In that scene, create a root named **Bloomfall Level Events** and attach `BloomfallLevelEvents.cs`.
3. Connect the existing Origin Seed pickup's completion event to **BloomfallLevelEvents → RecordSeedCollected**. Connect the existing cave-route exit to **BloomfallLevelEvents → EnterCaveAfterPrologue**. For each event, click **+**, drag the Bloomfall Level Events object into the target slot, and choose the method in the function dropdown. If the current event is implemented directly in C#, use a serialized `BloomfallLevelEvents` reference and call the same method. The route callback requires the seed to have been recorded and unlocks Underground Roots before loading it.
4. To wire an authored chapter, use the same component with its actual seed pickup → **RecordSeedCollected**, restoration completion → **RecordRegionRestored**, and exit or completion event → **FinishChapter**. Seed and restoration are tracked separately. Both are required to save chapter completion and unlock the next chapter. The event wiring can live in the existing level scripts instead of new triggers.
5. For a chapter with a custom checkpoint restart, expand **Restart Checkpoint** on the bridge, click **+**, assign the existing scene manager, and select its public, parameterless restart method. This forwards the button to the level's existing checkpoint behavior. The bridge is optional in levels already wired by C#.

Drowned Garden reports results at its existing exit after the Underwater Seed and switches to the shared pause menu when entered from Bloomfall Opening. Frozen Sanctuary reports results after the Ice Seed pickup animation. Both already register checkpoint actions. The existing LevelManager supplies checkpoint restart for woods and the city.

Underground Roots lacks a configured checkpoint and a verified seed/restoration/exit sequence. Woods has a seed pickup, but no verified restoration/exit event wired to this progression. Its **Collect Seed → Level Events** Inspector field can forward the existing pickup to the bridge. Forgotten City also needs its seed/restoration/exit events wired. Sky Garden needs the actual scene before its links can be assigned. There is no shortcut that marks missing content complete.

### Audio and sliders

**Menu Music** on the opening root currently uses the team's existing `BGM_Restoration.ogg` as a fallback. The design document's dedicated `BGM_Menu.ogg` is absent. To swap it later, import the approved track and drag it into **Menu Music**. The opening root creates a looping AudioSource that stops upon entering gameplay.

The shared **AudioManager** binds its **Music Source** and **Sfx Source** to the volume settings. Drowned Garden binds its existing **Ambience** and **Effects** sources. To integrate another scene that manages audio directly, call `AudioSettingsManager.Bind(musicSource, effectsSource)` after setting each source's authored base volume. The bindings preserve those base levels and multiply them by the saved per-channel slider values. **Apply** updates current sources, saves both sliders, and applies the Windows display selection. A newly bound source uses the same preferences.

## Playtest

1. From Bloomfall Opening, verify Start fades to Main Menu. Check Chapters shows six cards, then check Options and Controls return via Back. Controls lists only Left Arrow, Right Arrow, and Space.
2. In Options, set Music to zero and leave Effects up. Apply and confirm menu music stops. Relaunch and verify the values persist. Restore Music, set Effects to zero, apply, and confirm gameplay pickup effects mute while music plays when testing a connected level.
3. Once the real prologue is connected, Start Game should load it. Try its cave exit before and after obtaining the Origin Seed. Underground Roots should become selectable only after the completed prologue. After connecting the Cave's own completion events, verify Drowned Garden unlocks when the cave seed and restoration are reported.
4. Enter a connected level through the opening flow. Press Esc, confirm movement and physics pause, open Options and Controls, and return to Pause. Test Resume, Restart Checkpoint, and Return to Main Menu. Restart Checkpoint should use the latest real checkpoint where one is registered.
5. Finish Drowned Garden through its existing exit or collect the Ice Seed in Frozen Sanctuary. Verify Results, Continue, and Replay. Replay should reload the current chapter, and completed chapter status should persist after closing the app. Test Quit Game in a Windows build.
6. You can open a legacy scene directly in the Unity Editor to test that level on its own. The shared navigation is initialized by Bloomfall Opening, so use that scene for integration testing.
