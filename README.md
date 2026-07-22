# Tic Tac Toe — Angular + .NET Web API

A browser-based Tic Tac Toe application. The Angular frontend communicates with a .NET
Web API backend over REST. The backend owns all game and scoreboard state; the frontend
is a thin client that renders that state and sends move/undo/reset requests.

## Project Overview

- Standard 3×3 Tic Tac Toe playable by two people, or by one person against a computer
  opponent.
- The backend is the single source of truth for the board, whose turn it is, move
  history, win/draw detection, and the session scoreboard. The frontend never computes
  game logic itself — it only calls the API and displays what comes back.
- State is stored **in memory** on the backend for the lifetime of the process (no
  database). Restarting the backend clears the current game and scoreboard.

## Tech Stack

| Layer      | Technology                          |
|------------|--------------------------------------|
| Frontend   | Angular 17 (standalone components), TypeScript |
| Backend    | .NET 8, ASP.NET Core Web API         |
| API style  | REST (JSON)                          |
| Storage    | In-memory (singleton services)       |
| Testing    | xUnit (backend), Jasmine/Karma (frontend) |
| Source control | GitHub                          |

## Project Structure

```
tic-tac-toe/
├── backend/
│   ├── TicTacToe.sln
│   ├── TicTacToe.Api/
│   │   ├── Controllers/       GameController, ScoreboardController
│   │   ├── Models/            GameState, DTOs, enums
│   │   ├── Services/          GameService, ScoreboardService, WinChecker, ComputerPlayer
│   │   └── Program.cs
│   └── TicTacToe.Api.Tests/   xUnit test suite
├── frontend/
│   ├── src/app/
│   │   ├── components/        board, scoreboard, move-history, mode-selector
│   │   ├── services/          game.service.ts (HTTP client)
│   │   ├── models/            game.model.ts (TypeScript interfaces)
│   │   └── app.component.*    root component wiring everything together
│   └── angular.json, package.json, ...
├── .gitignore
└── README.md
```

## Setup Instructions

### Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- [Node.js 18+](https://nodejs.org/) and npm
- [Angular CLI](https://angular.dev/tools/cli) (`npm install -g @angular/cli`) — optional,
  `npm start` works without a global install

### Backend

```bash
cd backend
dotnet restore
dotnet run --project TicTacToe.Api
```

By default this serves the API on `https://localhost:5001` (and `http://localhost:5000`)
with Swagger UI available at `/swagger` in development. CORS is configured to allow
`http://localhost:4200` (the Angular dev server) — see `appsettings.json` →
`Cors:AllowedOrigins` to change this.

### Frontend

```bash
cd frontend
npm install
npm start
```

This serves the app at `http://localhost:4200`. The frontend's API base URL is set in
`src/environments/environment.ts` (`https://localhost:5001/api` for development). Update
it if your backend runs on a different port.

> If your backend uses a self-signed dev certificate, trust it first with
> `dotnet dev-certs https --trust`, or switch `environment.ts` to the `http://localhost:5000/api`
> URL.

## API Summary

All endpoints are under `/api`. Requests and responses are JSON. Property names in JSON
are camelCase (ASP.NET Core's default).

| Method | Route                  | Description                                              |
|--------|-------------------------|------------------------------------------------------------|
| POST   | `/api/game`             | Create a new game. Body: `{ "mode": "TwoPlayer" \| "Computer" }` |
| GET    | `/api/game`              | Get the current active game.                              |
| POST   | `/api/game/move`         | Submit a move. Body: `{ "row": 0-2, "col": 0-2 }`          |
| POST   | `/api/game/undo`         | Undo the last move (last two in Computer mode).            |
| POST   | `/api/game/reset`        | Reset the current game (board/history/status). Scoreboard is untouched. |
| GET    | `/api/scoreboard`        | Get the session scoreboard (`xWins`, `oWins`, `draws`).     |
| POST   | `/api/scoreboard/reset`  | Reset the scoreboard to zero.                              |

**Game state shape** (`GameStateDto`):

```json
{
  "id": "guid",
  "board": ["X", null, "O", null, null, null, null, null, null],
  "currentPlayer": "X",
  "mode": "TwoPlayer",
  "status": "InProgress",
  "winner": null,
  "winningCells": [],
  "moveHistory": [
    { "moveNumber": 1, "player": "X", "row": 0, "col": 0 }
  ],
  "error": null
}
```

Invalid moves (occupied cell, out-of-bounds, or move submitted after the game has ended)
return `200 OK` with the **unchanged** game state and a populated `error` message, rather
than an HTTP error — this lets the frontend display an inline message without losing the
current board.

## Test Instructions

### Backend (xUnit)

```bash
cd backend
dotnet test
```

Covers: valid move, invalid move, turn switching, row/column/diagonal win detection,
draw detection, reset game, undo in Two Player mode, undo in Computer mode, scoreboard
updates (win and draw), computer move selection (win/block/center/corner/fallback
priority), and rejecting moves after game completion.

### Frontend (Jasmine/Karma)

```bash
cd frontend
npm test
```

Covers: board component (valid/invalid clicks, disabled state, winning-cell highlight),
scoreboard and move-history rendering, mode selector behavior, `GameService` HTTP calls,
and `AppComponent` orchestration (move submission, undo, reset, mode switching, win/draw
messages).

## AI Prompt Summary

This project was generated from a single detailed problem statement specifying: an
Angular + .NET REST application; in-memory storage; the full feature list (board,
turns, win/draw detection, winning-cell highlight, reset, undo — including the
two-move undo in Computer mode — move history, scoreboard with reset, two game modes,
and the computer's win → block → center → corner → any-cell move priority); the
required REST endpoints; the state the backend must own; what the frontend must
display; the required test coverage; and the required README sections. The instruction
was to implement exactly this scope with no additional features, technologies, or
assumptions.

## Design Decisions

- **Backend owns all game logic.** Win/draw detection, turn switching, undo, and the
  computer AI all live in `GameService`, `WinChecker`, and `ComputerPlayer` on the
  server. The Angular app is a rendering/HTTP layer only, so there's a single source of
  truth and no risk of frontend/backend disagreeing on game state.
- **Single active game session, held in a singleton service.** The problem statement
  describes one game/scoreboard being managed by the backend, with no mention of user
  accounts or multiple concurrent games, so a single in-memory `GameState` (behind a
  lock for thread safety) is used rather than a per-user session store.
- **Computer's move is applied server-side, synchronously, as part of the player's move
  request.** After a valid human move in Computer mode, the same API call immediately
  computes and applies the computer's response before returning, so the frontend always
  receives a fully-resolved state and never has to poll or make a second request.
- **Invalid moves return `200 OK` with an `error` field** instead of a `4xx` status, so
  the existing (unchanged) game state and a human-readable message travel together in
  one response for the frontend to render inline.
- **Undo rebuilds state from trimmed move history** rather than maintaining a separate
  undo stack, keeping the board, current player, and status always consistent with the
  history shown to the user.

## Assumptions

- In Computer mode, the human always plays **X** and moves first; the computer always
  plays **O**. This isn't stated explicitly in the requirements but is the natural
  reading of "Player X and Player O" plus "current player's turn" starting at X.
- "Session-level scoreboard" is interpreted as one scoreboard per running backend
  process (in memory), not per browser session/user, since no authentication or session
  identification was specified.
- Switching game mode (Two Player ↔ Computer) starts a fresh game, since the
  requirements don't describe changing mode mid-game.
- SQLite was explicitly optional in the requirements and was not implemented; in-memory
  storage is used exclusively.

## Known Limitations

- State does not survive a backend restart (in-memory only, as specified).
- No authentication or multi-user isolation — all clients share the same current game
  and scoreboard, since only a single session was described in the requirements.
- No persistence of move history or scoreboard across mode switches beyond what's
  described (mode switch starts a new game; scoreboard is preserved as required).

## Future Improvements

- Optional SQLite (or other) persistence for game/scoreboard state across restarts, as
  allowed but not required by the problem statement.
- Multi-user/session support if concurrent independent games become a requirement.
- Configurable computer difficulty (e.g., an unbeatable minimax mode) beyond the
  specified fixed priority list.
