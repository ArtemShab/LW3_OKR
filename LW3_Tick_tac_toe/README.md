# LW3_Tick_tac_toe

Лабораторна робота №3 — **хрестики-нулики** з backend-ом.

Solution містить два проєкти — `LW3_Tick_tac_toe.Backend` (ASP.NET Core Web API + веб-інтерфейс гри)
і `LW3_Tick_tac_toe.Tests` (юніт-тести на xUnit).

## Як запустити

1. Відкрийте `LW3_Tick_tac_toe.slnx` у Visual Studio.
2. Натисніть **F5** (або `Ctrl+F5`).
3. Браузер відкриється на `http://localhost:5207` — це і є гра.

Альтернатива з терміналу:

```powershell
dotnet run --project LW3_Tick_tac_toe.Backend
```

Відкрити документацію API (OpenAPI): `http://localhost:5207/openapi/v1.json`.

## Що вміє backend

- створення нової гри;
- перевірка ходу (діапазон клітинки, чи клітинка вільна, чи гра ще триває);
- визначення перемоги по 8 лініях і нічиєї;
- визначення, чий хід;
- рахунок сесії: перемоги X, перемоги O, нічиї;
- скидання рахунку.

Стан зберігається **в пам'яті** (`GameService` — singleton), тому після перезапуску сервера всі ігри та рахунок очищуються.

## Структура

```
LW3_Tick_tac_toe.Backend/
├── Controllers/
│   ├── GamesController.cs      # ендпоінти гри
│   └── ScoreController.cs      # ендпоінти рахунку
├── Models/
│   ├── GameDto.cs              # DTO для клієнта
│   └── TicTacToeGame.cs        # логіка однієї партії (дошка, ходи, перемога)
├── Services/
│   ├── GameService.cs          # зберігання ігор у пам'яті
│   └── ScoreBoard.cs           # рахунок сесії
├── wwwroot/                    # веб-інтерфейс (HTML + CSS + JS)
└── Program.cs                  # налаштування застосунку
```

## API

Базовий URL: `http://localhost:5207`

| Метод | Шлях | Опис |
| --- | --- | --- |
| `POST` | `/api/games` | Створити гру (першим ходить X) |
| `GET` | `/api/games/{id}` | Стан гри |
| `POST` | `/api/games/{id}/moves` | Хід: `{ "index": 0..8 }` |
| `POST` | `/api/games/{id}/new-round` | Очистити дошку, почати нову партію |
| `DELETE` | `/api/games/{id}` | Видалити гру |
| `GET` | `/api/score` | Рахунок сесії |
| `POST` | `/api/score/reset` | Скинути рахунок |

### Приклад відповіді гри

```json
{
  "id": "6f1c2c55-6a2b-4e3f-9d1a-0b7c9e2f5a11",
  "board": ["X", null, "O", null, "X", null, null, null, "O"],
  "currentPlayer": "O",
  "status": "inProgress",
  "winner": null,
  "winningLine": null,
  "moveCount": 5,
  "createdAt": "2026-11-28T10:15:00+00:00",
  "updatedAt": "2026-11-28T10:15:20+00:00"
}
```

`status`: `inProgress` | `won` | `draw`.

### Помилки

| Код | `error` | Коли |
| --- | --- | --- |
| `400` | `cell.taken` | клітинка вже зайнята |
| `400` | `cell.outOfRange` | індекс поза межами 0–8 |
| `400` | `game.finished` | гра вже завершена |
| `404` | `game.notFound` | гру не знайдено |

## Тестування

### Юніт-тести

Проєкт `LW3_Tick_tac_toe.Tests` (xUnit) покриває логіку гри, сервіси та контролери — **49 тестів**.

```powershell
dotnet test
```

Що перевіряється:

- `TicTacToeGameTests` — початковий стан, черговість ходів X/O, вихід за межі 0–8, зайнята клітинка, усі 8 виграшних ліній, нічия, ходи після завершення, скидання партії, незалежність DTO-знімка;
- `GameServiceTests` — створення/пошук/видалення ігор, хід у невідомій грі, нарахування рахунку рівно один раз, скидання рахунку та партії;
- `ScoreBoardTests` — підрахунок перемог X/O і нічиїх, скидання;
- `GamesControllerTests` / `ScoreControllerTests` — HTTP-відповіді `201/200/204/400/404` та коди помилок `cell.taken`, `cell.outOfRange`, `game.finished`, `game.notFound`.

### Frontend

Frontend перевірено вручну/автоматично у браузері на `http://localhost:5207`:
перемога X з підсвіткою лінії, нічия, блокування зайнятих клітинок,
оновлення рахунку, «Нова гра» та «Скинути рахунок».

### HTTP-запити

Готові запити лежать у `LW3_Tick_tac_toe.Backend/LW3_Tick_tac_toe.Backend.http`
(у Visual Studio — «Send request» над кожним блоком).
