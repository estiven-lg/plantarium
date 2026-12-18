import { ComponentFixture, TestBed } from '@angular/core/testing';
import { SeedsPaginationControl } from './seeds-pagination-control';

describe('SeedsPaginationControl', () => {
  let component: SeedsPaginationControl;
  let fixture: ComponentFixture<SeedsPaginationControl>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [SeedsPaginationControl],
    }).compileComponents();

    fixture = TestBed.createComponent(SeedsPaginationControl);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
