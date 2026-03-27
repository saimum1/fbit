import { TestBed } from '@angular/core/testing';

import { MachineComplainService } from './machine-complain-service';

describe('MachineComplainService', () => {
  let service: MachineComplainService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(MachineComplainService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
