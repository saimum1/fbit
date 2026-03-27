import { ComponentFixture, TestBed } from '@angular/core/testing';

import { Techdgm } from './techdgm';

describe('Techdgm', () => {
  let component: Techdgm;
  let fixture: ComponentFixture<Techdgm>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [Techdgm]
    })
    .compileComponents();

    fixture = TestBed.createComponent(Techdgm);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
