import { CommonModule } from '@angular/common';
import { Component, Input } from '@angular/core';
import { MoveRecord } from '../../models/game.model';

@Component({
  selector: 'app-move-history',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './move-history.component.html',
  styleUrls: ['./move-history.component.css']
})
export class MoveHistoryComponent {
  @Input() moveHistory: MoveRecord[] = [];

  trackByMoveNumber(index: number, move: MoveRecord): number {
    return move.moveNumber;
  }
}
