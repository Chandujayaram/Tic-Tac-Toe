import { ComponentFixture, TestBed } from '@angular/core/testing';
import { ScoreboardComponent } from './scoreboard.component';

describe('ScoreboardComponent', () => {
  let fixture: ComponentFixture<ScoreboardComponent>;
  let component: ScoreboardComponent;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ScoreboardComponent]
    }).compileComponents();

    fixture = TestBed.createComponent(ScoreboardComponent);
    component = fixture.componentInstance;
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  it('displays the provided scoreboard values', () => {
    component.scoreboard = { xWins: 3, oWins: 1, draws: 2 };
    fixture.detectChanges();

    const values = fixture.nativeElement.querySelectorAll('.value');
    expect(values[0].textContent.trim()).toBe('3');
    expect(values[1].textContent.trim()).toBe('1');
    expect(values[2].textContent.trim()).toBe('2');
  });

  it('emits resetScoreboard when the reset button is clicked', () => {
    fixture.detectChanges();
    spyOn(component.resetScoreboard, 'emit');

    const button: HTMLButtonElement = fixture.nativeElement.querySelector('.reset-scoreboard-btn');
    button.click();

    expect(component.resetScoreboard.emit).toHaveBeenCalled();
  });
});
