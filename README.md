# Endless Runner

My first Unity game: a simple 3-lane endless runner I built to learn the fundamentals of game development. The character runs forward automatically, and you avoid obstacles by switching lanes, jumping or crouching. The farther you go, the higher your score.

![Gameplay](https://github.com/user-attachments/assets/77257b76-0303-4318-b762-3f45ddffa25b)

## Screenshots

| Start | Running |
|---|---|
| ![Start](https://github.com/user-attachments/assets/7f5b3188-3ec2-4a4c-ab3d-260de6ee79e7) | ![Running](https://github.com/user-attachments/assets/77257b76-0303-4318-b762-3f45ddffa25b) |

| Jumping over an obstacle | Crouching under an obstacle |
|---|---|
| ![Jump](https://github.com/user-attachments/assets/c4b46c0c-b086-4248-90d4-3a6113ce87f3) | ![Crouch](https://github.com/user-attachments/assets/206499c0-3a2d-4abd-9a98-53e3957b126e) |

| Game Over |
|---|
| ![Game Over](https://github.com/user-attachments/assets/bafe3bb2-7a47-439f-9266-1dbe881dc29f) |

## Controls

| Key | Action |
|---|---|
| `A` / `←` | Move to the left lane |
| `D` / `→` | Move to the right lane |
| `Space` | Jump |
| `S` / `↓` | Crouch (slide under low obstacles) |

Gamepad is supported too (left stick to change lanes, south button to jump).

## Features

- **3-lane movement:** the character slides smoothly between lanes (lerp).
- **Jumping and crouching:** jumping uses a Rigidbody, with extra gravity for a snappier fall; crouching is a short scale animation.
- **Endless road:** when the player enters the trigger at the end of a road segment, a new one is spawned and the old one is destroyed.
- **Random obstacles:** each road segment activates a random number of lanes, each with a random obstacle variant (wall, jump over, slide under).
- **Score:** increases with the distance travelled.
- **Game over screen:** hitting an obstacle pauses the game and shows *Restart* and *Quit* buttons.

## Project Structure

```
Assets/
├── Scripts/
│   ├── PlayerController.cs   # Lane switching, jumping, crouching, collisions
│   ├── RoadSpawner.cs        # Spawns road segments one after another
│   ├── ObstacleManager.cs    # Randomly enables obstacles on a road segment
│   ├── ScoreManager.cs       # Distance-based score
│   └── UIManager.cs          # Game over panel, restart and quit
├── Prefabs/                  # Empty road and obstacle road segments
├── Materials/
└── Scenes/SampleScene.unity  # The game scene
```

## Getting Started

1. Install **Unity 6000.3.6f1** (Unity 6.3) via Unity Hub.
2. Clone the repository:
   ```bash
   git clone https://github.com/RedSilentStorm/EndlessRunner.git
   ```
3. In Unity Hub, choose **Add → Add project from disk** and open the folder.
4. Open `Assets/Scenes/SampleScene.unity` and press **Play**.

## Built With

- Unity 6.3, Universal Render Pipeline (URP)
- Input System package (movement and jumping)
- TextMesh Pro (UI text)

## What I Learned

- Physics-based jumping with a Rigidbody and custom gravity
- Building repeating level pieces with prefabs
- The difference between trigger and collision events
- Timed animations with coroutines
- Handling input with the new Input System
- A simple Canvas UI (score and game over screen)
