import { ComponentFixture, TestBed } from '@angular/core/testing';

import { Createpermission } from './createpermission';

describe('Createpermission', () => {
  let component: Createpermission;
  let fixture: ComponentFixture<Createpermission>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [Createpermission]
    })
    .compileComponents();

    fixture = TestBed.createComponent(Createpermission);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
