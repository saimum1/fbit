import { ComponentFixture, TestBed } from '@angular/core/testing';

import { MachineComplainForm } from './machine-complain-form';

describe('MachineComplainForm', () => {
  let component: MachineComplainForm;
  let fixture: ComponentFixture<MachineComplainForm>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [MachineComplainForm]
    })
    .compileComponents();

    fixture = TestBed.createComponent(MachineComplainForm);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
