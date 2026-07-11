# Maze Hunter

Maze Hunter is a 2D maze-based shooter game developed using **C#** and **Windows Forms**. Players navigate a maze, avoid enemy attacks, collect healing items, and reach the exit while managing limited lives and ammunition through fast-paced gameplay.

This project demonstrates the implementation of **Object-Oriented Programming (OOP) concepts using C#** and is organized into separate layers to keep the code modular and maintainable.

> **Maze Hunter: Where mind and action meets!**

---

## Overview

Maze Hunter combines maze navigation with action-based gameplay. The player explores a 20 × 19 tile maze, defeats enemies, collects healing items, and survives enemy attacks while searching for the exit.

The project applies core Object-Oriented Programming concepts including encapsulation, abstraction, inheritance, polymorphism, and interfaces.

---

## Gameplay

* Animated splash screen with loading bar
* Main menu with Start Game and Exit options
* 20 × 19 maze with walls and obstacles
* Three enemy patrols with independent movement and attacks
* Two healing items placed throughout the maze
* Five player lives
* Fullscreen support

### Win Condition

Reach the exit tile while staying alive.

### Lose Condition

Lose all five lives.

---

## Controls

* **W** – Move Up
* **A** – Move Left
* **S** – Move Down
* **D** – Move Right
* **Space** – Shoot
* **F11** – Toggle Fullscreen

The HUD displays the player's remaining lives, score, and control hints during gameplay.

---

## Game Elements

* **Player** — Controlled using WASD and shoots using Spacebar. Starts with 5 lives.
* **Enemies** — Three enemies that patrol horizontally and attack the player.
* **Maze & Walls** — A 20 × 19 grid layout containing obstacles.
* **Healing Items** — Restore player health and increase score.
* **Bullets** — Projectiles fired by both player and enemies.
* **Exit Tile** — The destination required to complete the level.
* **Game Screens** — Includes splash screen, main menu, and gameplay screen.

---

## Scoring System

* Defeating an enemy: **+50 points**
* Collecting a healing item: **+10 points**

The highest score is automatically saved in:

``` 
highscore.txt
```

---

## Technologies Used

* **Language:** C#
* **Framework:** Windows Forms
* **Data Storage:** Local File I/O (`highscore.txt`)
* **IDE:** Microsoft Visual Studio

---

## Project Structure

The project is organized into separate layers to maintain clean code organization:

``` 
MazeHunter
│
├── README.md
├── .gitignore
├── MazeHunter.slnx
│
└── MazeHunter/
    │
    ├── UI/
    ├── Models/
    ├── BL/
    ├── DL/
    ├── Utilities/
    │
    ├── Program.cs
    └── MazeHunter.csproj
```

---

## OOP Concepts Demonstrated

This project demonstrates the following Object-Oriented Programming concepts:

* Encapsulation
* Abstraction
* Inheritance
* Polymorphism
* Interfaces

---

## Getting Started

### Requirements

* Microsoft Visual Studio

### Setup

1. Clone the repository.

``` 
git clone https://github.com/Mr-Shaheer-Khan/MazeHunter.git
```

2. Open the solution file in Microsoft Visual Studio.

3. Build and run the project.

No database or additional setup is required. The game automatically reads and writes high score data using `highscore.txt`.

---

## Future Improvements

Possible enhancements include:

* Multiple game levels
* Different enemy types
* Sound effects and background music
* Additional weapons and power-ups 
* Improved animations

---

## License

This project is created for educational and learning purposes.
