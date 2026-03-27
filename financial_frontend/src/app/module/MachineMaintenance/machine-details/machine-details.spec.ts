import { ComponentFixture, TestBed } from '@angular/core/testing';

import {MachineDetails as MachineDetailsComponent } from './machine-details';

describe('MachineDetails', () => {
  let component: MachineDetailsComponent;
  let fixture: ComponentFixture<MachineDetailsComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [MachineDetailsComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(MachineDetailsComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
