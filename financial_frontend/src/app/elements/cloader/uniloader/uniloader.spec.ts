import { ComponentFixture, TestBed } from '@angular/core/testing';

import { Uniloader } from './uniloader';

describe('Uniloader', () => {
  let component: Uniloader;
  let fixture: ComponentFixture<Uniloader>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [Uniloader]
    })
    .compileComponents();

    fixture = TestBed.createComponent(Uniloader);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
