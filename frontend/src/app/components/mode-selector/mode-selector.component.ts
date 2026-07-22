import { CommonModule } from '@angular/common';
import { Component, EventEmitter, Input, Output } from '@angular/core';
import { GameMode } from '../../models/game.model';

@Component({
  selector: 'app-mode-selector',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './mode-selector.component.html',
  styleUrls: ['./mode-selector.component.css']
})
export class ModeSelectorComponent {
  @Input() selectedMode: GameMode = 'TwoPlayer';
  @Output() modeSelected = new EventEmitter<GameMode>();

  selectMode(mode: GameMode): void {
    if (mode !== this.selectedMode) {
      this.modeSelected.emit(mode);
    }
  }
}
