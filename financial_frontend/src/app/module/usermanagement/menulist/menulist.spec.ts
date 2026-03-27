import { ComponentFixture, TestBed } from '@angular/core/testing';

import { Menulist } from './menulist';

describe('Menulist', () => {
  let component: Menulist;
  let fixture: ComponentFixture<Menulist>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [Menulist]
    })
    .compileComponents();

    fixture = TestBed.createComponent(Menulist);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
