import { ComponentFixture, TestBed } from '@angular/core/testing';

import { SpReceivingStatus } from './sp-receiving-status';

describe('SpReceivingStatus', () => {
  let component: SpReceivingStatus;
  let fixture: ComponentFixture<SpReceivingStatus>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [SpReceivingStatus]
    })
    .compileComponents();

    fixture = TestBed.createComponent(SpReceivingStatus);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
