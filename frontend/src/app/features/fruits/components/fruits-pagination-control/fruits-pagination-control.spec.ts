import { ComponentFixture, TestBed } from '@angular/core/testing';
import { FruitsPaginationControl } from './fruits-pagination-control';

describe('FruitsPaginationControl', () => {
  let component: FruitsPaginationControl;
  let fixture: ComponentFixture<FruitsPaginationControl>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [FruitsPaginationControl],
    }).compileComponents();

    fixture = TestBed.createComponent(FruitsPaginationControl);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
