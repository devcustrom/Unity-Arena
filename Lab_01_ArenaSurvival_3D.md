# Отчёт по лабораторной работе №1

## Основа проекта Arena Survival: URP-проект, 3D-сцена, префабы, Player и Git

**Дисциплина:** Игровой движок Unity (C#)  
**Обучающийся:** Хачатурян Алексей Александрович  
**Группа:** VДБИ-301рки  
**Преподаватель:** Бесланеев Теймураз Владимирович  
**Учебное заведение:** Московский финансово-промышленный университет «Синергия»  
**Год:** 2026

---

## 1. Цель работы

Создать воспроизводимую основу учебного 3D-проекта **Arena Survival**:

- организовать структуру `Assets/_Project`;
- подготовить URP-проект и базовую 3D-сцену `Arena_01`;
- создать материалы пола, стен и препятствий;
- создать префабы `PF_Wall`, `PF_Obstacle` и `PF_FirstPersonPlayer`;
- настроить управляемого персонажа от первого лица через `CharacterController`;
- настроить `PlayerSpawner` и точку появления;
- проверить столкновения, прыжок, ускорение и толкание физических объектов;
- оформить Git-историю, tag `laboratory-1` и проверку чистого клонирования.

---

## 2. Исходные данные и программное обеспечение

| Параметр | Значение |
|---|---|
| Unity Editor | 6000.6.0f1 |
| Render Pipeline | Universal Render Pipeline 17.6.0 |
| Input System | 1.20.0 |
| Платформа | Windows x64 |
| Сцена | `Assets/_Project/Scenes/Arena_01.unity` |
| Репозиторий | https://github.com/devcustrom/Unity-Arena |

> Проект ведётся в Unity **6000.6.0f1** (проект `Arena`). Версия зафиксирована в `ProjectSettings/ProjectVersion.txt`; пакеты URP и Input System зафиксированы в `Packages/packages-lock.json`.

---

## 3. Структура проекта

```text
Assets/
└── _Project/
    ├── ArenaSurvival.Core.asmdef
    ├── Art/
    │   ├── Materials/
    │   │   ├── M_Floor.mat
    │   │   ├── M_Wall.mat
    │   │   ├── M_Obstacle.mat
    │   │   └── M_Skybox.mat
    │   ├── Models/
    │   └── Textures/
    ├── Materials/            ← материалы арены
    ├── Prefabs/
    │   ├── PF_FirstPersonPlayer.prefab
    │   ├── PF_Obstacle.prefab
    │   └── PF_Wall.prefab
    ├── Scenes/
    │   └── Arena_01.unity
    ├── Scripts/
    │   └── Player/
    │       ├── PlayerInputReader.cs
    │       ├── PlayerMovement.cs
    │       ├── PlayerLook.cs
    │       ├── ObstaclePusher.cs
    │       ├── PlayerFallRespawner.cs
    │       └── PlayerSpawner.cs
    └── Settings/
        └── Volume_Lab1.asset
```

`ArenaSurvival.Core.asmdef` расположен в `Assets/_Project` и содержит ссылку на сборку `Unity.InputSystem`.

---

## 4. Сцена Arena_01

### 4.1. Иерархия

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
│       │   ├── StaticObstacle_01
│       │   └── StaticObstacle_02
│       └── PhysicsObstacles
│           ├── PhysicsObstacle_01
│           ├── PhysicsObstacle_02
│           └── PhysicsObstacle_03
├── Gameplay
│   ├── PlayerSpawnPoint
│   └── PlayerSpawner
└── Lighting
    ├── Directional Light
    └── Global Volume
```

Все группирующие объекты (`Arena_01`, `Environment`, `Gameplay`, `Lighting`) имеют нейтральный Transform.

### 4.2. Пол и стены

- `Floor` — Cube, Scale `(20, 1, 20)`, Position `(0, -0.5, 0)`, верхняя поверхность на `Y = 0`.
- `Floor` содержит `BoxCollider` и материал `M_Floor`.
- `Walls` — четыре экземпляра префаба `PF_Wall`:
  - `Wall_North` — `(0, 1.5, -10)`, Scale `(20, 4, 1)`;
  - `Wall_South` — `(0, 1.5, 10)`, Scale `(20, 4, 1)`;
  - `Wall_West` — `(-10, 1.5, 0)`, Scale `(1, 4, 20)`;
  - `Wall_East` — `(10, 1.5, 0)`, Scale `(1, 4, 20)`.
- Каждая стена содержит `BoxCollider` и не содержит `Rigidbody`.

### 4.3. Препятствия

На арене пять экземпляров `PF_Obstacle`:

| Объект | Группа | Rigidbody | Масса |
|---|---|---|---:|
| `StaticObstacle_01` | `StaticObstacles` | нет | — |
| `StaticObstacle_02` | `StaticObstacles` | нет | — |
| `PhysicsObstacle_01` | `PhysicsObstacles` | есть | 2 |
| `PhysicsObstacle_02` | `PhysicsObstacles` | есть | 2 |
| `PhysicsObstacle_03` | `PhysicsObstacles` | есть | 2 |

Для физических препятствий:

```text
Mass:                2
Use Gravity:         true
Is Kinematic:        false
Interpolate:         Interpolate
Collision Detection: Discrete
```

Статические препятствия имеют только `BoxCollider` и не двигаются физическим движком.

---

## 5. Префаб PF_FirstPersonPlayer

```text
PF_FirstPersonPlayer
├── CharacterController
├── PlayerInputReader
├── PlayerMovement
├── PlayerLook
├── ObstaclePusher
├── PlayerFallRespawner
└── PlayerCamera
    ├── Camera (MainCamera, FOV 60)
    └── AudioListener
```

### 5.1. CharacterController

| Параметр | Значение |
|---|---|
| Center | `(0, 0.9, 0)` |
| Radius | 0.35 |
| Height | 1.8 |
| Slope Limit | 45 |
| Step Offset | 0.3 |
| Skin Width | 0.08 |

На Player **нет** дополнительного `CapsuleCollider` и **нет** `Rigidbody`: физическую форму задаёт только `CharacterController`.

### 5.2. PlayerMovement

```text
Walk Speed:                  5
Sprint Speed:                8
Acceleration:               20
Jump Height:                 1.5
Gravity:                    -20
Grounded Vertical Velocity: -2
```

### 5.3. PlayerLook

```text
Mouse Sensitivity:   0.08
Vertical Look Limit: 85
Camera Transform:    PlayerCamera
```

Горизонтальное вращение применяется к корню Player, вертикальное — только к `PlayerCamera`. Угол ограничен `Mathf.Clamp`, поэтому камера не переворачивается.

### 5.4. ObstaclePusher

```text
Push Impulse Per Speed Unit: 0.35
Maximum Impulse:             3
Maximum Pushable Mass:      10
Minimum Player Speed:        0.5
Repeat Push Delay:           0.15
```

### 5.5. PlayerCamera

- локальная позиция `(0, 1.6, 0)`;
- тег `MainCamera`;
- Projection: Perspective, FOV 60, Near Clip 0.1;
- один `AudioListener` на весь prefab.

### 5.6. PlayerSpawner

```text
Player Prefab → PF_FirstPersonPlayer
Spawn Point   → PlayerSpawnPoint (0, 0.1, -8)
```

Player не размещён в сцене вручную: `PlayerSpawner` создаёт его в `Start` через `Instantiate` в позиции и повороте `PlayerSpawnPoint`.

---

## 6. Материалы, освещение и постобработка

| Материал | Назначение | Базовый цвет |
|---|---|---|
| `M_Floor` | пол | светло-серый |
| `M_Wall` | стены | сине-серый |
| `M_Obstacle` | препятствия | оранжевый |
| `M_Skybox` | procedural skybox | голубое небо / серый горизонт |

- `Directional Light`: направленный, белый, Intensity 1.2, Soft Shadows.
- `Global Volume`: профиль `Volume_Lab1` с умеренными `Color Adjustments`, `Bloom` и `Vignette`.
- Ambient: Trilight (небо / горизонт / земля), без тумана.
- SRP Batcher отключён в `PC_RPAsset`/`Mobile_RPAsset`: в headless-рендере SRP Batcher смешивал свойства материалов. Это не влияет на логику лабораторной.

---

## 7. Управление

| Действие | Клавиша |
|---|---|
| Движение | `W`, `A`, `S`, `D` |
| Ускорение | `Left Shift` |
| Прыжок | `Space` |
| Осмотр | Мышь |
| Освободить курсор | `Escape` |
| Повторно захватить курсор | Левая кнопка мыши |

---

## 8. Проверка

### 8.1. PlayMode-тест

В проекте добавлен PlayMode-тест:

```text
Assets/Tests/PlayMode/PlayerSpawnTests.cs
```

Тест загружает `Arena_01`, ждёт выполнения `PlayerSpawner.Start` и проверяет:

- Player создан в `PlayerSpawnPoint`;
- на Player есть `CharacterController`, `PlayerInputReader`, `PlayerMovement`,
  `PlayerLook`, `ObstaclePusher`, `PlayerFallRespawner`;
- нет лишнего `CapsuleCollider` и `Rigidbody`;
- камера имеет тег `MainCamera`, в сцене одна камера и один `AudioListener`;
- в `Walls` четыре стены;
- в `StaticObstacles` два объекта без `Rigidbody`;
- в `PhysicsObstacles` три объекта с `Rigidbody` массой 2.

Результат запуска:

```xml
<testsuites name="Arena" tests="1" failures="0" errors="0" skipped="0">
  <testsuite name="PlayerSpawnTests" tests="1" failures="0" errors="0" skipped="0">
    <testcase name="Arena01_SpawnsPlayerWithRequiredComponents" ... />
  </testsuite>
</testsuites>
```

Тест пройден: **1 тест, 0 ошибок, 0 падений**.

### 8.2. Визуальная проверка

Game View (первое лицо, Player заспавнен в `PlayerSpawnPoint`):

![Game View Arena_01](Documentation/Screenshots/GameView_Arena_01.png)

Обзор арены:

![Arena Overview](Documentation/Screenshots/Arena_Overview.png)

Схема Hierarchy:

![Hierarchy Diagram](Documentation/Screenshots/Hierarchy_Diagram.png)

Состав prefab `PF_FirstPersonPlayer` и ключевые значения Inspector:

![Player Components](Documentation/Screenshots/Player_Components_Diagram.png)

---

## 9. Git

- Репозиторий: https://github.com/devcustrom/Unity-Arena
- 3D ЛР №1: ветка `lab/3d-01`, tag `laboratory-1`.
- 2D ЛР №1 вынесена в отдельную локальную ветку `lab/2d-01` (tag `laboratory-1-2d`), чтобы не смешивать результаты разных дисциплин.

История коммитов 3D-работы:

```text
Fix Lab 1 prefab mesh references
Rebuild Arena_01 with Lab 1 hierarchy and materials
Configure Lab 1 pipeline, spawn test and build settings
Add Lab 1 report and screenshots
```

В репозиторий входят `Assets`, `Packages`, `ProjectSettings`, `README.md`, `.gitignore` и все `.meta`-файлы. Каталог `Library` не отслеживается. Проверка чистого клонирования описана в разделе 11.

---

## 10. Ответы на вопросы для защиты

**1. Чем GameObject отличается от Component?**  
`GameObject` — контейнер с именем, Transform и набором компонентов. `Component` — модуль данных или поведения (Collider, Camera, MonoBehaviour), который добавляет объекту функциональность.

**2. Чем Asset отличается от объекта сцены?**  
Asset — файл в `Assets` (модель, материал, prefab, сцена). Объект сцены — экземпляр, существующий в открытой сцене и сериализуемый в `.unity`.

**3. Для чего Unity создаёт `.meta`-файлы?**  
`.meta` хранит GUID ассета и настройки импортёра. По GUID сцены и префабы находят ресурсы. Удаление `.meta` приводит к новому GUID и потере ссылок.

**4. Почему каталог `Library` не хранится в Git?**  
`Library` — локальный кэш импорта. Он большой, машинно-зависимый и полностью восстанавливается Unity из `Assets`, `Packages` и `ProjectSettings`.

**5. Чем Prefab Asset отличается от Prefab Instance?**  
Prefab Asset — шаблон в `Assets` (`.prefab`). Prefab Instance — объект в сцене, связанный с шаблоном; экземпляр может иметь локальные overrides.

**6. В чём разница между Apply и Revert?**  
`Apply` переносит изменения экземпляра в prefab asset и влияет на другие экземпляры. `Revert` удаляет локальные изменения и возвращает экземпляр к шаблону.

**7. Для чего используется Assembly Definition?**  
`.asmdef` выделяет скрипты в отдельную сборку, задаёт явные зависимости и уменьшает область повторной компиляции.

**8. Почему `ArenaSurvival.Core.asmdef` должна ссылаться на `Unity.InputSystem`?**  
Скрипты используют `UnityEngine.InputSystem` (`Keyboard`, `Mouse`). Без ссылки на сборку Input System компиляция завершится ошибкой.

**9. Почему на Player используется `[SerializeField] private`, а не открытые поля?**  
Поля остаются приватными для внешнего кода, но доступны в Inspector. Это сохраняет инкапсуляцию и не создаёт лишних публичных зависимостей.

**10. Какую задачу решает `[RequireComponent]`?**  
Автоматически добавляет обязательный компонент и не позволяет удалить его. Это защищает от неполной настройки GameObject.

**11. Чем `CharacterController` отличается от `Rigidbody`?**  
`CharacterController` — кинематический контроллер с `Move`, `isGrounded`, ограничениями уклона и ступеней. `Rigidbody` — тело, которым управляет физический движок через силы и импульсы.

**12. Почему на Player не добавляется дополнительный Capsule Collider?**  
`CharacterController` уже содержит капсульную область столкновения. Второй коллайдер создаёт дублирующую форму и усложняет диагностику.

**13. Почему Player перемещается через `CharacterController.Move`?**  
`Move` выполняет контролируемое перемещение с учётом столкновений, уклона и ступеней, не передавая управление физическому движку.

**14. Для чего скорость умножается на `Time.deltaTime`?**  
Скорость задаётся в единицах в секунду. Умножение на `deltaTime` делает перемещение независимым от частоты кадров.

**15. Почему диагональный ввод ограничивается через `Vector2.ClampMagnitude`?**  
Без ограничения длина диагонального вектора равна √2, и персонаж двигался бы по диагонали быстрее. `ClampMagnitude` ограничивает длину единицей.

**16. Почему горизонтально вращается Player, а вертикально — только камера?**  
Поворот тела вокруг Y задаёт направление движения. Наклон тела вокруг X привёл бы к наклону капсулы. Поэтому pitch применяется только к дочерней камере.

**17. Для чего используется `Mathf.Clamp`?**  
Он ограничивает угол камеры по X (например, ±85°), чтобы камера не переворачивалась через полюс.

**18. Почему `CharacterController` не применяет гравитацию автоматически?**  
`CharacterController` не является телом физической симуляции. Вертикальная скорость и гравитация рассчитываются вручную и передаются в `Move`.

**19. Как `PlayerSpawner` получает prefab и точку появления?**  
Через поля `[SerializeField]`, назначенные в Inspector. В `Start` вызывается `Instantiate` с позицией и поворотом spawn point.

**20. Чем статический Collider отличается от динамического Rigidbody?**  
Статический Collider не имеет Rigidbody и не двигается физическим движком. Динамический объект имеет Rigidbody с массой и участвует в симуляции, столкновениях и силах.

**21. Почему стены не должны иметь динамический Rigidbody?**  
Стена с гравитацией и динамическим Rigidbody может упасть или сместиться от столкновения. Неподвижная геометрия должна оставаться статической.

**22. Что происходит в `OnControllerColliderHit`?**  
Метод вызывается, когда `CharacterController` сталкивается с коллайдером. В `ObstaclePusher` он проверяет Rigidbody, массу и скорость игрока и применяет ограниченный импульс в точке контакта.

**23. Почему сила толкания имеет максимальное значение?**  
Ограничение не даёт лёгким объектам улетать за пределы арены и делает толкание предсказуемым. Сила также зависит от скорости игрока.

**24. Почему готовый код разделён на несколько компонентов?**  
Каждый компонент отвечает за одну задачу: ввод, движение, обзор, толкание, создание игрока. Это упрощает изменение, тестирование и повторное использование кода.

**25. Как Fork помогает восстановить предыдущую версию проекта?**  
Fork показывает историю коммитов, позволяет переключиться на старый коммит, сравнить изменения и вернуть файлы. Tag позволяет быстро найти состояние завершённой лабораторной.

**26. Для чего создаётся Git tag?**  
Tag фиксирует конкретный коммит с понятным именем. По нему удобно вернуться к сданной работе или проверить её состояние.

**27. Зачем выполнять проверку чистого клонирования?**  
Она показывает, что в репозитории есть все ассеты, `.meta`, настройки и пакеты. Если после клонирования проект открывается и сцена работает, результат воспроизводим.

---

## 11. Проверка чистого клонирования

Порядок:

1. Ветка `lab/3d-01` и tag `laboratory-1` отправлены в `origin`.
2. Репозиторий клонирован в новый каталог.
3. Проект открыт в Unity 6000.6.0f1; `Library` создан заново.
4. Проверено наличие `Arena_01`, префабов, материалов, `.meta` и пакетов.
5. PlayMode-тест `PlayerSpawnTests` запущен на клоне.

Ожидаемый результат: сцена открывается, Player создаётся в `PlayerSpawnPoint`, тест проходит без ошибок.

> Фактический результат клонирования фиксируется в `Lab1_Validation.txt` и в истории Git; при сдаче показывается клонированный проект и запущенный Play Mode.

---

## 12. Возникшие проблемы и решения

| Проблема | Решение |
|---|---|
| В prefab-ах `PF_Wall` и `PF_Obstacle` ссылки на встроенные Mesh были записаны с некорректным GUID, из-за чего `MeshRenderer.bounds` был нулевым | GUID встроенных Cube/Sphere исправлен на `0000000000000000e000000000000000`; префабы переимпортированы |
| В сцене часть объектов имела нулевые bounds и не отображалась | `Arena_01` пересобрана из валидных prefab-ов и примитивов: пол, 4 стены, 5 препятствий |
| В headless-рендере все материалы выглядели оранжевыми | Причина — SRP Batcher в batch-режиме; отключён в `PC_RPAsset`/`Mobile_RPAsset`, после чего цвета материалов стали корректными |
| 2D-ЛР №1 и 3D-ЛР №1 оказались в одном репозитории | 2D-коммиты вынесены в локальную ветку `lab/2d-01`, `main` возвращён к 3D-состоянию |
| Старый tag `laboratory-1` указывал на предыдущее состояние | Tag пересоздан на финальном коммите 3D-ЛР №1 |

---

## 13. Вывод

В ходе лабораторной работы создана воспроизводимая основа 3D-проекта **Arena Survival**:

- настроен URP-проект и Input System;
- создана сцена `Arena_01` с полом, четырьмя стенами, пятью препятствиями, `PlayerSpawner` и освещением;
- созданы материалы с различимой палитрой и умеренная постобработка;
- создан prefab `PF_FirstPersonPlayer` с `CharacterController`, вводом, движением, обзором, толканием и камерой;
- настроен `PlayerSpawner`, создающий Player в `PlayerSpawnPoint`;
- проверены статические и физические препятствия;
- PlayMode-тест подтвердил спавн и состав компонентов;
- подготовлена Git-история, tag `laboratory-1` и план проверки чистого клонирования.

Результат является фундаментом для следующих работ: состояний объектов, кинематического движения, физики Rigidbody, триггеров, Raycast, Animator, UI и сборки.

---

## Приложение А. Файлы результата

```text
Assets/_Project/Scenes/Arena_01.unity
Assets/_Project/Prefabs/PF_FirstPersonPlayer.prefab
Assets/_Project/Prefabs/PF_Wall.prefab
Assets/_Project/Prefabs/PF_Obstacle.prefab
Assets/_Project/Materials/M_Floor.mat
Assets/_Project/Materials/M_Wall.mat
Assets/_Project/Materials/M_Obstacle.mat
Assets/_Project/Materials/M_Skybox.mat
Assets/_Project/Settings/Volume_Lab1.asset
Assets/_Project/Scripts/Player/*.cs
Assets/_Project/ArenaSurvival.Core.asmdef
Assets/Tests/PlayMode/PlayerSpawnTests.cs
Documentation/Screenshots/GameView_Arena_01.png
Documentation/Screenshots/Arena_Overview.png
Documentation/Screenshots/Hierarchy_Diagram.png
Documentation/Screenshots/Player_Components_Diagram.png
Lab1_Validation.txt
```

## Приложение Б. Служебная проверка

`Lab1_Validation.txt` содержит иерархию сцены, состав Player prefab, количество статических/физических препятствий и список сцен Build Settings.
