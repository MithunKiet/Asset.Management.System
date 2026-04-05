import { ChangeDetectorRef, Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { UserTrackingService } from 'src/app/services/signalR/user-tracking.service';

@Component({
  selector: 'app-active-users-list',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './active-users-list.component.html',
  styleUrl: './active-users-list.component.scss'
})
export class ActiveUsersListComponent implements OnInit {

  users: any[] = [];

  constructor(
    private userTrackingService: UserTrackingService,
    private cdr: ChangeDetectorRef
  ) { }

  ngOnInit(): void {
    this.userTrackingService.userList$.subscribe(list => {
      this.users = list;
      console.log("Active Users List:", this.users);
      this.cdr.detectChanges();
    });
  }

  getStatusClass(status: string): string {
    switch (status?.toLowerCase()) {
      case 'online': return 'online';
      case 'idle': return 'idle';
      default: return 'offline';
    }
  }
}

