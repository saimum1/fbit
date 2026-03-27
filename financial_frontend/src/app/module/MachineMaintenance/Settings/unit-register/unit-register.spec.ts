import { ComponentFixture, TestBed } from '@angular/core/testing';

import { UnitRegister } from './unit-register';

describe('UnitRegister', () => {
  let component: UnitRegister;
  let fixture: ComponentFixture<UnitRegister>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [UnitRegister]
    })
    .compileComponents();

    fixture = TestBed.createComponent(UnitRegister);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
