import { ComponentFixture, TestBed } from '@angular/core/testing';

import { WaitingMachine } from './waiting-machine';

describe('WaitingMachine', () => {
  let component: WaitingMachine;
  let fixture: ComponentFixture<WaitingMachine>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [WaitingMachine]
    })
    .compileComponents();

    fixture = TestBed.createComponent(WaitingMachine);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
