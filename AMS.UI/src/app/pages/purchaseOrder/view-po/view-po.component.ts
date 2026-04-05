import { ChangeDetectorRef, Component, OnInit } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { ToastrService } from 'ngx-toastr';
import { DataEncryptionService } from 'src/app/services/shared/data-encryption.service';
import { TransactionService } from 'src/app/services/transaction/transaction.service';

@Component({
  selector: 'app-view-po',
  templateUrl: './view-po.component.html',
  styleUrl: './view-po.component.scss'
})
export class ViewPoComponent  implements OnInit {
  purchaseOrderNumber:string = '';
    PoAcknowledgeDetails: any = null;
   //paginatedData: { content: any[] }[] = [];

  isHeader: boolean = true;
  isFooter: boolean = true;
  poDetails = {
   
    poDate: new Date(),
  
    poPolicy: 'Payment will be made within 30 days#All items must be as per specification#Late delivery will attract penalty',
   
  };

  paginatedData = [
    {
      content: [
        { descriptions: 'Standard delivery terms apply.' },
        { descriptions: 'Warranty for 1 year included.' }
      ]
    }
  ];

  companyInfo = {
    name: 'Haier Appliances (India) Pvt. Limited',
    cin: 'CIN: U29300DL2003PTC119367',
    addressLine1: 'Regd. Office: Building No -1, Okhla Industrial Estate, Phase III, New Delhi - 110020',
    addressLine2: 'Corp. Office: Plot No H-6, DMIC Integrated Industrial Township, Greater Noida, UP - 201308',
    contact: 'Tel: 011-39496000 | Email: info@haierindia.com'
  };
constructor(private route: ActivatedRoute, private encryption: DataEncryptionService,private toastr: ToastrService,
  private cdr: ChangeDetectorRef,private transactionService: TransactionService,
) {}
ngOnInit(): void {
  this.handleQueryParams();
}


private handleQueryParams(): void {
    this.route.queryParams.subscribe(params => {
      const encryptedParam = params['data'];

      if (!encryptedParam) return;

      const decryptedData = this.encryption.decryptData(encryptedParam);

      if (decryptedData === null) {
        this.toastr.error('Data could not be tampered with', 'Validation Error');
        this.cdr.detectChanges();
        return;
      }

      this.purchaseOrderNumber = decryptedData.split('#')[0];

      if (this.purchaseOrderNumber) {
       // this.genrateAssetQRCodeBySerialNumber(this.serialNumber);
        this.getAssetAcknowledgeDetails(this.purchaseOrderNumber);
      }

      this.cdr.detectChanges();
      console.log('Decrypted Serial Number:', decryptedData);
    });
  }

    getAssetAcknowledgeDetails(purchaseOrderNumber: string): void {
  this.transactionService.fetchPOAcknowledgeDetails(purchaseOrderNumber).subscribe({
    next: (response: any) => {
      this.PoAcknowledgeDetails = response.data;
console.log(response.data);
      // ✅ Move pagination logic here
      const termsPerPage = 10;
      const terms = this.PoAcknowledgeDetails.termAndConditions || [];

      this.paginatedData = []; // clear old data
      for (let i = 0; i < terms.length; i += termsPerPage) {
        this.paginatedData.push({
          content: terms.slice(i, i + termsPerPage)
        });
      }

      this.cdr.detectChanges();
    },
    error: () => this.toastr.error('Data could not be tampered with', 'Validation Error')
  });
}


// getFormattedDate(date: string): string {
//   return new Date(date).toLocaleDateString('en-IN', {
//     year: 'numeric', month: 'short', day: 'numeric'
//   });
// }

  // printPage(): void {
   
  //   window.print();
  // }

   getFormattedDate(date: Date | string): string {
    if (!date) return '';
    const d = new Date(date);
    return d.toLocaleDateString('en-GB', { day: '2-digit', month: 'short', year: 'numeric' });
  }

  printPage(): void {
   console.log('Calling print after 500ms');
  if (!this.PoAcknowledgeDetails?.purchaseheader) return;

  setTimeout(() => {
    window.print();
  }, 500); // delay to allow rendering
  }

  getFormattedAddress(): string {
  return this.PoAcknowledgeDetails.vendorAddress?.replace(/, /g, '<br>') || '';
}

getFormattedPhone(): string {
  return this.PoAcknowledgeDetails.vendorNumber?.replace(/\D/g, '') || '';
}

getPolicyList(): string[] {
  return this.poDetails.poPolicy ? this.poDetails.poPolicy.split('#') : [];
}
}
