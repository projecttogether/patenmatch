import { Component, EventEmitter, Input, OnInit, Output } from '@angular/core';

@Component({
  selector: 'app-prompt-modal',
  templateUrl: './prompt-modal.component.html',
  styleUrls: ['./prompt-modal.component.scss']
})
export class PromptModalComponent implements OnInit {
  @Input()
  title: string = '';

  @Input()
  text: string = '';

  @Input()
  button1Text: string = '';

  @Input()
  button2Text: string = '';

  @Output()
  button1Click = new EventEmitter<void>();

  @Output()
  button2Click = new EventEmitter<void>();

  constructor() { }

  ngOnInit(): void {
  }

  button1() {
    this.button1Click.emit();
  }

  button2() {
    this.button2Click.emit();
  }

}
