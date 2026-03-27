import { ComponentFixture, TestBed } from '@angular/core/testing';

import { Productionmanager } from './productionmanager';

describe('Productionmanager', () => {
  let component: Productionmanager;
  let fixture: ComponentFixture<Productionmanager>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [Productionmanager]
    })
    .compileComponents();

    fixture = TestBed.createComponent(Productionmanager);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
