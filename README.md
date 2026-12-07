# Arena Survival — 3D

Учебный проект по дисциплине «Игровой движок Unity (C#)».
Текущая лабораторная работа №2: Terrain, визуальный маршрут, модульные префабы и окружение.

## Environment

- Unity Editor: 6000.6.0f1
- Render Pipeline: Universal Render Pipeline
- Input: Input System
- Target Platform: Windows x64
- Сцена: `Assets/_Project/Scenes/Arena_01.unity`

## Сцена Arena_01

```text
Arena_01
├── Environment
│   ├── Terrain_Main
│   ├── Arena
│   ├── Paths
│   ├── ModularStructures
│   ├── Props
│   └── Decorations
├── Gameplay
│   ├── PlayerSpawnPoint
│   └── PlayerSpawner
└── Lighting
    ├── Directional Light
    └── Global Volume
```

## ЛР №2 — что реализовано

- Terrain `200 × 25 × 200` с TerrainCollider и высотами.
- Terrain Layers: `TL_Grass`, `TL_Dirt`, `TL_Rock`, `TL_Path` (Base Color + Normal Map, Tile Size).
- Безопасная стартовая зона с PlayerSpawnPoint, лагерем и Props.
- Визуальный маршрут от старта к арене: покраска Path-слоем, заборы и указатели.
- Арена с воротами: пол, стены, статические и физические препятствия.
- Модульные префабы и Prefab Variant `PF_Modular_Wall_Damaged`.
- Props: ящики, бочки, камни; Decorations: деревья, кусты, камни.
- `PlayerFallRespawner` возвращает Player в PlayerSpawnPoint при падении.
- PlayMode-тесты: спавн, Terrain, маршрут, коллайдеры, ворота и fall respawn.

## Структура проекта

```text
Assets/
└── _Project/
    ├── ArenaSurvival.Core.asmdef
    ├── Art/
    │   ├── Materials/       ← M_Floor, M_Wall, M_Obstacle, M_Stone, M_Wood, M_Leaf, M_Metal, M_Rock_Prop, M_Skybox
    │   └── Textures/Terrain ← текстуры Grass/Dirt/Rock/Path
    ├── Documentation/
    │   └── ASSET_SOURCES.md
    ├── Prefabs/
    │   ├── PF_FirstPersonPlayer.prefab
    │   ├── PF_Wall.prefab
    │   ├── PF_Obstacle.prefab
    │   └── Environment/
    │       ├── Modular/     ← PF_Modular_Wall, ..._Damaged, Tower, Arch, Bridge
    │       ├── Props/       ← PF_Crate, PF_Barrel
    │       ├── Decorations/ ← PF_Tree, PF_Bush, PF_Rock
    │       └── Paths/       ← PF_Fence, PF_Waystone
    ├── Scenes/
    │   └── Arena_01.unity
    ├── Scripts/ (Player-компоненты)
    └── Settings/
        └── Terrain/         ← TD_Arena_Lab2.asset, TL_Grass, TL_Dirt, TL_Rock, TL_Path
```

## Управление

- `W`, `A`, `S`, `D` — движение
- `Left Shift` — ускорение
- `Space` — прыжок
- Мышь — осмотр
- `Escape` — освободить курсор
- Левая кнопка мыши — повторно захватить курсор

## Тесты

`Assets/Tests/PlayMode/PlayerSpawnTests.cs` проверяет спавн Player, Terrain, слои,
маршрут, ворота, крупные коллайдеры и возврат после падения.

## Автор

Хачатурян Алексей Александрович, группа VДБИ-301рки.

## Git

Репозиторий: https://github.com/devcustrom/Unity-Arena

- 3D ЛР №1 — ветка `lab/3d-01`, tag `laboratory-1`.
- 3D ЛР №2 — ветка `lab/3d-02-environment`, tag `laboratory-2`.
- 2D ЛР №1 — локальная ветка `lab/2d-01`, tag `laboratory-1-2d`.
