# HORROR HOUSE 3D
Prototype project materials for a Unity 3D survival-horror game.

## Project status
This repository contains the Game Design Document and starter C# scripts. It is **not yet a completed or tested Unity build**. The scripts must be imported into a Unity desktop project, connected in the Inspector, tested, and built before claiming that the game is finished.

## Game concept
The player is trapped in an abandoned house and must collect 3 keys to unlock the exit while avoiding a pursuing ghost.

- Genre: 3D Survival Horror
- Target platform: Windows PC
- Camera: First Person
- Controls: WASD to move, mouse to look, F to toggle flashlight, Esc to release cursor
- Win: collect all 3 keys and enter the exit trigger
- Lose: get caught by the enemy

## Scripts
- `PlayerController.cs` — first-person movement using CharacterController
- `MouseLook.cs` — mouse camera and horizontal player rotation
- `FlashlightToggle.cs` — F key flashlight toggle
- `GameManager.cs` — key count and win/game-over panels
- `KeyPickup.cs` — collect key objects
- `EnemyChase.cs` — simple proximity-based enemy pursuit
- `ExitDoor.cs` — exit requires all keys

## Unity setup (desktop editor required)
1. Create a 3D Unity project.
2. Create a Player capsule, add `CharacterController`, tag it `Player`.
3. Add a Camera as a child of Player. Attach `PlayerController` to Player and `MouseLook` to Camera. Assign Camera to `cameraTransform` if desired, and Player to `playerBody`.
4. Add a Spot Light as a child of Camera. Attach `FlashlightToggle` to Player and assign the Light.
5. Create a GameManager object and attach `GameManager`. Create UI Text for key count and panels for Win/Game Over; assign them in Inspector. Set `totalKeys` to 3.
6. Create 3 key objects with Collider set to Is Trigger; attach `KeyPickup`.
7. Create an enemy object and attach `EnemyChase`; assign the Player transform.
8. Create an exit object with a trigger Collider; attach `ExitDoor`.
9. Build a simple house from cubes, walls, floor, doors, and dim lights. Test all interactions.
10. For a real submission, add screenshots from the running Unity Editor/game and a genuine Windows build.

## Important
These scripts use Unity's legacy Input Manager (`Input.GetAxis`). In Unity projects configured for the new Input System only, enable **Both** under Active Input Handling or adapt the input code. UI uses `UnityEngine.UI.Text`; add a Canvas and legacy UI Text elements.
