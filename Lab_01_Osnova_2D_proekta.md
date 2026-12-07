# Отчёт по лабораторной работе №1

## Создание основы 2D-проекта: сцена, спрайты, камера и префабы

**Дисциплина:** Игровой движок Unity (C#)  
**Обучающийся:** Хачатурян Алексей Александрович  
**Группа:** VДБИ-301рки  
**Преподаватель:** Бесланеев Теймураз Владимирович  
**Учебное заведение:** Московский финансово-промышленный университет «Синергия»  
**Год:** 2026

---

## 1. Цель работы

Создать воспроизводимую основу учебного 2D-проекта «Стрельба по тарелкам»:

- настроить Unity-проект с URP и 2D Renderer;
- подготовить структуру каталогов `Assets/_Project`;
- импортировать и настроить пять спрайтов;
- собрать сцену `Level_01` с фоновым изображением, игроком и точками появления;
- настроить ортографическую камеру с форматом 16:9;
- создать Sorting Layers и обязательные префабы;
- проверить работу через Play Mode и оформить Git-историю.

---

## 2. Исходные данные и программное обеспечение

| Параметр | Значение |
|---|---|
| Unity Editor | 6000.6.0f1 |
| Render Pipeline | Universal Render Pipeline 17.6.0 |
| Renderer | 2D Renderer (`Renderer2D.asset`) |
| Input System | 1.20.0 |
| 2D Sprite | 1.0.0 |
| Платформа | Windows x64 |
| Сцена | `Assets/_Project/Scenes/Level_01.unity` |
| Репозиторий | https://github.com/devcustrom/Unity-Arena |

Проект открывается в указанной версии Unity без обновления пакетов.
Для работы со спрайтами установлен пакет `com.unity.2d.sprite`, поэтому в Inspector доступен Sprite Editor.

---

## 3. Результат работы

### 3.1. Структура проекта

```text
Assets/
└── _Project/
    ├── Art/
    │   └── Sprites/
    │       ├── T_Background.png
    │       ├── T_Player.png
    │       ├── T_Plate_Normal.png
    │       ├── T_Plate_Bonus.png
    │       └── T_ShootPoint.png
    ├── Animations/
    ├── Audio/
    ├── Prefabs/
    │   ├── Characters/
    │   │   └── PF_Player.prefab
    │   └── Gameplay/
    │       ├── PF_Plate_Normal.prefab
    │       └── PF_Plate_Bonus.prefab
    ├── Scenes/
    │   └── Level_01.unity
    ├── Scripts/
    ├── Settings/
    └── UI/
```

В проекте также сохранены материалы предыдущей 3D-лаборатории (`Arena_01`, `PF_FirstPersonPlayer` и связанные ассеты). Они не используются в `Level_01` и не включены в Build Settings. Основная сцена текущей работы — только `Level_01`.

### 3.2. Сцена Level_01

Иерархия сцены:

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

- `Level_01` — корневой объект с нейтральным Transform `(0, 0, 0)`.
- `Environment` и `Gameplay` — группы с нейтральным Transform, не меняющие масштаб дочерних объектов.
- `Background` — `SpriteRenderer` со спрайтом `T_Background`, Sorting Layer `Background`, Order in Layer `-100`.
- `Player` — экземпляр префаба `PF_Player`, позиция `(0, -3.6, 0)`.
- `SpawnPoint_Left` — `(-6.5, 3.2, 0)`, `SpawnPoint_Right` — `(6.5, 3.2, 0)`.
- `Main Camera` — единственная камера в сцене, тег `MainCamera`, один `AudioListener`.

В Build Settings включена только сцена `Assets/_Project/Scenes/Level_01.unity`.

### 3.3. Спрайты и настройки импорта

Все пять спрайтов импортированы с одинаковыми базовыми настройками:

| Спрайт | Размер | Texture Type | Sprite Mode | Pixels Per Unit | Pivot |
|---|---:|---|---|---:|---|
| `T_Background` | 1920×1080 | Sprite (2D and UI) | Single | 100 | Center |
| `T_Player` | 256×256 | Sprite (2D and UI) | Single | 100 | Bottom Center |
| `T_Plate_Normal` | 128×128 | Sprite (2D and UI) | Single | 100 | Center |
| `T_Plate_Bonus` | 128×128 | Sprite (2D and UI) | Single | 100 | Center |
| `T_ShootPoint` | 64×64 | Sprite (2D and UI) | Single | 100 | Center |

Дополнительно:

- `Alpha Is Transparency` — включено;
- `Generate Mip Maps` — выключено;
- `Filter Mode` — Bilinear;
- `Compression` — None (Uncompressed);
- `Max Texture Size` — 2048;
- `Sprite Mesh Type` — Full Rect.

Pivot `Bottom Center` у `T_Player` позволяет ставить пушку на поверхность площадки без ручной поправки на прозрачные поля спрайта.

### 3.4. Камера и формат 16:9

| Параметр | Значение |
|---|---|
| Projection | Orthographic |
| Orthographic Size | 5 |
| Position | `(0, 0, -10)` |
| Near Clip Plane | 0.3 |
| Far Clip Plane | 100 |
| Clear Flags | Solid Color |
| Background | `#5CA6D1` |
| Tag | `MainCamera` |

При Orthographic Size = 5 видимая высота составляет 10 мировых единиц. Для формата 16:9 ширина кадра — примерно 17.78 единицы. Фон размером 19.2×10.8 полностью перекрывает кадр.

Game View переключён на `16:9 Aspect`; в Player Settings также заданы `Default Screen Width = 1920` и `Default Screen Height = 1080`.

### 3.5. Sorting Layers

В `ProjectSettings/TagManager.asset` созданы слои в требуемом порядке:

```text
Default
Background
Gameplay
Effects
Foreground
```

Распределение объектов:

| Объект | Sorting Layer | Order in Layer |
|---|---|---:|
| Background | Background | -100 |
| Player | Gameplay | 10 |
| PF_Plate_Normal / Visual | Gameplay | 20 |
| PF_Plate_Bonus / Visual | Gameplay | 30 |
| ShootPoint | Effects | 20 |

Фон гарантированно рисуется позади игрока, а эффект выстрела — поверх игрового слоя.

### 3.6. Обязательные префабы

```text
PF_Player
├── SpriteRenderer (T_Player, Gameplay, 10)
└── ShootPoint
    └── SpriteRenderer (T_ShootPoint, Effects, 20)
```

```text
PF_Plate_Normal
├── SpriteRenderer (тень, Gameplay, 19)
└── Visual
    └── SpriteRenderer (T_Plate_Normal, Gameplay, 20)
```

```text
PF_Plate_Bonus
├── SpriteRenderer (тень, Gameplay, 29)
└── Visual
    └── SpriteRenderer (T_Plate_Bonus, Gameplay, 30)
```

`PF_Player` содержит дочерний `ShootPoint` с локальной позицией `(0.88, 2.25, 0)`, совпадающей с дульным срезом спрайта. В следующих лабораторных работах из этой точки будет создаваться снаряд.

### 3.7. Проверка Apply и Revert

Для проверки механизма overrides был создан временный экземпляр `PF_Plate_Normal`:

1. У дочернего объекта `Visual` изменён `Sorting Order` с 20 на 25 — это локальное переопределение экземпляра.
2. Выполнен `Revert` — значение вернулось к 20 (настройка prefab asset).
3. Снова задано значение 25 и выполнен `Apply` — значение 25 записалось в `PF_Plate_Normal.prefab`.
4. Prefab asset возвращён в исходное состояние (Sorting Order = 20), временный экземпляр удалён.

Результат зафиксирован в файле `Lab1_OverrideDemo.txt`.

---

## 4. Проверка результата

### 4.1. Play Mode

Сцена `Level_01` открыта и запущена в Play Mode. В Game View отображаются фон, площадка, пушка `Player` и точка `ShootPoint`. Камера остаётся ортографической, соотношение сторон — 16:9.

Проверено:

- сцена открывается без ошибок;
- все пять спрайтов отображаются корректно;
- фон находится позади игрока;
- `Player` является экземпляром `PF_Player`;
- `ShootPoint` входит в префаб и находится на дульном срезе;
- в сцене один `AudioListener`;
- Console не содержит ошибок компиляции и ошибок выполнения;
- компоненты `Missing Script` отсутствуют.

### 4.2. Скриншоты

Game View (рендер 1920×1080, 16:9):

![Game View Level_01](Documentation/Screenshots/GameView_Level_01.png)

Unity Editor: иерархия `Level_01` и Inspector игрока:

![Hierarchy and Inspector](Documentation/Screenshots/Editor_Hierarchy.png)

Game View в редакторе с выбранным форматом `16:9 Aspect`:

![Game View 16:9](Documentation/Screenshots/Editor_GameView.png)

Play Mode:

![Play Mode](Documentation/Screenshots/Editor_PlayMode.png)

---

## 5. Git

- Репозиторий: https://github.com/devcustrom/Unity-Arena
- Ветка: `main`
- Tag: `laboratory-1-2d`

История коммитов текущей работы:

```text
Configure Universal 2D render pipeline
Add 2D project folder structure
Import and configure 2D sprites
Create Level 01 scene
Add player and plate prefabs
Add laboratory 1 report and screenshots
```

В репозиторий добавляются `Assets`, `Packages`, `ProjectSettings`, `README.md`, `.gitignore` и все `.meta`-файлы. Каталог `Library` не отслеживается.

> В репозитории уже существовал tag `laboratory-1` от предыдущей 3D-лаборатории. Чтобы не перезаписывать историю, результат текущей 2D-работы отмечен отдельным тегом `laboratory-1-2d`.

---

## 6. Ответы на вопросы для защиты

**1. Чем GameObject отличается от Component?**  
`GameObject` — это контейнер с именем, Transform и набором компонентов. `Component` — отдельный модуль данных или поведения (SpriteRenderer, Camera, пользовательский MonoBehaviour), который добавляет объекту функциональность.

**2. Чем Asset отличается от объекта сцены?**  
`Asset` — файл в каталоге `Assets` (спрайт, префаб, сцена, материал). Объект сцены — экземпляр, который существует в открытой сцене и сериализуется в `.unity`.

**3. Для чего Unity создаёт `.meta`-файлы?**  
`.meta` хранит GUID ассета и настройки импортёра. По GUID сцены и префабы находят ресурсы. Если удалить `.meta`, Unity создаст новый GUID и ссылки потеряются.

**4. Почему каталог `Library` не хранится в Git?**  
`Library` — локальный кэш импорта. Он большой, содержит машинно-зависимые данные и полностью восстанавливается Unity из `Assets`, `Packages` и `ProjectSettings`.

**5. Чем Prefab Asset отличается от Prefab Instance?**  
Prefab Asset — шаблон в `Assets` (файл `.prefab`). Prefab Instance — объект в сцене, связанный с этим шаблоном. Экземпляр может иметь локальные overrides.

**6. В чём разница между Apply и Revert?**  
`Apply` переносит изменения экземпляра в prefab asset и влияет на другие экземпляры. `Revert` удаляет локальные изменения и возвращает экземпляр к состоянию шаблона.

**7. Для чего используется Assembly Definition?**  
`.asmdef` выделяет скрипты в отдельную сборку, задаёт явные зависимости и уменьшает объём повторной компиляции. Это упрощает поддержку крупного проекта.

**8. Почему `ArenaSurvival.Core.asmdef` должна ссылаться на `Unity.InputSystem`?**  
Скрипты используют типы `UnityEngine.InputSystem` (`Keyboard`, `Mouse`). Без ссылки на сборку Input System компиляция завершится ошибкой.

**9. Почему на Player используется `[SerializeField] private`, а не открытые поля?**  
Поля остаются приватными для внешнего кода, но доступны в Inspector. Это сохраняет инкапсуляцию и не создаёт лишних публичных зависимостей.

**10. Какую задачу решает `[RequireComponent]`?**  
Он автоматически добавляет нужный компонент при добавлении зависимого компонента и не позволяет удалить обязательный компонент. Это защищает от неполной настройки GameObject.

**11. Чем `CharacterController` отличается от `Rigidbody`?**  
`CharacterController` — кинематический контроллер с методами `Move`, `isGrounded`, ограничениями уклона и ступеней. `Rigidbody` — тело, которым управляет физический движок через силы, импульсы и столкновения.

**12. Почему на Player не добавляется дополнительный Capsule Collider?**  
`CharacterController` уже содержит капсульную область столкновения. Второй коллайдер создаёт дублирующую форму и усложняет диагностику столкновений.

**13. Почему Player перемещается через `CharacterController.Move`?**  
`Move` выполняет контролируемое перемещение с учётом столкновений, уклона и ступеней, не передавая управление физическому движку. Это предсказуемо для персонажа от первого лица.

**14. Для чего скорость умножается на `Time.deltaTime`?**  
Скорость задаётся в единицах в секунду. Умножение на `deltaTime` делает перемещение независимым от частоты кадров.

**15. Почему диагональный ввод ограничивается через `Vector2.ClampMagnitude`?**  
Без ограничения длина диагонального вектора равна √2, и персонаж двигался бы по диагонали быстрее, чем вперёд. `ClampMagnitude` ограничивает длину единицей.

**16. Почему горизонтально вращается Player, а вертикально — только камера?**  
Поворот всего тела вокруг Y задаёт направление движения. Наклон тела вокруг X привёл бы к наклону капсулы и неестественному крену. Поэтому pitch применяется только к дочерней камере.

**17. Для чего используется `Mathf.Clamp`?**  
Он ограничивает угол камеры по X (например, ±85°), чтобы камера не переворачивалась через полюс.

**18. Почему `CharacterController` не применяет гравитацию автоматически?**  
`CharacterController` не является телом физической симуляции. Вертикальная скорость и гравитация рассчитываются вручную и передаются в `Move`.

**19. Как `PlayerSpawner` получает prefab и точку появления?**  
Через поля `[SerializeField]`, которые назначаются в Inspector. В `Start` вызывается `Instantiate` с позицией и поворотом spawn point. Поиск по имени не используется.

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
Fork показывает историю коммитов, позволяет переключиться на старый коммит, сравнить изменения и вернуть файлы. При наличии tag можно быстро найти состояние завершённой лабораторной.

**26. Для чего создаётся Git tag?**  
Tag фиксирует конкретный коммит с понятным именем. По нему удобно вернуться к сданной работе или проверить её состояние.

**27. Зачем выполнять проверку чистого клонирования?**  
Она показывает, что в репозитории есть все ассеты, `.meta`, настройки и пакеты. Если после клонирования проект открывается и сцена работает, результат воспроизводим.

---

## 7. Возникшие проблемы и решения

| Проблема | Решение |
|---|---|
| Проект был создан на основе Universal 3D, а требовался 2D-проект | Добавлены `Renderer2D.asset` и `UniversalRP_2D.asset`, 2D Renderer назначен активным для Quality Settings; включён 2D-режим Editor |
| В Inspector отображалось предупреждение об отсутствии Sprite Editor | Установлен пакет `com.unity.2d.sprite` |
| Пакет AI Assistant выводил в Console ошибки недоступного сервиса | Неиспользуемые пакеты AI удалены из `Packages/manifest.json` |
| Game View был в режиме `Free Aspect` | Game View переключён на `16:9 Aspect`; в Player Settings задано разрешение 1920×1080 |
| При первой демонстрации overrides изменялся только Transform корня, и `HasPrefabInstanceAnyOverrides` возвращал `false` | Для демонстрации выбрано не дефолтное свойство — `Sorting Order` дочернего `Visual`; Revert и Apply подтверждены значениями 20 → 25 → 20 |
| В репозитории уже был tag `laboratory-1` от 3D-лаборатории | Создан отдельный tag `laboratory-1-2d`, старая история не перезаписана |

---

## 8. Вывод

В ходе лабораторной работы создана воспроизводимая основа 2D-проекта «Стрельба по тарелкам»:

- настроен URP с 2D Renderer;
- организована структура `Assets/_Project`;
- импортированы и настроены пять спрайтов с единым PPU = 100;
- собрана сцена `Level_01` с требуемой иерархией;
- настроена ортографическая камера с форматом 16:9;
- созданы Sorting Layers и три обязательных префаба;
- проверены Apply и Revert;
- проверена работа сцены в Play Mode;
- подготовлена Git-история и tag.

Результат является фундаментом для следующих работ: добавления `Rigidbody2D`, `Collider2D`, анимации, генерации тарелок и игровой логики стрельбы.

---

## Приложение А. Файлы результата

```text
Assets/_Project/Art/Sprites/T_Background.png
Assets/_Project/Art/Sprites/T_Player.png
Assets/_Project/Art/Sprites/T_Plate_Normal.png
Assets/_Project/Art/Sprites/T_Plate_Bonus.png
Assets/_Project/Art/Sprites/T_ShootPoint.png
Assets/_Project/Prefabs/Characters/PF_Player.prefab
Assets/_Project/Prefabs/Gameplay/PF_Plate_Normal.prefab
Assets/_Project/Prefabs/Gameplay/PF_Plate_Bonus.prefab
Assets/_Project/Scenes/Level_01.unity
Assets/Settings/Renderer2D.asset
Assets/Settings/UniversalRP_2D.asset
Documentation/Screenshots/GameView_Level_01.png
Documentation/Screenshots/Editor_Hierarchy.png
Documentation/Screenshots/Editor_GameView.png
Documentation/Screenshots/Editor_PlayMode.png
Lab1_Validation.txt
Lab1_OverrideDemo.txt
```

## Приложение Б. Служебная проверка

Файл `Lab1_Validation.txt` содержит автоматически собранную информацию о сцене, спрайтах и префабах. Файл `Lab1_OverrideDemo.txt` фиксирует результаты Apply и Revert.
