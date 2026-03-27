import { ComponentFixture, TestBed } from '@angular/core/testing';

import { Landingdashboard } from './landingdashboard';

describe('Landingdashboard', () => {
  let component: Landingdashboard;
  let fixture: ComponentFixture<Landingdashboard>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [Landingdashboard]
    })
    .compileComponents();

    fixture = TestBed.createComponent(Landingdashboard);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
