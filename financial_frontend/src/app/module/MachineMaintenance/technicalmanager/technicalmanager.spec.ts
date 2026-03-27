import { ComponentFixture, TestBed } from '@angular/core/testing';

import { Technicalmanager } from './technicalmanager';

describe('Technicalmanager', () => {
  let component: Technicalmanager;
  let fixture: ComponentFixture<Technicalmanager>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [Technicalmanager]
    })
    .compileComponents();

    fixture = TestBed.createComponent(Technicalmanager);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
