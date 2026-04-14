# Moving Together

A 3D multiplayer cooperative game developed in Unity. This project is a study-focused game where players, represented as bears, are tethered together and must navigate a level to reach a goal.

## Main Components

This project is built with Unity and utilizes several key packages and technologies:

*   **Engine:** Unity 6000.4.1f1
*   **Rendering:** Universal Render Pipeline (URP)
*   **Networking:** Unity Netcode for GameObjects.
*   **Input:** Unity's modern Input System package.
*   **Camera:** Cinemachine.
*   **Core Gameplay:** Custom C# scripts ( in `Assets/Scripts`) manage player movement (`PlayerMovement.cs`), the tether mechanic (`TeamTetherManager.cs`), game state (`GameHandler.cs`), and data logging for study purposes (`DataLogger.cs`).
*   Some examples of collected logs can be observed in the `BearStudyLogs` folder.
*   **Art Assets:** The game uses custom 3D models that were realised in Blender.

## Requirements

*   **Unity Hub**
*   **Unity Editor Version:** `6000.4.1f1`
*   **Operating System:** Windows or macOS

## How to Run the Project

**!!!** In the `builds`/`builds.app` files there are already some previously created builds that can be run to test the game:
*   **For Windows**: Download the whole content of the `builds` folder as a `.zip`, extract, and run the `.exe` file.
*   **For macOS**: Download `builds.app` and then run it.


### In the Unity Editor

1.  Ensure you have the correct version of the Unity Editor installed (`6000.4.1f1`).
2.  Clone or download this repository to your local machine.
3.  Open Unity Hub, click **"Open"**, and navigate to the root folder of this project (`MovingTogether`).
4.  Once the project is open, load the start scene located in `Assets/Scenes/`.
5.  Press the **Play** button in the editor.
6.  Use the on-screen UI to start a session:
    *   One player must start as **Host**.
    *   The other player(s) can then join as **Client**.

### Building a Standalone Executable

You can create a standalone build to run the game without the Unity Editor.

**On Windows:**
1.  Open the project in the Unity Editor.
2.  Go to **File > Build Settings...**.
3.  Ensure the **Platform** is set to **Windows, Mac, Linux**.
4.  Set the **Target Platform** to **Windows**.
5.  Click **"Build"** and choose a location to save the executable file.
6.  Run the generated `.exe` file. One player starts as Host, and the other joins as a Client.

**On macOS:**
1.  Open the project in the Unity Editor.
2.  Go to **File > Build Settings...**.
3.  Ensure the **Platform** is set to **Windows, Mac, Linux**.
4.  Set the **Target Platform** to **macOS**.
5.  Click **"Build"** and choose a location to save the application.
6.  Run the generated `.app` file. One player starts as Host, and the other joins as a Client.
