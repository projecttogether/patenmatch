import { ComponentFixture, TestBed } from '@angular/core/testing';

import { QaNotContactedDetailsComponent } from './qa-not-contacted-details.component';

describe('QaNotContactedDetailsComponent', () => {
  let component: QaNotContactedDetailsComponent;
  let fixture: ComponentFixture<QaNotContactedDetailsComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ QaNotContactedDetailsComponent ]
    })
    .compileComponents();

    fixture = TestBed.createComponent(QaNotContactedDetailsComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
