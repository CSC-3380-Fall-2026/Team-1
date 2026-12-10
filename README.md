# ChronoShot : Team 1
# Members
Project Manager: Seth (sethfields903)\
Communications Lead: Daniel (dmelen3)\
Git Master: Tega (isometrc)\
Design Lead: Johnnie (Jjammer)\
Quality Assurance Tester: Elijah (Efghd)

# About Our Software

ChronoShot is a fast-paced, 2D arcade-style golf game designed for PC and mobile players. Players can hit the golf ball while it is still in mid-air, activating a time-dilation effect that allows them to adjust the ball's angle, power, and trajectory. Players must use this mechanic to navigate obstacles and complete each hole with as few strokes and as little time as possible. The game features three difficulty-based maps, with each map containing three holes for a total of nine holes. Players will encounter different hazards such as barriers, wind zones, moving obstacles, and combined hazards on the more difficult maps. ChronoShot also supports local multiplayer, allowing at least two players to take turns and compete based on their strokes and complete times. The game will be developed using Unity and C#, with SQL used to manage game data.

## Game Features
- Singleplayer and Multiplayer: Players can play individually, host a LAN game, or join an existing LAN game to compete against other players.
- Scoring System: Player scores are calculated based on the amount of time spent completing the course and the number of strokes taken on each hole. Players are encouraged to complete each hole as quickly as possible while minimizing their stroke count.
- Leaderboard: Upon completing a course, players can choose to record and submit their scores to the leaderboard.
- Multiple Courses: ChronoShot features three courses, each containing three unique holes, for a total of nine playable holes.
- Beginner Course: Introduces players to the fundamental gameplay mechanics and basic obstacles.
- Intermediate Course: Introduces more challenging obstacles and requires greater precision, timing, and strategic decision-making.
- Extreme Course: Provides the highest level of difficulty through complex map designs, challenging obstacles, and combinations of different hazards.
- Obstacles and Hazards: Throughout each course, players will encounter brick walls, wind zones, bouncy platforms, moving platforms, rotating obstacles, ramps, and various environmental hazards.
- Time-Dilation Mechanic: Players can temporarily slow down time to strategically aim and launch their golf balls, providing greater control when navigating difficult obstacles.

## How to Play

1. Create Player Profiles

- From the main menu, select Manage Player Profiles.
- Create at least two player profiles by entering two names. These can be your name and a friend's name.
- A minimum of two player profiles must be created before the game will allow you to continue.
- Players can add or delete existing profiles through the Manage Player Profiles menu.

2. Select a Game Mode

- Return to the main menu and select one of the following game modes:
- Singleplayer: Play independently and challenge yourself to achieve the best possible score.
- Host LAN Game: Create a multiplayer session that other players on the local network can join.
- Join LAN Game: Connect to an existing multiplayer session hosted by another player on the local network.

3. Select a Course

- When setting up a game, choose from one of the three available courses: Beginner Course, Intermediate Course and Extreme Course
- Each course displays a description, preview images of all three holes, the course difficulty, and the maximum number of supported players. 
- Use this information to select a course that best matches your preferred difficulty level.

4. Add Players and Start the Game

- Click Add Player to select and add your player profile to the game.
- Add any additional participating players as applicable.
- Once the players are ready, click Start Game to begin playing.

5. Launch and Control the Golf Ball

- Click and hold the golf ball to aim your shot.
- Drag the mouse to adjust the direction and strength of the shot.
- Utilize the time-dilation mechanic to temporarily slow down time and strategically aim the ball.
- Release the mouse button to launch the ball.
- Navigate through the obstacles and hazards while attempting to reach the goal with as few strokes as possible.

6. Complete the Course

- Successfully navigate the golf ball to the goal on each hole to progress through the course.
- Complete all three holes to finish the selected course.
- Your performance is evaluated based on your completion time and stroke count.

7. Review and Submit Your Scores

- After completing the course, players can review their performance and scores for each hole. Players have the option to submit their scores to the leaderboard or return to the lobby or main menu.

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
  - From Unity Hub, install editor version 6.000.3.24f1 LTS.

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
> [!IMPORTANT]
> The game files take a while to build and the process happens silently (no output to terminal). Check the build.log in the working directory to see when it's done (look for "Exiting batchmode successfully now!" at the end). 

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
