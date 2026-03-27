import { ComponentFixture, TestBed } from '@angular/core/testing';

import { MachineRegister } from './machine-register';

describe('MachineRegister', () => {
  let component: MachineRegister;
  let fixture: ComponentFixture<MachineRegister>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [MachineRegister]
    })
    .compileComponents();

    fixture = TestBed.createComponent(MachineRegister);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
