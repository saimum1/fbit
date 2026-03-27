import { ComponentFixture, TestBed } from '@angular/core/testing';

import { Storeofficer } from './storeofficer';

describe('Storeofficer', () => {
  let component: Storeofficer;
  let fixture: ComponentFixture<Storeofficer>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [Storeofficer]
    })
    .compileComponents();

    fixture = TestBed.createComponent(Storeofficer);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
