import { ComponentFixture, TestBed } from '@angular/core/testing';

import { StyleSearch } from './style-search';

describe('StyleSearch', () => {
  let component: StyleSearch;
  let fixture: ComponentFixture<StyleSearch>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [StyleSearch]
    })
    .compileComponents();

    fixture = TestBed.createComponent(StyleSearch);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
