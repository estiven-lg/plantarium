import { ComponentFixture, TestBed } from '@angular/core/testing';
import { SeedsSearchControl } from './seeds-search-control';
import { provideRouter } from '@angular/router';

describe('SeedsSearchControl', () => {
  let component: SeedsSearchControl;
  let fixture: ComponentFixture<SeedsSearchControl>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [SeedsSearchControl],
      providers: [provideRouter([])],
    }).compileComponents();

    fixture = TestBed.createComponent(SeedsSearchControl);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
