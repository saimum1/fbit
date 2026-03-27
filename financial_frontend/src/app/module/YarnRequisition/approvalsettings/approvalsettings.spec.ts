import { ComponentFixture, TestBed } from '@angular/core/testing';

import { Approvalsettings } from './approvalsettings';

describe('Approvalsettings', () => {
  let component: Approvalsettings;
  let fixture: ComponentFixture<Approvalsettings>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [Approvalsettings]
    })
    .compileComponents();

    fixture = TestBed.createComponent(Approvalsettings);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
