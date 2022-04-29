import { TestBed } from '@angular/core/testing';

import { MatchQueryService } from './match-query.service';

describe('MatchQueryService', () => {
  let service: MatchQueryService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(MatchQueryService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
