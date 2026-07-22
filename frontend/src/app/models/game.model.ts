export type PlayerMark = 'X' | 'O';

export type GameMode = 'TwoPlayer' | 'Computer';

export type GameStatus = 'InProgress' | 'Won' | 'Draw';

export interface MoveRecord {
  moveNumber: number;
  player: PlayerMark;
  row: number;
  col: number;
}

export interface GameState {
  id: string;
  board: (PlayerMark | null)[];
  currentPlayer: PlayerMark;
  mode: GameMode;
  status: GameStatus;
  winner: PlayerMark | null;
  winningCells: number[];
  moveHistory: MoveRecord[];
  error?: string | null;
}

export interface Scoreboard {
  xWins: number;
  oWins: number;
  draws: number;
}
