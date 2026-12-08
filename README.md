# AR Monster Survival --- Local Setup and Run Guide
 The project's `ProjectSettings/ProjectVersion.txt` identifies the Editor version, and
`Packages/manifest.json` specifies its package dependencies. Open the
project with the recorded Editor version first. Avoid upgrading packages
before confirming that the project opens and runs.

## Open it in Unity

1.  Start **Unity Hub**.
2.  Choose **Add** / **Add project from disk**.
3.  Select the project root folder. (After git cloning or downloading)
4.  Open the project with the Editor version shown in
    `ProjectSettings/ProjectVersion.txt`.
5.  Wait for Unity to import assets and resolve packages. The first
    opening may take several minutes.
6.  If Unity asks to resolve packages, allow it to use the dependencies
    in `Packages/manifest.json`.
7.  Open the Console window and check for script compilation errors.

If the required Editor version is not installed, install that exact
version through Unity Hub before opening the project.

## Run in the Unity Editor

1.  In the Project window, locate and open the **Main Menu** scene.
2.  Press **Play**.
3.  Select Easy, Medium or Hard.
4.  Select **Play** to enter the gameplay scene.
5.  In the Editor, use the left mouse button to test shooting.

The uploaded `MainMenuController.cs` loads a scene named `MainScene`.
The gameplay scene must therefore be named `MainScene`, or that scene
name must be updated in the script. Ensure both the Main Menu and
gameplay scenes are included in the project's scene list.

The Unity Editor is useful for checking the menu and mouse-based
shooting, but the AR camera feed and device tracking must be tested on a
compatible Android phone.

## Build and run on Android

1.  In Unity Hub, confirm Android Build Support is installed for the
    project's Editor version.
2.  Open the project in Unity.
3.  Open **File → Build Profiles** (the exact menu label may vary by
    Editor version).
4.  Select Android as the build platform. If prompted, switch platform
    and wait for Unity to finish.
5.  Confirm that the Main Menu scene and gameplay scene are included in
    the scene list, with Main Menu first.
6.  Connect an ARCore-compatible Android phone with USB debugging
    enabled.
7.  Choose **Build And Run**, or choose **Build** to create an APK and
    install it on the phone separately.
8.  Launch the app and allow camera permission when requested.

The game uses AR Foundation with the Google ARCore XR Plugin. If the
phone is not ARCore-compatible, the AR camera/tracking features may not
initialize.

## Basic gameplay

-   Move and rotate the phone to look around the AR environment.
-   Tap the screen to shoot.
-   Choose a difficulty in the Main Menu before starting. (Default is medium)
-   Each eliminated monster awards 100 points.
-   Reach the selected difficulty's target score before the timer
    expires to win.

Difficulty targets and spawn settings currently defined in the supplied
scripts:

  Difficulty     Spawn interval   Maximum active monsters   Target score
  ------------ ---------------- ------------------------- --------------
  Easy              3.5 seconds                         5            400
  Medium            2.5 seconds                         6           600
  Hard              1.5 seconds                         8           1000

