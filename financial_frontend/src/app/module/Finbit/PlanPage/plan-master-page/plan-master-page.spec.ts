import { ComponentFixture, TestBed } from '@angular/core/testing';

import { PlanMasterPage } from './plan-master-page';

describe('PlanMasterPage', () => {
  let component: PlanMasterPage;
  let fixture: ComponentFixture<PlanMasterPage>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [PlanMasterPage]
    })
    .compileComponents();

    fixture = TestBed.createComponent(PlanMasterPage);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
