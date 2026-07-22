import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';
import { GameMode, GameState, Scoreboard } from '../models/game.model';

@Injectable({
  providedIn: 'root'
})
export class GameService {
  private readonly baseUrl = environment.apiBaseUrl;

  constructor(private http: HttpClient) {}

  createGame(mode: GameMode): Observable<GameState> {
    return this.http.post<GameState>(`${this.baseUrl}/game`, { mode });
  }

  getCurrentGame(): Observable<GameState> {
    return this.http.get<GameState>(`${this.baseUrl}/game`);
  }

  submitMove(row: number, col: number): Observable<GameState> {
    return this.http.post<GameState>(`${this.baseUrl}/game/move`, { row, col });
  }

  undo(): Observable<GameState> {
    return this.http.post<GameState>(`${this.baseUrl}/game/undo`, {});
  }

  resetGame(): Observable<GameState> {
    return this.http.post<GameState>(`${this.baseUrl}/game/reset`, {});
  }

  getScoreboard(): Observable<Scoreboard> {
    return this.http.get<Scoreboard>(`${this.baseUrl}/scoreboard`);
  }

  resetScoreboard(): Observable<Scoreboard> {
    return this.http.post<Scoreboard>(`${this.baseUrl}/scoreboard/reset`, {});
  }
}
