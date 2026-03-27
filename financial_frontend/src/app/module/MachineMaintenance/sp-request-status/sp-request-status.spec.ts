import { ComponentFixture, TestBed } from '@angular/core/testing';
import { SpRequestStatusComponent } from './sp-request-status';

describe('SpRequestStatusComponent', () => {
  let component: SpRequestStatusComponent;
  let fixture: ComponentFixture<SpRequestStatusComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [SpRequestStatusComponent]
    }).compileComponents();

    fixture = TestBed.createComponent(SpRequestStatusComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
