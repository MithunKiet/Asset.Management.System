import { ChangeDetectorRef, Component } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { TransactionService } from 'src/app/services/transaction/transaction.service';

@Component({
  selector: 'app-it-consumable-issue',
  templateUrl: './it-consumable-issue.component.html',
  styleUrl: './it-consumable-issue.component.scss'
})
export class ItConsumableIssueComponent {

  public userAssetTransactionHistory: any;
  public today = new Date();
  constructor(
    private route: ActivatedRoute,
    private transactionService: TransactionService,
    private cdr: ChangeDetectorRef,
  ) { }


  ngOnInit(): void {
    this.route.queryParams.subscribe(params => {
      const requestId = params['data'];
      if (requestId) {
        this.loadAssetTransactionHistory(requestId);
      }
    });
  }


  public loadAssetTransactionHistory(requestId: string): void {
    this.transactionService.GetAccessoryAllocationDetails(requestId).subscribe({
      next: (response) => {
        if (response?.data) {
          this.userAssetTransactionHistory = response.data;
          this.cdr.detectChanges();
        }
      },
      error: (err) => console.error('Error fetching department asset code:', err),
    });
  }

  public printForm(): void {
    window.print();
  }
}
