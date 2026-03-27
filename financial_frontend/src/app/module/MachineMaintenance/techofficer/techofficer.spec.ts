import { ComponentFixture, TestBed } from '@angular/core/testing';

import { Techofficer } from './techofficer';

describe('Techofficer', () => {
  let component: Techofficer;
  let fixture: ComponentFixture<Techofficer>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [Techofficer]
    })
    .compileComponents();

    fixture = TestBed.createComponent(Techofficer);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
