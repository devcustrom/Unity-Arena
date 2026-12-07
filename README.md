# Arena Survival — 3D

Учебный проект по дисциплине «Игровой движок Unity (C#)».
Лабораторная работа №1: основа URP-проекта, сцена арены, управляемый персонаж от первого лица и Git-репозиторий.

## Environment

- Unity Editor: 6000.6.0f1
- Render Pipeline: Universal Render Pipeline
- Input: Input System
- Target Platform: Windows x64
- Сцена: `Assets/_Project/Scenes/Arena_01.unity`

## Структура проекта

```text
Assets/
└── _Project/
    ├── ArenaSurvival.Core.asmdef
    ├── Art/
    │   ├── Materials/       ← M_Floor, M_Wall, M_Obstacle, M_Skybox
    │   ├── Models/
    │   └── Textures/
    ├── Materials/           ← материалы арены
    ├── Prefabs/
    │   ├── PF_FirstPersonPlayer.prefab
    │   ├── PF_Obstacle.prefab
    │   └── PF_Wall.prefab
    ├── Scenes/
    │   └── Arena_01.unity
    ├── Scripts/
    │   └── Player/          ← PlayerInputReader, PlayerMovement, PlayerLook,
    │                           ObstaclePusher, PlayerFallRespawner, PlayerSpawner
    └── Settings/            ← Volume_Lab1.asset
```

## Сцена Arena_01

```text
Arena_01
├── Environment
│   ├── Floor
│   ├── Walls
│   │   ├── Wall_North
│   │   ├── Wall_South
│   │   ├── Wall_West
│   │   └── Wall_East
│   └── Obstacles
│       ├── StaticObstacles
│       └── PhysicsObstacles
├── Gameplay
│   ├── PlayerSpawnPoint
│   └── PlayerSpawner
└── Lighting
    ├── Directional Light
    └── Global Volume
```

- `PF_FirstPersonPlayer` содержит `CharacterController`, `PlayerInputReader`,
  `PlayerMovement`, `PlayerLook`, `ObstaclePusher`, `PlayerFallRespawner`
  и дочерний `PlayerCamera` с `Camera` и `AudioListener`.
- В сцене нет экземпляра Player: `PlayerSpawner` создаёт его в `PlayerSpawnPoint`.
- На арене 5 препятствий: 2 статических и 3 физических (`Rigidbody`, масса 2).

## Управление

- `W`, `A`, `S`, `D` — движение
- `Left Shift` — ускорение
- `Space` — прыжок
- Мышь — осмотр
- `Escape` — освободить курсор
- Левая кнопка мыши — повторно захватить курсор

## Проверка

PlayMode-тест `Assets/Tests/PlayMode/PlayerSpawnTests.cs` проверяет спавн Player,
состав компонентов, камеру, стены и препятствия.

## Автор

Хачатурян Алексей Александрович, группа VДБИ-301рки.

## Git

Репозиторий: https://github.com/devcustrom/Unity-Arena

- 3D ЛР №1 — ветка `lab/3d-01`, tag `laboratory-1`.
- 2D ЛР №1 сохранена отдельно в локальной ветке `lab/2d-01` (tag `laboratory-1-2d`).
