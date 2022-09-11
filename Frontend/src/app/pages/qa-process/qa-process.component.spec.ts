import { ComponentFixture, TestBed } from '@angular/core/testing';

import { QaProcessComponent } from './qa-process.component';

describe('QaProcessComponent', () => {
  let component: QaProcessComponent;
  let fixture: ComponentFixture<QaProcessComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ QaProcessComponent ]
    })
    .compileComponents();

    fixture = TestBed.createComponent(QaProcessComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
