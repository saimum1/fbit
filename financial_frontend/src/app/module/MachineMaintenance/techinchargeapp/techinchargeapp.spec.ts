import { ComponentFixture, TestBed } from '@angular/core/testing';

import { Techinchargeapp } from './techinchargeapp';

describe('Techinchargeapp', () => {
  let component: Techinchargeapp;
  let fixture: ComponentFixture<Techinchargeapp>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [Techinchargeapp]
    })
    .compileComponents();

    fixture = TestBed.createComponent(Techinchargeapp);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
