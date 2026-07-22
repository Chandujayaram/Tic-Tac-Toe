import { ComponentFixture, TestBed } from '@angular/core/testing';
import { of } from 'rxjs';
import { AppComponent } from './app.component';
import { GameService } from './services/game.service';
import { GameState } from './models/game.model';

describe('AppComponent', () => {
  let fixture: ComponentFixture<AppComponent>;
  let component: AppComponent;
  let gameServiceSpy: jasmine.SpyObj<GameService>;

  const baseGame: GameState = {
    id: '1',
    board: new Array(9).fill(null),
    currentPlayer: 'X',
    mode: 'TwoPlayer',
    status: 'InProgress',
    winner: null,
    winningCells: [],
    moveHistory: []
  };

  beforeEach(async () => {
    gameServiceSpy = jasmine.createSpyObj('GameService', [
      'createGame',
      'getCurrentGame',
      'submitMove',
      'undo',
      'resetGame',
      'getScoreboard',
      'resetScoreboard'
    ]);
    gameServiceSpy.createGame.and.returnValue(of(baseGame));
    gameServiceSpy.getScoreboard.and.returnValue(of({ xWins: 0, oWins: 0, draws: 0 }));

    await TestBed.configureTestingModule({
      imports: [AppComponent],
      providers: [{ provide: GameService, useValue: gameServiceSpy }]
    }).compileComponents();

    fixture = TestBed.createComponent(AppComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('creates a Two Player game and loads the scoreboard on init', () => {
    expect(gameServiceSpy.createGame).toHaveBeenCalledWith('TwoPlayer');
    expect(gameServiceSpy.getScoreboard).toHaveBeenCalled();
    expect(component.game).toEqual(baseGame);
  });

  it('submits a move translating cell index into row/col', () => {
    const afterMove: GameState = { ...baseGame, board: ['X', null, null, null, null, null, null, null, null], currentPlayer: 'O' };
    gameServiceSpy.submitMove.and.returnValue(of(afterMove));

    component.onCellClicked(0);

    expect(gameServiceSpy.submitMove).toHaveBeenCalledWith(0, 0);
    expect(component.game).toEqual(afterMove);
  });

  it('does not submit a move once the game is over', () => {
    component.game = { ...baseGame, status: 'Won', winner: 'X' };

    component.onCellClicked(3);

    expect(gameServiceSpy.submitMove).not.toHaveBeenCalled();
  });

  it('shows the winner message when the game is won', () => {
    component.game = { ...baseGame, status: 'Won', winner: 'X' };
    fixture.detectChanges();

    expect(component.statusMessage).toBe('Player X wins!');
  });

  it('shows the draw message when the game is a draw', () => {
    component.game = { ...baseGame, status: 'Draw' };
    fixture.detectChanges();

    expect(component.statusMessage).toBe("It's a draw!");
  });

  it('resets the game and clears the error message', () => {
    component.errorMessage = 'Cell is already occupied.';
    gameServiceSpy.resetGame.and.returnValue(of(baseGame));

    component.onResetGame();

    expect(gameServiceSpy.resetGame).toHaveBeenCalled();
    expect(component.errorMessage).toBeNull();
  });

  it('undoes the last move', () => {
    const afterUndo: GameState = { ...baseGame };
    gameServiceSpy.undo.and.returnValue(of(afterUndo));

    component.onUndo();

    expect(gameServiceSpy.undo).toHaveBeenCalled();
    expect(component.game).toEqual(afterUndo);
  });

  it('resets the scoreboard', () => {
    gameServiceSpy.resetScoreboard.and.returnValue(of({ xWins: 0, oWins: 0, draws: 0 }));

    component.onResetScoreboard();

    expect(gameServiceSpy.resetScoreboard).toHaveBeenCalled();
    expect(component.scoreboard).toEqual({ xWins: 0, oWins: 0, draws: 0 });
  });

  it('starts a new game when switching modes', () => {
    gameServiceSpy.createGame.calls.reset();
    const computerGame: GameState = { ...baseGame, mode: 'Computer' };
    gameServiceSpy.createGame.and.returnValue(of(computerGame));

    component.onModeSelected('Computer');

    expect(gameServiceSpy.createGame).toHaveBeenCalledWith('Computer');
    expect(component.game).toEqual(computerGame);
  });
});
