import { Component, OnInit } from '@angular/core';
import { FormGroup, FormBuilder, Validators } from '@angular/forms';
import { Observable, Subscription } from 'rxjs';
import { AuthService } from '../../services/auth.service';
import { first } from 'rxjs/operators';
import { ActivatedRoute, Router } from '@angular/router';
import { GeneratePasswordDto } from '../../models/generatePassword.model';
import { ToastrService } from 'ngx-toastr';


enum ErrorStates {
  NotSubmitted,
  HasError,
  NoError,
}

@Component({
  selector: 'app-forgot-password',
  templateUrl: './forgot-password.component.html',
  styleUrls: ['./forgot-password.component.scss'],
})
export class ForgotPasswordComponent implements OnInit {
  forgotPasswordForm: FormGroup;
  errorState: ErrorStates = ErrorStates.NotSubmitted;
  errorStates = ErrorStates;
  isLoading$: Observable<boolean>;
  generatePassword: GeneratePasswordDto = new GeneratePasswordDto();
  IsShowEmail: boolean;




  // private fields
  private unsubscribe: Subscription[] = []; // Read more: => https://brianflove.com/2016/12/11/anguar-2-unsubscribe-observables/
  showPassword = false;
  showConfirm = false;
  constructor(
    private fb: FormBuilder,
    private toastr: ToastrService,
    private router: Router,
    private authService: AuthService,
    private route: ActivatedRoute) {
    this.isLoading$ = this.authService.isLoading$;
  }

  ngOnInit(): void {
    this.initForm();
    this.IsShowEmail = false;

    this.route.queryParams.subscribe(params => {
      const email = params['email'];
      if (email) {
        console.log('Email from query param:', email);
        this.forgotPasswordForm.patchValue({ email }); // Dynamically update the form
      }
      console.log('Email from query param Final Value :', email);
    });

  }

  // convenience getter for easy access to form fields
  get f() {
    return this.forgotPasswordForm.controls;
  }

  initForm() {
    this.forgotPasswordForm = this.fb.group({
      email: [
        '', //Default to empty, not 'admin@demo.com'
        Validators.compose([Validators.required, Validators.email, Validators.minLength(3), Validators.maxLength(320),
        ]),
      ],
      otp: [''],
      password: [''],
      newPassword: [''],
    });
  }

  submit() {
    this.errorState = ErrorStates.NotSubmitted;

    if (this.f.otp.value != "" && this.f.password.value != "" && this.f.newPassword.value != "") {
      this.generatePassword.otp = this.f.otp.value;
      this.generatePassword.password = this.f.password.value;
      this.generatePassword.confPassword = this.f.newPassword.value;
      this.generatePassword.userName = this.f.email.value;

      const generatePasswordSubscribe = this.authService
        .resetPasswordWithOTP(this.generatePassword)
        .pipe(first())
        .subscribe((result: any) => {
          console.log('check the user subscriber', result);

          if (result.isSucceeded) {
            this.toastr.success(result.message);
            this.router.navigate(['/auth/login']);
          }
          else {
            this.toastr.error(result.message);
          }

        });
      this.unsubscribe.push(generatePasswordSubscribe);
    }
    else {

      console.log('for Transfer the emailId:', this.f.email.value);
      const forgotPasswordSubscr = this.authService
        .forgotPassword(this.f.email.value)
        .pipe(first())
        .subscribe((result: boolean) => {
          this.errorState = result ? ErrorStates.NoError : ErrorStates.HasError;
          this.IsShowEmail = true;
        });
      this.unsubscribe.push(forgotPasswordSubscr);
    }
  }
}
