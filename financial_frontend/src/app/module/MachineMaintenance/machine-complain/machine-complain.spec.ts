import { ComponentFixture, TestBed } from '@angular/core/testing';

import { MachineComplain } from './machine-complain';

describe('MachineComplain', () => {
  let component: MachineComplain;
  let fixture: ComponentFixture<MachineComplain>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [MachineComplain]
    })
    .compileComponents();

    fixture = TestBed.createComponent(MachineComplain);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
