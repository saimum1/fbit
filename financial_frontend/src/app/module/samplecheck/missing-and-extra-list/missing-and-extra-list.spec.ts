import { ComponentFixture, TestBed } from '@angular/core/testing';

import { MissingAndExtraList } from './missing-and-extra-list';

describe('MissingAndExtraList', () => {
  let component: MissingAndExtraList;
  let fixture: ComponentFixture<MissingAndExtraList>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [MissingAndExtraList]
    })
    .compileComponents();

    fixture = TestBed.createComponent(MissingAndExtraList);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
