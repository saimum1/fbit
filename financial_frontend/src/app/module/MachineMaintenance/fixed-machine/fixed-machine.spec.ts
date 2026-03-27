import { ComponentFixture, TestBed } from '@angular/core/testing';

import { FixedMachine } from './fixed-machine';

describe('FixedMachine', () => {
  let component: FixedMachine;
  let fixture: ComponentFixture<FixedMachine>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [FixedMachine]
    })
    .compileComponents();

    fixture = TestBed.createComponent(FixedMachine);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
