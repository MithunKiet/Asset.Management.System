import { ChangeDetectorRef, Component, OnInit, OnDestroy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Subscription } from 'rxjs';
import { UserTrackingService } from 'src/app/services/signalR/user-tracking.service';

@Component({
  selector: 'app-active-users-widget',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './active-users-widget.component.html',
  styleUrl: './active-users-widget.component.scss'
})
export class ActiveUsersWidgetComponent implements OnInit, OnDestroy {

  online = 0;
  idle = 0;
  offline = 0;
  users: any[] = [];
  subscription?: Subscription;
  
  isLoading = true;
  lastSyncTime: Date = new Date();

  constructor(
    private cdr: ChangeDetectorRef,
    private userTrackingService: UserTrackingService) { }

  ngOnInit(): void {
    this.subscription = this.userTrackingService.userList$.subscribe(users => {
      this.calculateCounts(users);
    });
  }

  ngOnDestroy(): void {
    if (this.subscription) {
      this.subscription.unsubscribe();
    }
    // Requirement 8: Stop connection on component destroy/unmount
    this.userTrackingService.stopConnection();
  }

  calculateCounts(users: any[]) {
    // Artificial delay to see luxury skeleton loading removed if data pops instantly
    // but in a realtime system it's safe to just clear it immediately.
    this.isLoading = false;
    this.lastSyncTime = new Date();

    this.users = users.map(u => ({
        ...u,
        status: this.isOnline(u) ? 'online' : this.isIdle(u) ? 'idle' : 'offline'
    })).sort((a, b) => {
        const order: any = { 'online': 1, 'idle': 2, 'offline': 3 };
        return order[a.status] - order[b.status];
    });

    this.online = this.users.filter(u => u.status === 'online').length;
    this.idle = this.users.filter(u => u.status === 'idle').length;
    this.offline = this.users.filter(u => u.status === 'offline').length;
    this.cdr.detectChanges();
  }

  isOnline(user: any) {
    const diff = new Date().getTime() - new Date(user.lastActivityTime).getTime();
    return diff < 10000; // <10 sec
  }

  isIdle(user: any) {
    const diff = new Date().getTime() - new Date(user.lastActivityTime).getTime();
    return diff >= 10000 && diff < 30000; // 10-30 sec
  }

  isOffline(user: any) {
    const diff = new Date().getTime() - new Date(user.lastActivityTime).getTime();
    return diff >= 30000; // >30 sec
  }

  trackByUserId(index: number, user: any): string {
    return user.userId || user.email || user.userName || index.toString();
  }
}