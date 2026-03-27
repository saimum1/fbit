import { ComponentFixture, TestBed } from '@angular/core/testing';

import { Userrolelist } from './userrolelist';

describe('Userrolelist', () => {
  let component: Userrolelist;
  let fixture: ComponentFixture<Userrolelist>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [Userrolelist]
    })
    .compileComponents();

    fixture = TestBed.createComponent(Userrolelist);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
