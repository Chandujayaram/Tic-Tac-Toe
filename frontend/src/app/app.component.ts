import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { GameService } from './services/game.service';
import { BoardComponent } from './components/board/board.component';
import { ScoreboardComponent } from './components/scoreboard/scoreboard.component';
import { MoveHistoryComponent } from './components/move-history/move-history.component';
import { ModeSelectorComponent } from './components/mode-selector/mode-selector.component';
import { GameMode, GameState, Scoreboard } from './models/game.model';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [CommonModule, BoardComponent, ScoreboardComponent, MoveHistoryComponent, ModeSelectorComponent],
  templateUrl: './app.component.html',
  styleUrls: ['./app.component.css']
})
export class AppComponent implements OnInit {
  game: GameState | null = null;
  scoreboard: Scoreboard = { xWins: 0, oWins: 0, draws: 0 };
  errorMessage: string | null = null;
  selectedMode: GameMode = 'TwoPlayer';

  constructor(private gameService: GameService) {}

  ngOnInit(): void {
    this.startNewGame(this.selectedMode);
    this.loadScoreboard();
  }

  get isGameOver(): boolean {
    return this.game?.status === 'Won' || this.game?.status === 'Draw';
  }

  get statusMessage(): string | null {
    if (!this.game) {
      return null;
    }
    if (this.game.status === 'Won') {
      return `Player ${this.game.winner} wins!`;
    }
    if (this.game.status === 'Draw') {
      return "It's a draw!";
    }
    return null;
  }

  onModeSelected(mode: GameMode): void {
    this.selectedMode = mode;
    this.startNewGame(mode);
  }

  onCellClicked(index: number): void {
    if (!this.game || this.isGameOver) {
      return;
    }
    const row = Math.floor(index / 3);
    const col = index % 3;

    this.gameService.submitMove(row, col).subscribe({
      next: (state) => this.applyGameState(state),
      error: () => (this.errorMessage = 'Unable to submit move. Please try again.')
    });
  }

  onUndo(): void {
    this.gameService.undo().subscribe({
      next: (state) => this.applyGameState(state),
      error: () => (this.errorMessage = 'Unable to undo. Please try again.')
    });
  }

  onResetGame(): void {
    this.gameService.resetGame().subscribe({
      next: (state) => this.applyGameState(state, true),
      error: () => (this.errorMessage = 'Unable to reset game. Please try again.')
    });
  }

  onResetScoreboard(): void {
    this.gameService.resetScoreboard().subscribe({
      next: (scoreboard) => (this.scoreboard = scoreboard),
      error: () => (this.errorMessage = 'Unable to reset scoreboard. Please try again.')
    });
  }

  private startNewGame(mode: GameMode): void {
    this.gameService.createGame(mode).subscribe({
      next: (state) => this.applyGameState(state, true),
      error: () => (this.errorMessage = 'Unable to start a new game. Please try again.')
    });
  }

  private loadScoreboard(): void {
    this.gameService.getScoreboard().subscribe({
      next: (scoreboard) => (this.scoreboard = scoreboard),
      error: () => (this.errorMessage = 'Unable to load scoreboard.')
    });
  }

  private applyGameState(state: GameState, clearError = false): void {
    this.game = state;
    this.errorMessage = clearError ? null : state.error ?? null;

    // Refresh the scoreboard whenever a game completes, since the backend
    // updates it as part of processing the winning/drawing move.
    if (state.status === 'Won' || state.status === 'Draw') {
      this.loadScoreboard();
    }
  }
}
