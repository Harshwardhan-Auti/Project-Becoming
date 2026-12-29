# Project Becoming

![Unity](https://img.shields.io/badge/Unity-6.3-black?style=for-the-badge&logo=unity)
![C#](https://img.shields.io/badge/C%23-Programming-512BD4?style=for-the-badge)
![URP](https://img.shields.io/badge/Rendering-URP-blue?style=for-the-badge)
![Status](https://img.shields.io/badge/Status-In%20Development-orange?style=for-the-badge)

**Project Becoming** is a third-person action game prototype developed in Unity, focused on responsive character movement, physics-based gameplay, animation-driven combat, and player–environment interaction.

The project serves as an evolving foundation for exploring gameplay programming, combat mechanics, and character controller architecture.

---

## Gameplay Showcase

### Character Movement
<img width="800" height="432" alt="Movements" src="https://github.com/user-attachments/assets/b9c1a141-67f7-495f-88c9-5184e2e445ac" />


### Melee Combat
<img width="800" height="450" alt="MeleeAttack" src="https://github.com/user-attachments/assets/be8ab06d-c927-45ac-bb92-d7db40648b08" />


## Features

### Character Movement
- Rigidbody-based character controller.
- Camera-relative directional movement.
- Smooth character rotation towards movement direction.
- Walking and sprinting mechanics.
- Momentum preservation during jumps.
- Sprint-to-stop animation transitions.

### Jump Mechanics
- Physics-based jumping using impulse forces.
- **Coyote Time** — Allows jumping shortly after leaving a platform.
- **Jump Buffering** — Registers jump inputs shortly before landing.
- Ground detection and airborne state management.

### Third-Person Camera
- Custom third-person camera system.
- Independent camera and character rotation.
- Mouse-controlled horizontal and vertical rotation.
- Configurable camera offset and sensitivity.
- Vertical rotation constraints.

### Melee Combat
- Animation-driven melee attacks.
- Physics-based hit detection using `Physics.OverlapSphere`.
- Layer-based enemy filtering.
- Multiple-target damage detection.
- Prevention of duplicate damage during a single attack.
- Movement and jump restrictions during attacks.
- Attack range visualization using Gizmos.

### Enemy System
- Health and damage management.
- Death state handling.
- Layer-based separation of defeated enemies.
- Animation-triggered death and destruction logic.

### Animation System
- Animator Controller and Blend Trees.
- Idle, walking, and running transitions.
- Jump and landing transitions.
- Sprint termination animations.
- Animation Events for combat synchronization.
- Smoothed animation parameters.

---

## Controls

| Action | Input |
|--------|-------|
| Movement | W A S D |
| Camera Rotation | Mouse |
| Sprint | Left Shift |
| Jump | Space |
| Melee Attack | Left Mouse Button |

---

## Technical Overview

| Technology | Implementation |
|------------|----------------|
| Game Engine | Unity 6 (6000.3.0f1) |
| Programming Language | C# |
| Rendering Pipeline | Universal Render Pipeline (URP) |
| Input Handling | Unity Input System |
| Movement | Rigidbody Physics |
| Animation | Mecanim, Blend Trees & Animation Events |
| Combat Detection | Physics.OverlapSphere |
| Version Control | Git & Git LFS |

---

## System Architecture

The gameplay functionality is divided into individual components, allowing movement, camera behaviour, combat, and enemy management to be developed independently.

| Script | Responsibility |
|--------|----------------|
| [PlayerController.cs](Assets/Scripts/PlayerController.cs) | Character movement, rotation, sprinting, jumping, ground detection and animation management. |
| [CameraBehaviour.cs](Assets/Scripts/CameraBehaviour.cs) | Third-person camera positioning, rotation and mouse input. |
| [MeleeCombat.cs](Assets/Scripts/MeleeCombat.cs) | Attack execution, hit detection, damage distribution and attack state management. |
| [Enemy.cs](Assets/Scripts/Enemy.cs) | Enemy health, damage processing, death and destruction. |

---

## Gameplay Implementation

### Responsive Jumping

The character controller implements two timing-based mechanics to improve movement responsiveness.

| Mechanic | Duration | Purpose |
|----------|----------|---------|
| Coyote Time | 0.2 seconds | Allows jumping shortly after leaving the ground. |
| Jump Buffer | 0.2 seconds | Stores jump input shortly before landing. |
| Sprint Stop Window | 0.08 seconds | Handles closely timed movement and sprint releases. |

### Animation-Driven Combat

The melee combat system synchronizes damage detection with character animations through Unity Animation Events.

```mermaid
flowchart TD
    A[Attack Input] --> B{Already Attacking?}
    B -- Yes --> C[Ignore Input]
    B -- No --> D[Begin Attack]
    D --> E[Play Attack Animation]
    E --> F[Animation Event - DealDamage]
    F --> G[OverlapSphere Detection]
    G --> H{Valid Enemy?}
    H -- Yes --> I{Already Hit?}
    I -- No --> J[Apply Damage]
    I -- Yes --> K[Skip Duplicate Hit]
    H -- No --> L[Continue Animation]
    J --> L
    K --> L
    L --> M[End Attack]
    M --> N[Restore Movement]
