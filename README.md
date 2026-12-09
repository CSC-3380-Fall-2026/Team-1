# ChronoShot : Team 1
# Members
Project Manager: Seth (sethfields903)\
Communications Lead: Daniel (dmelen3)\
Git Master: Tega (isometrc)\
Design Lead: [Eli] ([])\
Quality Assurance Tester: ___ (___)

# About Our Software

ChronoShot is a fast-paced, 2D arcade-style golf game designed for PC and mobile players. Players can hit the golf ball while it is still in mid-air, activating a time-dilation effect that allows them to adjust the ball's angle, power, and trajectory. Players must use this mechanic to navigate obstacles and complete each hole with as few strokes and as little time as possible. The game features three difficulty-based maps, with each map containing three holes for a total of nine holes. Players will encounter different hazards such as barriers, wind zones, moving obstacles, and combined hazards on the more difficult maps. ChronoShot also supports local multiplayer, allowing at least two players to take turns and compete based on their strokes and complete times. The game will be developed using Unity and C#, with SQL used to manage game data.

## Platforms Tested on
- MacOS
- Android
- iOS
- Linux
- Windows
# Important Links
Kanban Board: [GitHub Projects](https://github.com/orgs/CSC-3380-Fall-2026/projects/12/views/1) \
Designs: [link]\
Styles Guide(s): [C#](https://google.github.io/styleguide/csharp-style.html), [SQL](https://www.sqlstyle.guide/)\
A [web server](https://github.com/isometrc/ChronoShot-WebServer.git) is needed to provide an api for the game client to communicate with the leaderboard.

# How to Run Dev and Test Environment and Build an Executable

## Dependencies
- Git
- Unity Editor v6000.3.24f1

### Downloading Dependencies
- Git
  - [Download Git.](https://git-scm.com/install/)
  - Install Git.
- Unity
  - Download [Unity Hub.](https://unity.com/download)
  - From Unity Hub, install editor version 6.000.3 LTS.

## Opening the Project in the Editor
1. Clone the repository to a preferred location.
  ```sh
  git clone https://github.com/CSC-3380-Fall-2026/Team-1.git
  ```
2. Open Unity Hub.
3. Click on the 'Add' dropdown and select 'Add project from disk.'
4. Open the cloned repository.
5. Click on the project in Unity Hub to open it in the Unity Editor.

## Building the Project as an Executable
### 1. Clone the repository to a preferred location
  ```sh
  git clone https://github.com/CSC-3380-Fall-2026/Team-1.git
  ```

### 2. Make a folder where the game's executable will be stored.
  ```sh
  mkdir ChronoShot
  ```

### 3. Build the project using the headless Unity Editor.

Run the following commands from the directory containing the Team-1 and ChronoShot folders, not from inside the Team-1 folder. Replace the Unity Editor path with the actual installation path on your computer.

  #### Windows
  ```bat
  "Path\To\Unity\Editor\Unity.exe" -quit -batchmode -buildWindows64Player "%cd%\ChronoShot\ChronoShot.exe" -projectPath "%cd%\Team-1" -logfile "%cd%\build.log"
  ```
  #### MacOS
  ```sh
  "/Path/To/Unity/Editor/Unity" -quit -batchmode -buildOSXUniversalPlayer "$(pwd)/ChronoShot/ChronoShot.app" -projectPath "$(pwd)/Team-1" -logfile "$(pwd)/build.log"
  ```
  #### Linux
  ```sh
  "/Path/To/Unity/Editor/Unity" -quit -batchmode -buildLinux64Player "$(pwd)/ChronoShot/ChronoShot" -projectPath "$(pwd)/Team-1" -logfile "$(pwd)/build.log"
  ```

### 4. Run the ChronoShot application in the ChronoShot folder.