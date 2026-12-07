# Clay Shooting — 2D-проект «Стрельба по тарелкам»

Учебный проект по дисциплине «Игровой движок Unity (C#)».
Лабораторная работа №1 — основа 2D-проекта: сцена, спрайты, камера и префабы.

## Environment

- Unity Editor: 6000.6.0f1
- Render Pipeline: Universal Render Pipeline (2D Renderer)
- Input: Input System
- 2D: Sprite Editor (`com.unity.2d.sprite`)
- Target Platform: Windows x64

## Структура проекта

```text
Assets/
└── _Project/
    ├── Art/Sprites/       ← T_Background, T_Player, T_Plate_Normal, T_Plate_Bonus, T_ShootPoint
    ├── Animations/        ← Анимации
    ├── Audio/             ← Звуки
    ├── Prefabs/
    │   ├── Characters/    ← PF_Player
    │   └── Gameplay/      ← PF_Plate_Normal, PF_Plate_Bonus
    ├── Scenes/            ← Level_01
    ├── Scripts/           ← C# скрипты
    ├── Settings/          ← Настройки рендера
    └── UI/                ← Элементы интерфейса
```

## Сцена Level_01

```text
Level_01
├── Environment
│   └── Background
├── Gameplay
│   ├── Player
│   │   └── ShootPoint
│   └── SpawnPoints
│       ├── SpawnPoint_Left
│       └── SpawnPoint_Right
└── Cameras
    └── Main Camera
```

- Камера: Orthographic, Size = 5, Game View 16:9.
- Sorting Layers: Background → Gameplay → Effects → Foreground.
- Все спрайты импортированы как Sprite (2D and UI), Sprite Mode = Single, Pixels Per Unit = 100.

## Управление

В лабораторной работе №1 игровая логика ещё не добавляется.
Управление персонажем и стрельба появятся в следующих лабораторных работах.

## Автор

Хачатурян Алексей Александрович, группа VДБИ-301рки.

## Git

Репозиторий: https://github.com/devcustrom/Unity-Arena
