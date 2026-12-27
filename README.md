# The Raftaar

Guide Raftaar through a 3D obstacle course in Unity. Weave between blocks, time your moves past spinning barriers, and dodge falling objects. The goal is to reach the end of the path with as few hits as possible.

## Gameplay

- **Move** with WASD or the arrow keys.
- **Dodge the volleys.** Each trap fires six projectiles at the spot where you triggered it. Keep moving to leave them behind.
- **Track your hits.** The on-screen counter records collisions. Blocks turn red when you hit them.

## Screenshots

![Raftaar at the start of the course](<img width="1920" height="1080" alt="image" src="https://github.com/user-attachments/assets/1045a55d-6f25-412d-a4c1-e4b407cbaad4" />
)

![Projectiles in flight and the on-screen hit counter](<img width="1920" height="1080" alt="image" src="https://github.com/user-attachments/assets/604553dd-d910-4102-ac2c-fbc3901afcb4" />
)

![Raftaar rounding the bend after hitting a spinning barrier, with one hit on the counter](<img width="1920" height="1080" alt="image" src="https://github.com/user-attachments/assets/912c30b4-0241-495a-a862-2ac9d7086825" />
)

## Run locally

1. Install **Unity 6.3 (6000.3.30f1)** through Unity Hub.
2. Clone the repository.

   ```sh
   git clone https://github.com/SaurabhHasabe/The-Raftaar.git
   ```

3. In Unity Hub, add the cloned `The-Raftaar` folder and open it. Wait for Unity to import the assets and packages.
4. Open `Assets/Scenes/SampleScene.unity` and press **Play**.

## Behind the game

The gameplay scripts are written in C# and live in [Assets/Scripts](Assets/Scripts). The project uses the Universal Render Pipeline for rendering, Cinemachine for the camera, and TextMesh Pro for the hit counter.
