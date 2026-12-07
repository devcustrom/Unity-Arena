# Asset Sources

Проект: **Arena Survival** (учебный проект по дисциплине «Игровой движок Unity (C#)»).
Лабораторная работа №2: Terrain, окружение, модульные префабы.

## Использованные сторонние ассеты

| Ассет / пакет | Источник | Лицензия | Использование |
|---|---|---|---|
| **PBR Ground Materials #1 [Dirt & Grass]** | Unity Asset Store | Standard Unity Asset Store EULA | Текстуры `Dirt_16` и `Dirt_20` (diffuse + normal) для Terrain Layers `TL_Grass` и `TL_Dirt`. |
| **PBS Materials Variety Pack** | Unity Asset Store | Standard Unity Asset Store EULA | Текстуры `Brick10` (diffuse + normal) для Terrain Layer `TL_Path`. |
| **Yughues Free Rock Materials** | Unity Asset Store | Standard Unity Asset Store EULA | Текстуры `T_YFRM_04` (diffuse, normal, specular) для Terrain Layer `TL_Rock`. |
| **Unity Built-in / URP** | Unity Technologies | Unity Editor / URP license | Примитивы, URP Lit shader, Terrain shader, Skybox. |

Terrain Layers `TL_Grass`, `TL_Dirt`, `TL_Rock`, `TL_Path` используют указанные текстуры; параметры `Tile Size` и `Normal Scale` настроены в ассетах слоёв.

## Собственные ассеты

- `PF_Modular_Wall`, `PF_Modular_Wall_Damaged` (Prefab Variant), `PF_Modular_Arch`, `PF_Modular_Tower`, `PF_Modular_Bridge`, `PF_Fence`, `PF_Waystone` — созданы из примитивов Unity.
- `PF_Crate`, `PF_Barrel`, `PF_Rock`, `PF_Tree`, `PF_Bush` — созданы из примитивов Unity.
- Материалы `M_Stone`, `M_Wood`, `M_Leaf`, `M_Metal`, `M_Rock_Prop` — URP Lit, созданы в проекте.

## Примечание по лицензиям

Сторонние текстуры используются только внутри учебной сцены. Исходные архивы Asset Store пакетов в репозиторий не добавлялись; при необходимости пакеты устанавливаются из Unity Asset Store. Перед публичным распространением проекта необходимо проверить условия выбранной лицензии Asset Store.
