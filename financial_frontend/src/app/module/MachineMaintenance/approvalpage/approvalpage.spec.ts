import { ComponentFixture, TestBed } from '@angular/core/testing';

import { Approvalpage } from './approvalpage';

describe('Approvalpage', () => {
  let component: Approvalpage;
  let fixture: ComponentFixture<Approvalpage>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [Approvalpage]
    })
    .compileComponents();

    fixture = TestBed.createComponent(Approvalpage);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
