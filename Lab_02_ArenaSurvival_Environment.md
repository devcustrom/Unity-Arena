# Отчёт по лабораторной работе №2

## Создание игрового окружения: Terrain, маршрут, ассеты и модульные префабы

**Дисциплина:** Игровой движок Unity (C#)  
**Обучающийся:** Хачатурян Алексей Александрович  
**Группа:** VДБИ-301рки  
**Преподаватель:** Бесланеев Теймураз Владимирович  
**Учебное заведение:** Московский финансово-промышленный университет «Синергия»  
**Год:** 2026

---

## 1. Цель работы

Создать проходимое игровое окружение для проекта **Arena Survival**:

- Terrain и Terrain Data;
- безопасную стартовую зону;
- визуальный маршрут от старта к арене;
- Terrain Layers Grass, Dirt, Rock, Path с Base Color, Normal Map и Tile Size;
- модульные префабы, Prefab Variant и коллайдеры крупных объектов;
- Props и Decorations;
- возврат Player в точку появления при падении;
- проверить маршрут Player и чистое клонирование проекта.

---

## 2. Исходные данные и программное обеспечение

| Параметр | Значение |
|---|---|
| Unity Editor | 6000.6.0f1 |
| Render Pipeline | Universal Render Pipeline 17.6.0 |
| Input System | 1.20.0 |
| Платформа | Windows x64 |
| Сцена | `Assets/_Project/Scenes/Arena_01.unity` |
| Ветка | `lab/3d-02-environment` |
| Tag | `laboratory-2` |
| Репозиторий | https://github.com/devcustrom/Unity-Arena |

Работа выполнена на основе результата ЛР №1 (ветка `lab/3d-01`, tag `laboratory-1`).

---

## 3. Итоговая структура сцены

```text
Arena_01
├── Environment
│   ├── Terrain_Main
│   ├── Arena
│   │   ├── Floor
│   │   ├── Walls
│   │   └── Obstacles
│   │       ├── StaticObstacles
│   │       └── PhysicsObstacles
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

Все группирующие объекты имеют нейтральный Transform.

### 3.1. Terrain

| Параметр | Значение |
|---|---|
| TerrainData | `Assets/_Project/Settings/Terrain/TD_Arena_Lab2.asset` |
| Размер | `200 × 25 × 200` |
| Heightmap Resolution | 513 |
| Alphamap Resolution | 512 |
| Base Map Resolution | 1024 |
| TerrainCollider | создаётся автоматически |
| Позиция | `(-100, 0, -100)` |

Высоты сгенерированы процедурно: холмы по Perlin-шуму, плоская стартовая зона на высоте 2, плоская зона арены на высоте 4 и сглаженный коридор маршрута между ними.

### 3.2. Terrain Layers

| Layer | Текстуры | Tile Size | Назначение |
|---|---|---:|---|
| `TL_Grass` | PBR Ground `Dirt_16` Diffuse + Normal | 5 × 5 | основа покрытия |
| `TL_Dirt` | PBR Ground `Dirt_20` Diffuse + Normal | 3 × 3 | обочины дороги и стартовая зона |
| `TL_Rock` | Yughues `T_YFRM_04` Diffuse + Normal + Specular | 5 × 5 | склоны и каменистые участки |
| `TL_Path` | PBS `Brick10` Diffuse + Normal | 3 × 3 | визуальная дорога к арене |

Base Color и Normal Map назначены через TerrainLayer; Tile Size и Normal Scale настроены в ассетах слоёв. Для Path слой немного подсвечен через `Diffuse Remap`, чтобы маршрут читался на общем фоне.

### 3.3. Безопасная стартовая зона

- `PlayerSpawnPoint` расположен в точке `(0, 2.1, -80)`, на плоской площадке.
- Вокруг старта размещены заборы, ящики, бочки, указатель и `Campfire` с точечным светом.
- Стартовая зона не пересекается с крупными коллайдерами и соединена с дорогой.
- Player появляется выше Terrain и не проваливается.

### 3.4. Маршрут к арене

Маршрут задан полилинией по XZ:

```text
(0, -80) → (-14, -58) → (10, -32) → (-8, -5) → (6, 24) → (0, 50)
```

- Коридор дороги сглажен по высоте от 2 до 4 и окрашен слоем `TL_Path`.
- По сторонам установлены 18 секций `PF_Fence` и 3 указателя `PF_Waystone`.
- Перепад высоты вдоль маршрута плавный; уклон не превышает лимит `CharacterController` (45°).
- Маршрут заканчивается у ворот арены в точке `(0, 4, 50)`.

### 3.5. Арена и ворота

Арена из ЛР №1 перенесена в группу `Arena` и поднята на высоту Terrain `Y = 4`.

- Пол `20 × 1 × 20`.
- Стена со стороны подхода разделена на два сегмента `Wall_North_Left` и `Wall_North_Right`; между ними оставлен проход.
- В проходе установлен `PF_Modular_Arch` — ворота с двумя стойками и балкой.
- Остальные три стены и пять препятствий сохранены.
- Проход ворот проверяется PlayMode-тестом через `Physics.CheckCapsule`.

### 3.6. Модульные префабы

| Префаб | Коллайдер | Назначение |
|---|---|---|
| `PF_Modular_Wall` | BoxCollider `4 × 3 × 0.5` | модульная стена |
| `PF_Modular_Wall_Damaged` | Prefab Variant, BoxCollider | повреждённая стена |
| `PF_Modular_Arch` | 2 стойки + балка | ворота арены |
| `PF_Modular_Tower` | BoxCollider `3 × 7 × 3` | башня у арены |
| `PF_Modular_Bridge` | BoxCollider настила | декоративный мост |
| `PF_Fence` | BoxCollider `0.3 × 1.2 × 4` | забор вдоль дороги |
| `PF_Waystone` | BoxCollider | указатель маршрута |

`PF_Modular_Wall_Damaged` создан как **Prefab Variant** от `PF_Modular_Wall`: изменены масштаб, поворот и материал, базовая структура префаба сохранена. Тип ассета проверен: `Variant`.

### 3.7. Props и Decorations

**Props:** 5 ящиков `PF_Crate`, 3 бочки `PF_Barrel`, указатель и `Campfire`. Часть ящиков и бочек имеет `Rigidbody` и реагирует на толкание.

**Decorations:** 12 крупных деревьев `PF_Tree`, 10 кустов `PF_Bush`, 8 камней `PF_Rock`.

- Крупные деревья и камни имеют `CapsuleCollider`/`SphereCollider`.
- Кусты и мелкая растительность коллайдеров не имеют — это снижает стоимость физики.
- Модели и префабы созданы из примитивов Unity; pivot корней расположен в основании, масштаб — 1.

### 3.8. PlayerFallRespawner

`PlayerFallRespawner` добавлен на `PF_FirstPersonPlayer`.

- `fallThreshold = -10`.
- `PlayerSpawner` после `Instantiate` передаёт компоненту ссылку на `PlayerSpawnPoint`.
- При падении ниже порога Player возвращается в точку появления, а `CharacterController` перезапускается для сброса скорости.
- PlayMode-тест перемещает Player на `Y = -20` и проверяет возврат к `PlayerSpawnPoint`.

---

## 4. Использованные ассеты и лицензии

Подробный список: [ASSET_SOURCES.md](Assets/_Project/Documentation/ASSET_SOURCES.md).

| Ассет | Источник | Использование |
|---|---|---|
| PBR Ground Materials #1 [Dirt & Grass] | Unity Asset Store | текстуры Grass/Dirt |
| PBS Materials Variety Pack | Unity Asset Store | текстура Path (Brick10) |
| Yughues Free Rock Materials | Unity Asset Store | текстуры Rock (T_YFRM_04) |
| Unity Built-in / URP | Unity Technologies | примитивы, URP Lit, Terrain, Skybox |

Сторонние текстуры используются внутри учебной сцены; исходные архивы пакетов в репозиторий не добавлялись. Для растительности и модульных объектов использованы собственные префабы из примитивов — это позволило не включать в публичный репозиторий тяжёлые сторонние пакеты и HDRP-зависимости.

---

## 5. Проверка

### 5.1. PlayMode-тесты

В `Assets/Tests/PlayMode/PlayerSpawnTests.cs` два теста:

1. **Arena01_SpawnsPlayerWithRequiredComponents** — Player создаётся в `PlayerSpawnPoint`, содержит `CharacterController`, `PlayerInputReader`, `PlayerMovement`, `PlayerLook`, `ObstaclePusher`, `PlayerFallRespawner`, камеру `MainCamera`, один `AudioListener`; проверяются стены и препятствия.
2. **Arena01_HasTerrainRouteAndFallRespawner** — Terrain `200 × 25 × 200`, четыре Terrain Layer, точки маршрута опираются на коллайдеры с уклоном ≤ 45°, проход ворот свободен, крупные объекты имеют Collider, `PlayerFallRespawner` возвращает Player.

Результат:

```xml
<testsuites name="Arena" tests="2" failures="0" errors="0" skipped="0">
  <testcase name="Arena01_HasTerrainRouteAndFallRespawner" ... />
  <testcase name="Arena01_SpawnsPlayerWithRequiredComponents" ... />
</testsuites>
```

**2 теста, 0 ошибок, 0 падений.**

### 5.2. Визуальная проверка

Game View: вид от Player в стартовой зоне на маршрут и арену:

![Game View Arena_02](Documentation/Screenshots/GameView_Arena_02.png)

Обзор Terrain, дороги и арены:

![Terrain Overview](Documentation/Screenshots/Terrain_Overview.png)

Ворота арены и модульная арка:

![Arena Gate](Documentation/Screenshots/Arena_Gate.png)

Схема Hierarchy:

![Hierarchy Lab2](Documentation/Screenshots/Hierarchy_Diagram_Lab2.png)

Схема Terrain Layers:

![Terrain Layers](Documentation/Screenshots/Terrain_Layers_Diagram.png)

Схема модульных префабов и Prefab Variant:

![Modular Prefabs](Documentation/Screenshots/Modular_Prefabs_Diagram.png)

---

## 6. Сравнительная таблица

| Элемент | Назначение | Типичные ошибки |
|---|---|---|
| **Terrain GameObject** | Контейнер Terrain: ссылка на TerrainData, настройки рендера и коллайдера | TerrainData не назначен; Terrain перемещён без учёта world-space высот; несколько Terrain с разными настройками |
| **Terrain Data** | Хранит высоты, alphamap, слои, деревья и детали | Не закоммичен в Git; потерян `.meta`; изменён размер после покраски; неверный heightmap resolution |
| **Terrain Layer** | Настройка покрытия: diffuse/normal, tile size, metallic/smoothness | Слой есть, текстуры потеряны; неверный порядок слоёв; Tile Size не согласован между слоями |
| **Terrain Collider** | Физическая поверхность Terrain для Player и объектов | Отключён; Terrain перемещён, а коллайдер остался; объекты стоят ниже поверхности |
| **Base Color** | Основной цвет/альбедо текстуры | Цвет задан только в Material, а не в TerrainLayer; текстура в Gamma/Linear не согласована |
| **Normal Map** | Рельеф поверхности без геометрии | Текстура помечена как Normal Map, но не включена в TerrainLayer; слишком большой Normal Scale |
| **Tile Size** | Масштаб повторения текстуры на Terrain | Настроен только в Scene View; разные Tile Size у слоёв; слишком мелкий/крупный рисунок |
| **Pivot** | Точка отсчёта модели/префаба | Pivot в центре вместо основания; объект «висит» или утопает в Terrain; pivot не исправлен prefab-обёрткой |
| **Scale Factor** | Масштаб импортированной модели | Модель в сантиметрах вместо метров; масштаб задан на дочернем объекте, а не на корне; коллайдер не совпадает |
| **Mesh Collider** | Точная физическая форма сложной модели | Non-convex MeshCollider на динамическом Rigidbody; слишком дорогой коллайдер для мелкой травы; Collider не совпадает с визуалом |

---

## 7. Ответы на вопросы

**Почему Terrain Data необходимо хранить в Git?**  
TerrainData содержит высоты, alphamap, ссылки на слои и размещение деревьев. Без него Terrain восстановится только как пустая поверхность. Это исходный ассет проекта, а не кэш; он должен коммититься вместе с `.meta`.

**Чем Terrain Layer отличается от Material?**  
Terrain Layer — ассет покрытия Terrain: diffuse/normal текстуры, Tile Size, metallic/smoothness. Material — шейдер и свойства для MeshRenderer. Terrain использует массив Terrain Layers, а не обычный Material.

**Почему Tile Size нельзя настраивать только в Scene View?**  
Tile Size хранится в TerrainLayer и влияет на все Terrain, использующие слой. Настройка «на глаз» в Scene View не сохраняется как свойство ассета и не воспроизводится после клонирования.

**Почему мелкой траве часто не нужен Collider?**  
Тысячи мелких коллайдеров дороги для физики и не нужны для геймплея. Достаточно TerrainCollider; крупные деревья и камни получают отдельные коллайдеры.

**Когда нужно использовать Prefab Variant?**  
Когда объект сохраняет структуру базового префаба, но отличается параметрами: материалом, масштабом, состоянием. Variant наследует изменения базы и не дублирует всю иерархию.

**Как Asset Store ассеты влияют на открытый Git-репозиторий?**  
Они добавляют большие бинарные файлы, требуют LFS и могут иметь лицензию, запрещающую распространение исходников. Нужно указывать источник и лицензию в `ASSET_SOURCES.md`, не коммитить лишние пакеты и проверять права на публикацию.

---

## 8. Контрольное задание

**Ситуация:** после чистого клонирования Terrain сохранил форму, но поверхности стали серыми, а дорога исчезла.

Вероятные причины:

1. **Не закоммичены Terrain Layers или их `.meta`.** TerrainData ссылается на слои по GUID; без ассетов или мета-файлов ссылки становятся `Missing`, Terrain рисуется серым.
2. **Не закоммичены текстуры слоёв или их `.meta`.** Слои есть, но diffuse/normal текстуры потеряны; Terrain использует серый fallback.
3. **Не выполнен `git lfs pull`.** В репозитории лежат LFS-указатели вместо TGA/PNG; Unity импортирует пустые текстуры.
4. **Другая версия Unity/URP или отсутствует URP-пакет.** Terrain shader не загружается, покрытие отображается некорректно.
5. **Изменился порядок слоёв или alphamap.** Дорога была на слое Path, но после переимпорта/переназначения слоёв канал alphamap указывает на другой слой.
6. **TerrainData не полностью сохранён.** Alphamap или ссылки на слои не попали в коммит; форма (heightmap) сохранилась, покрытие — нет.

Порядок диагностики:

1. `git ls-files "*.terrainlayer" "*.meta"` — проверить наличие слоёв и мета-файлов.
2. Проверить `git lfs ls-files` и выполнить `git lfs pull`.
3. Открыть Terrain в Inspector → Terrain Layers: убедиться, что все четыре слоя на месте и текстуры назначены.
4. Сравнить GUID из `TerrainData.m_TerrainLayers` с GUID в `.meta` слоёв.
5. Проверить Console на `Missing`/`Shader`/`GUID` ошибки.
6. Переимпортировать Terrain Layers/текстуры, при необходимости переназначить слои и перекрасить alphamap.
7. Убедиться, что `ProjectSettings/ProjectVersion.txt` и `Packages/manifest.json` соответствуют курсу.

---

## 9. Возникшие проблемы и решения

| Проблема | Решение |
|---|---|
| В проекте не было готового Terrain-окружения | Terrain, высоты, alphamap и маршрут созданы процедурно; использованы учебные текстуры Terrain Layers |
| Стандартные Terrain Tree Prototypes не принимали prefab с дочерними мешами | Terrain-деревья убраны; деревья и кусты размещены как объекты `Decorations` с корректными коллайдерами |
| Дорога плохо читалась на общем фоне | Увеличена ширина Path-слоя, подсветлен Diffuse Remap, добавлены заборы и указатели |
| Сначала использовался тяжёлый сторонний vegetation-пакет | Пакет не включён в репозиторий; растительность сделана из собственных примитивов, чтобы не тянуть HDRP-зависимости и лишние лицензии |
| Ворота арены были закрыты сплошной стеной | Стена разделена на два сегмента, установлена модульная арка; проход проверяется тестом |
| `PlayerFallRespawner` не знал точку появления | `PlayerSpawner` передаёт ссылку после `Instantiate`; добавлен fallback-поиск `PlayerSpawnPoint` |
| 2D- и 3D-работы смешивались в одной ветке | 2D-ЛР вынесена в локальную ветку `lab/2d-01`; 3D-ЛР №2 — в `lab/3d-02-environment` |

---

## 10. Git

- Ветка: `lab/3d-02-environment`.
- Tag: `laboratory-2`.
- База: `lab/3d-01` / `laboratory-1`.
- Репозиторий: https://github.com/devcustrom/Unity-Arena

История коммитов:

```text
Add Lab 2 terrain textures and Terrain Layers
Add Lab 2 environment and modular prefabs
Build Lab 2 terrain, route and arena environment
Add Lab 2 fall respawner and PlayMode tests
Add Lab 2 report and screenshots
```

`Assets`, `Packages`, `ProjectSettings`, `.meta`, TerrainData и Terrain Layers входят в Git; `Library` не отслеживается. Проверка чистого клонирования выполняется на ветке `lab/3d-02-environment`.

---

## 11. Вывод

В ходе лабораторной работы создано проходимое игровое окружение:

- Terrain `200 × 25 × 200` с TerrainCollider;
- четыре Terrain Layer с diffuse/normal текстурами и Tile Size;
- безопасная стартовая зона и визуальный маршрут к арене;
- арена с воротами, статическими и физическими препятствиями;
- модульные префабы, Prefab Variant и коллайдеры крупных объектов;
- Props и Decorations с разумным распределением коллайдеров;
- `PlayerFallRespawner`, возвращающий Player в точку появления;
- PlayMode-тесты маршрута, ворот и fall respawn.

Результат готов к следующей лабораторной работе: состояния объектов, кинематическое движение, физика Rigidbody и взаимодействия.

---

## Приложение А. Файлы результата

```text
Assets/_Project/Scenes/Arena_01.unity
Assets/_Project/Settings/Terrain/TD_Arena_Lab2.asset
Assets/_Project/Settings/Terrain/TL_Grass.terrainlayer
Assets/_Project/Settings/Terrain/TL_Dirt.terrainlayer
Assets/_Project/Settings/Terrain/TL_Rock.terrainlayer
Assets/_Project/Settings/Terrain/TL_Path.terrainlayer
Assets/_Project/Art/Textures/Terrain/
Assets/_Project/Prefabs/Environment/Modular/
Assets/_Project/Prefabs/Environment/Props/
Assets/_Project/Prefabs/Environment/Decorations/
Assets/_Project/Prefabs/Environment/Paths/
Assets/_Project/Documentation/ASSET_SOURCES.md
Assets/_Project/PlayerFallRespawner.cs
Assets/_Project/PlayerSpawner.cs
Assets/Tests/PlayMode/PlayerSpawnTests.cs
Documentation/Screenshots/GameView_Arena_02.png
Documentation/Screenshots/Terrain_Overview.png
Documentation/Screenshots/Arena_Gate.png
Documentation/Screenshots/Hierarchy_Diagram_Lab2.png
Documentation/Screenshots/Terrain_Layers_Diagram.png
Documentation/Screenshots/Modular_Prefabs_Diagram.png
Lab2_Validation.txt
```

## Приложение Б. Служебная проверка

`Lab2_Validation.txt` содержит иерархию сцены, размер Terrain, разрешения heightmap/alphamap, список Terrain Layers с Tile Size, позицию старта, тип Prefab Variant и проверку коллайдеров крупных объектов.
