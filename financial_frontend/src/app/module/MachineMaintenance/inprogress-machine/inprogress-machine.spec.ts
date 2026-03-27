import { ComponentFixture, TestBed } from '@angular/core/testing';

import { InProgressMachine as InprogressMachine } from './inprogress-machine';

describe('InprogressMachine', () => {
  let component: InprogressMachine;
  let fixture: ComponentFixture<InprogressMachine>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [InprogressMachine]
    })
    .compileComponents();

    fixture = TestBed.createComponent(InprogressMachine);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
