# Ragdoll Sandbox 3D

Developed by **samchelixx**

A browser-based 3D physics sandbox featuring ragdolls, FPS/FreeCam controls, dual weapon system, and ballistic artillery. Built with Three.js and Cannon.js.

## Запуск

```bash
# Любой локальный сервер, например:
python -m http.server 3000
# Открыть http://localhost:3000
```

## Управление

| Клавиша | Действие |
|---|---|
| `WASD` | Ходьба |
| `Space` | Прыжок |
| `V` | Переключение FPS / FreeCam |
| `Shift` | Ускорение |
| `G` | Спавн Ragdoll |
| `1` | Автомат (Raycast) |
| `2` | Физическая пушка |
| `ЛКМ` | Огонь |
| `ПКМ` | Взрыв |
| `E` | Управление РСЗО (подойти к установке) |

## Фичи

- **FPS-контроллер** с физикой, гравитацией и прыжками
- **FreeCam** (летающая камера) по клавише V
- **Ragdoll** из примитивов с CharacterJoint (ConeTwistConstraint)
- **2 оружия**: Raycast-автомат + физическая пушка
- **РСЗО артиллерия** с UI-картой и баллистическими ракетами
- **Взрывы** с AddExplosionForce
