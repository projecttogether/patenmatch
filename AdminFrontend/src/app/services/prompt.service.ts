import { Injectable } from '@angular/core';
import { Overlay } from '@angular/cdk/overlay';
import { ComponentPortal } from '@angular/cdk/portal';

import { PromptModalComponent } from '../components/prompt-modal/prompt-modal.component';

/**
 * Prompt result enum
 */
export enum PromptResult {
  Button1,
  Button2
}

/**
 * Controls opening and processing a prompt modal
 */
@Injectable({
  providedIn: 'root'
})
export class PromptService {

  constructor(private overlay: Overlay) { }

  /**
   * Shows a new prompt
   * @param title Short title
   * @param text Long text
   * @param button1 Left button caption
   * @param button2 Right button caption
   * @returns Asynchronously returns which button was clicked
   */
  showPrompt(title: string, text: string, button1: string = 'Ja', button2: string = 'Nein') {
    const overlayRef = this.overlay.create();
    const modalPortal = new ComponentPortal(PromptModalComponent);
    const componentRef = overlayRef.attach(modalPortal);

    componentRef.instance.title = title;
    componentRef.instance.text = text;
    componentRef.instance.button1Text = button1;
    componentRef.instance.button2Text = button2;

    return new Promise<PromptResult>(resolve => {
      const closeAndResolve = (result: PromptResult) => {
        overlayRef.dispose();
        resolve(result);
      }

      componentRef.instance.button1Click.subscribe(() => closeAndResolve(PromptResult.Button1));
      componentRef.instance.button2Click.subscribe(() => closeAndResolve(PromptResult.Button2));
    });
  }
}
