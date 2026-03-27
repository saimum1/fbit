import { ComponentFixture, TestBed } from '@angular/core/testing';

import { Nocpendinglist } from './nocpendinglist';

describe('Nocpendinglist', () => {
  let component: Nocpendinglist;
  let fixture: ComponentFixture<Nocpendinglist>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [Nocpendinglist]
    })
    .compileComponents();

    fixture = TestBed.createComponent(Nocpendinglist);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
