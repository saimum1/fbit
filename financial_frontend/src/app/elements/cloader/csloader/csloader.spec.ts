import { ComponentFixture, TestBed } from '@angular/core/testing';

import { Csloader } from './csloader';

describe('Csloader', () => {
  let component: Csloader;
  let fixture: ComponentFixture<Csloader>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [Csloader]
    })
    .compileComponents();

    fixture = TestBed.createComponent(Csloader);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
