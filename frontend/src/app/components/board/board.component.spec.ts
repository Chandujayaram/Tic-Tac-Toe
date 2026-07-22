import { ComponentFixture, TestBed } from '@angular/core/testing';
import { BoardComponent } from './board.component';

describe('BoardComponent', () => {
  let fixture: ComponentFixture<BoardComponent>;
  let component: BoardComponent;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [BoardComponent]
    }).compileComponents();

    fixture = TestBed.createComponent(BoardComponent);
    component = fixture.componentInstance;
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  it('emits cellClicked for a valid (empty, non-disabled) cell', () => {
    component.board = new Array(9).fill(null);
    component.disabled = false;
    fixture.detectChanges();

    spyOn(component.cellClicked, 'emit');
    component.onCellClick(0);

    expect(component.cellClicked.emit).toHaveBeenCalledWith(0);
  });

  it('does not emit cellClicked for an already-occupied cell', () => {
    component.board = ['X', null, null, null, null, null, null, null, null];
    component.disabled = false;
    fixture.detectChanges();

    spyOn(component.cellClicked, 'emit');
    component.onCellClick(0);

    expect(component.cellClicked.emit).not.toHaveBeenCalled();
  });

  it('does not emit cellClicked when the board is disabled', () => {
    component.board = new Array(9).fill(null);
    component.disabled = true;
    fixture.detectChanges();

    spyOn(component.cellClicked, 'emit');
    component.onCellClick(0);

    expect(component.cellClicked.emit).not.toHaveBeenCalled();
  });

  it('renders the mark for a filled cell', () => {
    component.board = ['X', null, null, null, null, null, null, null, null];
    fixture.detectChanges();

    const cells = fixture.nativeElement.querySelectorAll('.cell');
    expect(cells[0].textContent.trim()).toBe('X');
  });

  it('applies the winning class only to winning cells', () => {
    component.board = ['X', 'X', 'X', null, null, null, null, null, null];
    component.winningCells = [0, 1, 2];
    fixture.detectChanges();

    const cells = fixture.nativeElement.querySelectorAll('.cell');
    expect(cells[0].classList).toContain('winning');
    expect(cells[1].classList).toContain('winning');
    expect(cells[2].classList).toContain('winning');
    expect(cells[3].classList).not.toContain('winning');
  });

  it('disables all cell buttons when disabled is true', () => {
    component.board = new Array(9).fill(null);
    component.disabled = true;
    fixture.detectChanges();

    const cells: NodeListOf<HTMLButtonElement> = fixture.nativeElement.querySelectorAll('.cell');
    cells.forEach((cell) => expect(cell.disabled).toBeTrue());
  });
});
