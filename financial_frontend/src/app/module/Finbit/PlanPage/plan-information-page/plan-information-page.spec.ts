import { ComponentFixture, TestBed } from '@angular/core/testing';

import { PlanInformationPage } from './plan-information-page';

describe('PlanInformationPage', () => {
  let component: PlanInformationPage;
  let fixture: ComponentFixture<PlanInformationPage>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [PlanInformationPage]
    })
    .compileComponents();

    fixture = TestBed.createComponent(PlanInformationPage);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
