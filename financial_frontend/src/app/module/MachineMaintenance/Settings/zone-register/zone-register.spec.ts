import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ZoneRegister } from './zone-register';

describe('ZoneRegister', () => {
  let component: ZoneRegister;
  let fixture: ComponentFixture<ZoneRegister>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ZoneRegister]
    })
    .compileComponents();

    fixture = TestBed.createComponent(ZoneRegister);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
