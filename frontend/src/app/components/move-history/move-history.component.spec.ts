import { ComponentFixture, TestBed } from '@angular/core/testing';
import { MoveHistoryComponent } from './move-history.component';

describe('MoveHistoryComponent', () => {
  let fixture: ComponentFixture<MoveHistoryComponent>;
  let component: MoveHistoryComponent;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [MoveHistoryComponent]
    }).compileComponents();

    fixture = TestBed.createComponent(MoveHistoryComponent);
    component = fixture.componentInstance;
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  it('shows an empty message when there is no move history', () => {
    component.moveHistory = [];
    fixture.detectChanges();

    expect(fixture.nativeElement.querySelector('.empty')).toBeTruthy();
    expect(fixture.nativeElement.querySelectorAll('li').length).toBe(0);
  });

  it('lists each move with number, player and position', () => {
    component.moveHistory = [
      { moveNumber: 1, player: 'X', row: 0, col: 0 },
      { moveNumber: 2, player: 'O', row: 1, col: 1 }
    ];
    fixture.detectChanges();

    const items = fixture.nativeElement.querySelectorAll('li');
    expect(items.length).toBe(2);
    expect(items[0].textContent).toContain('#1');
    expect(items[0].textContent).toContain('Player X');
    expect(items[1].textContent).toContain('Row 1, Col 1');
  });
});
