import { ComponentFixture, TestBed } from '@angular/core/testing';

import { Nocform } from './nocform';

describe('Nocform', () => {
  let component: Nocform;
  let fixture: ComponentFixture<Nocform>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [Nocform]
    })
    .compileComponents();

    fixture = TestBed.createComponent(Nocform);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
