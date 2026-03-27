import { ComponentFixture, TestBed } from '@angular/core/testing';

import { SpForm } from './sp-form';

describe('SpForm', () => {
  let component: SpForm;
  let fixture: ComponentFixture<SpForm>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [SpForm]
    })
    .compileComponents();

    fixture = TestBed.createComponent(SpForm);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
