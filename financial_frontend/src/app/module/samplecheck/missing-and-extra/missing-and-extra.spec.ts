import { ComponentFixture, TestBed } from '@angular/core/testing';

import { MissingAndExtra } from './missing-and-extra';

describe('MissingAndExtra', () => {
  let component: MissingAndExtra;
  let fixture: ComponentFixture<MissingAndExtra>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [MissingAndExtra]
    })
    .compileComponents();

    fixture = TestBed.createComponent(MissingAndExtra);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
