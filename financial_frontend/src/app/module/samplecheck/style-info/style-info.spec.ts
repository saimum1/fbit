import { ComponentFixture, TestBed } from '@angular/core/testing';

import { StyleInfo } from './style-info';

describe('StyleInfo', () => {
  let component: StyleInfo;
  let fixture: ComponentFixture<StyleInfo>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [StyleInfo]
    })
    .compileComponents();

    fixture = TestBed.createComponent(StyleInfo);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
