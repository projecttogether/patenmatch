import { ComponentFixture, TestBed } from '@angular/core/testing';

import { MatchQueryComponent } from './match-query.component';

describe('MatchQueryComponent', () => {
  let component: MatchQueryComponent;
  let fixture: ComponentFixture<MatchQueryComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ MatchQueryComponent ]
    })
    .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(MatchQueryComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
