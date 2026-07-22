import { CommonModule } from '@angular/common';
import { Component, EventEmitter, Input, Output } from '@angular/core';
import { PlayerMark } from '../../models/game.model';

@Component({
  selector: 'app-board',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './board.component.html',
  styleUrls: ['./board.component.css']
})
export class BoardComponent {
  /** 9-element board array, index = row * 3 + col. */
  @Input() board: (PlayerMark | null)[] = new Array(9).fill(null);

  /** Cell indices that form the winning line, if any. */
  @Input() winningCells: number[] = [];

  /** True when the board should not accept clicks (game over, or awaiting response). */
  @Input() disabled = false;

  @Output() cellClicked = new EventEmitter<number>();

  onCellClick(index: number): void {
    if (this.disabled || this.board[index] !== null) {
      return;
    }
    this.cellClicked.emit(index);
  }

  isWinningCell(index: number): boolean {
    return this.winningCells.includes(index);
  }

  trackByIndex(index: number): number {
    return index;
  }
}
