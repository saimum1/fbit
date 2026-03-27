import { ComponentFixture, TestBed } from '@angular/core/testing';

import { SampleHome } from './sample-home';

describe('SampleHome', () => {
  let component: SampleHome;
  let fixture: ComponentFixture<SampleHome>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [SampleHome]
    })
    .compileComponents();

    fixture = TestBed.createComponent(SampleHome);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
