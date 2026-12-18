import { ComponentFixture, TestBed } from '@angular/core/testing';
import { PlantsPaginationControl } from './plants-pagination-control';

describe('PlantsPaginationControl', () => {
  let component: PlantsPaginationControl;
  let fixture: ComponentFixture<PlantsPaginationControl>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [PlantsPaginationControl],
    }).compileComponents();

    fixture = TestBed.createComponent(PlantsPaginationControl);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
