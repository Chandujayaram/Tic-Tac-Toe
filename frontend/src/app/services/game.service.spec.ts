import { TestBed } from '@angular/core/testing';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { provideHttpClient } from '@angular/common/http';
import { GameService } from './game.service';
import { environment } from '../../environments/environment';
import { GameState, Scoreboard } from '../models/game.model';

describe('GameService', () => {
  let service: GameService;
  let httpMock: HttpTestingController;
  const baseUrl = environment.apiBaseUrl;

  const emptyGame: GameState = {
    id: '1',
    board: new Array(9).fill(null),
    currentPlayer: 'X',
    mode: 'TwoPlayer',
    status: 'InProgress',
    winner: null,
    winningCells: [],
    moveHistory: []
  };

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()]
    });
    service = TestBed.inject(GameService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => httpMock.verify());

  it('createGame posts the selected mode', () => {
    service.createGame('Computer').subscribe((state) => expect(state).toEqual(emptyGame));

    const req = httpMock.expectOne(`${baseUrl}/game`);
    expect(req.request.method).toBe('POST');
    expect(req.request.body).toEqual({ mode: 'Computer' });
    req.flush(emptyGame);
  });

  it('getCurrentGame issues a GET request', () => {
    service.getCurrentGame().subscribe((state) => expect(state).toEqual(emptyGame));

    const req = httpMock.expectOne(`${baseUrl}/game`);
    expect(req.request.method).toBe('GET');
    req.flush(emptyGame);
  });

  it('submitMove posts row and col', () => {
    service.submitMove(1, 2).subscribe();

    const req = httpMock.expectOne(`${baseUrl}/game/move`);
    expect(req.request.method).toBe('POST');
    expect(req.request.body).toEqual({ row: 1, col: 2 });
    req.flush(emptyGame);
  });

  it('undo posts to the undo endpoint', () => {
    service.undo().subscribe();

    const req = httpMock.expectOne(`${baseUrl}/game/undo`);
    expect(req.request.method).toBe('POST');
    req.flush(emptyGame);
  });

  it('resetGame posts to the reset endpoint', () => {
    service.resetGame().subscribe();

    const req = httpMock.expectOne(`${baseUrl}/game/reset`);
    expect(req.request.method).toBe('POST');
    req.flush(emptyGame);
  });

  it('getScoreboard issues a GET request', () => {
    const scoreboard: Scoreboard = { xWins: 1, oWins: 2, draws: 3 };
    service.getScoreboard().subscribe((s) => expect(s).toEqual(scoreboard));

    const req = httpMock.expectOne(`${baseUrl}/scoreboard`);
    expect(req.request.method).toBe('GET');
    req.flush(scoreboard);
  });

  it('resetScoreboard posts to the scoreboard reset endpoint', () => {
    const scoreboard: Scoreboard = { xWins: 0, oWins: 0, draws: 0 };
    service.resetScoreboard().subscribe((s) => expect(s).toEqual(scoreboard));

    const req = httpMock.expectOne(`${baseUrl}/scoreboard/reset`);
    expect(req.request.method).toBe('POST');
    req.flush(scoreboard);
  });
});
