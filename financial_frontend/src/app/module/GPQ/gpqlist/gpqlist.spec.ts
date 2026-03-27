import { ComponentFixture, TestBed } from '@angular/core/testing';

import { Gpqlist } from './gpqlist';

describe('Gpqlist', () => {
  let component: Gpqlist;
  let fixture: ComponentFixture<Gpqlist>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [Gpqlist]
    })
    .compileComponents();

    fixture = TestBed.createComponent(Gpqlist);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
