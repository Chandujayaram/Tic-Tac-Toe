import { ComponentFixture, TestBed } from '@angular/core/testing';
import { ModeSelectorComponent } from './mode-selector.component';

describe('ModeSelectorComponent', () => {
  let fixture: ComponentFixture<ModeSelectorComponent>;
  let component: ModeSelectorComponent;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ModeSelectorComponent]
    }).compileComponents();

    fixture = TestBed.createComponent(ModeSelectorComponent);
    component = fixture.componentInstance;
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  it('emits modeSelected when switching to a different mode', () => {
    component.selectedMode = 'TwoPlayer';
    fixture.detectChanges();
    spyOn(component.modeSelected, 'emit');

    component.selectMode('Computer');

    expect(component.modeSelected.emit).toHaveBeenCalledWith('Computer');
  });

  it('does not emit modeSelected when selecting the already-active mode', () => {
    component.selectedMode = 'TwoPlayer';
    fixture.detectChanges();
    spyOn(component.modeSelected, 'emit');

    component.selectMode('TwoPlayer');

    expect(component.modeSelected.emit).not.toHaveBeenCalled();
  });
});
