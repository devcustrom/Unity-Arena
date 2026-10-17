# Arena Survival

2D-игра на Unity: «Стрельба по тарелкам»

## Описание

Учебный проект по созданию 2D-игры на Unity. Игрок стреляет по летящим тарелкам.

## Структура проекта

```
Assets/
└── _Project/
    ├── Art/Sprites/       ← Спрайты (Player, Plate_Normal, Plate_Bonus, Background, ShootPoint)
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

## Требования

- Unity 6000.6.0f1 (LTS)
- Universal 2D template

## Управление

- WASD / Стрелки — движение
- Мышь — прицеливание
- ЛКМ — стрельба
