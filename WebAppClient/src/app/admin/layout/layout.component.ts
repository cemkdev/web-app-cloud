import { BreakpointObserver, Breakpoints } from '@angular/cdk/layout';
import { Component, computed, OnDestroy, OnInit, signal } from '@angular/core';
import { Subscription } from 'rxjs';
import { SignalRService } from '../../services/common/signalr.service';
import { ReceiveFunctions } from '../../constants/receive-functions';
import { HubUrls } from '../../constants/hub-urls';
import {
  AlertifyService,
  MessageType,
  Position,
} from '../../services/admin/alertify.service';

@Component({
  selector: 'app-layout',
  standalone: false,
  templateUrl: './layout.component.html',
  styleUrl: './layout.component.scss',
})
export class LayoutComponent implements OnInit, OnDestroy {
  collapsed = signal(false);
  isOverlayVisible = true;
  private layoutSubscription?: Subscription;

  constructor(
    private breakpointObserver: BreakpointObserver,
    private signalRService: SignalRService,
    private alertify: AlertifyService,
  ) {}

  onCollapseChange(collapseStatus: boolean) {
    this.collapsed.set(collapseStatus);
  }

  sidenavWidth = computed(() => (this.collapsed() ? 'auto' : 'auto'));

  get collapsedClass() {
    return this.collapsed() ? 'collapsed' : 'expanded';
  }

  ngOnInit(): void {
    this.signalRService.on(
      HubUrls.ProductHub,
      ReceiveFunctions.ProductAddedMessageReceiveFunction,
      (message) => {
        this.alertify.message(message, {
          messageType: MessageType.Notify,
          position: Position.TopRight,
        });
      },
    );

    this.signalRService.on(
      HubUrls.OrderHub,
      ReceiveFunctions.OrderAddedMessageReceiveFunction,
      (message) => {
        this.alertify.message(message, {
          messageType: MessageType.Notify,
          position: Position.TopCenter,
        });
      },
    );

    this.layoutSubscription = this.breakpointObserver
      .observe([Breakpoints.XSmall, Breakpoints.Small])
      .subscribe((result) => {
        if (result.matches) {
          this.collapsed.set(!this.collapsed());
          this.isOverlayVisible = true;
        } else {
          this.isOverlayVisible = false;
        }
      });
  }

  ngOnDestroy(): void {
    this.layoutSubscription?.unsubscribe();
    this.signalRService.stopAll();
  }
}
