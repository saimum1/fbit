import { ComponentFixture, TestBed } from '@angular/core/testing';

import { Createmenu } from './createmenu';

describe('Createmenu', () => {
  let component: Createmenu;
  let fixture: ComponentFixture<Createmenu>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [Createmenu]
    })
    .compileComponents();

    fixture = TestBed.createComponent(Createmenu);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
