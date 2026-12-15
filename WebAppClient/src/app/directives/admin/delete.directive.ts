import { Directive, ElementRef, EventEmitter, HostListener, Input, Output } from '@angular/core';
import { SpinnerType } from '../../base/base.component';
import { NgxSpinnerService } from 'ngx-spinner';

import { MatDialog } from '@angular/material/dialog';
import { DeleteDialogComponent, DeleteState } from '../../dialogs/delete-dialog/delete-dialog.component';
import { HttpClientService } from '../../services/common/http-client.service';
import { AlertifyService, MessageType, Position } from '../../services/admin/alertify.service';
import { HttpErrorResponse } from '@angular/common/http';
import { DialogService } from '../../services/common/dialog.service';

declare var $: any;

@Directive({
  selector: '[appDelete]',
  standalone: false
})
export class DeleteDirective {

  @Input() controller: string; // We send the 'controller' information here for wherever this directive will be used.
  @Output() callback: EventEmitter<any> = new EventEmitter(); // Delete Button CallBack Func to renew list after deleting

  constructor(
    private element: ElementRef,
    private httpClientService: HttpClientService,
    private spinner: NgxSpinnerService,
    private alertifyService: AlertifyService,
    readonly dialog: MatDialog,
    private dialogService: DialogService
  ) { }

  // DELETE
  @HostListener("click")
  async onclick() {

    this.dialogService.openDialog({
      componentType: DeleteDialogComponent,
      options: {
        width: '400px',
        height: '230px'
      },
      data: DeleteState.Yes,
      afterClosed: async () => {
        this.spinner.show(SpinnerType.BallAtom);
        const btn: HTMLButtonElement = this.element.nativeElement;
        const cell = btn.closest('td');
        //await this.productService.delete(btn.parentElement.id);
        this.httpClientService.delete({
          controller: this.controller
        }, cell.id).subscribe(data => {
          $(cell.parentElement).animate({
            left: '100%'
          }, 500, () => {
            $(cell.parentElement).fadeOut(100, () => {
              this.callback.emit();
              this.alertifyService.message("Item has been successfully deleted.", {
                dismissOthers: true,
                messageType: MessageType.Success,
                position: Position.TopRight
              })
            });
          });
          this.spinner.hide(SpinnerType.BallAtom);
        }, (errorResponse: HttpErrorResponse) => {
          this.spinner.hide(SpinnerType.BallAtom);
          this.alertifyService.message("An error occurred and 'item' could not be deleted.", {
            dismissOthers: true,
            messageType: MessageType.Error,
            position: Position.TopRight
          })
        });
      }
    });
  }
}
