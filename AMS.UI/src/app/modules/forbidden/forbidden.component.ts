// core/forbidden/forbidden.component.ts
import { ChangeDetectorRef, Component } from '@angular/core';
import { Router } from '@angular/router';
import { Location } from '@angular/common';
import { CommonModule } from '@angular/common';

type Lang = 'en' | 'hi';

@Component({
  selector: 'app-forbidden',
  standalone: true,
  imports: [CommonModule],

  template: `
  <section class="forbidden-wrap d-flex align-items-center">
    <div class="container">
      <div class="row justify-content-center">
        <div class="col-12 col-md-10 col-lg-7">
          <div class="card shadow-sm border-0 rounded-3">
            <div class="card-body p-4 p-md-5">

              <div class="d-flex justify-content-end" aria-label="Language switch">
                <div class="btn-group btn-group-sm" role="group">
                 <button
                  type="button"
                  class="btn"
                  [ngClass]="selectedLang==='en' ? 'btn-primary' : 'btn-outline-primary'"
                  [attr.aria-pressed]="selectedLang==='en' ? 'true' : 'false'"
                  (click)="setLang('en')">
                  EN
                </button>

                <button
                  type="button"
                  class="btn"
                  [ngClass]="selectedLang==='hi' ? 'btn-primary' : 'btn-outline-primary'"
                  [attr.aria-pressed]="selectedLang==='hi' ? 'true' : 'false'"
                  (click)="setLang('hi')">
                  HI
                </button>

                </div>
              </div>

              <div class="text-center">
                <div class="icon-circle mx-auto mb-4" aria-hidden="true">
                  <span class="icon-lock">🔒</span>
                </div>

                <h1 class="display-5 fw-semibold mb-1">403</h1>
                <h2 class="h4 text-body-secondary mb-3">
                  {{ TEXT[selectedLang].accessDenied }}
                </h2>
                <img [hidden]="true" src="./assets/media/assets/chalaJaa.jpg" class="img-fixed"  alt="Printer Image" />

                <p class="text-secondary mb-4">
                  {{ TEXT[selectedLang].message }}
                </p>
                <div class="d-flex flex-wrap gap-2 justify-content-center">
                  <button type="button" class="btn btn-primary" (click)="goHome()">
                    {{ TEXT[selectedLang].goHome }}
                  </button>
                  <button type="button" class="btn btn-outline-secondary" (click)="goBack()">
                    {{ TEXT[selectedLang].goBack }}
                  </button>
                  <button type="button" class="btn btn-outline-dark" (click)="contact()">
                    {{ TEXT[selectedLang].contact }}
                  </button>
                </div>

                <div class="mt-4 small text-body-tertiary">
                  Ref: <span class="badge text-bg-light">{{ refId }}</span>
                </div>
              </div>

            </div>
          </div>

          <div class="text-center mt-3 small text-body-tertiary">
            {{ TEXT[selectedLang].hint }}
          </div>
        </div>
      </div>
    </div>
  </section>
  `,
  styles: [`
    .forbidden-wrap {
      min-height: 70dvh;
      background:
        radial-gradient(1200px 400px at -10% -20%, rgba(13,110,253,.06), transparent 60%),
        radial-gradient(1200px 400px at 110% 120%, rgba(13,110,253,.06), transparent 60%),
        linear-gradient(180deg, #f8f9fa 0%, #ffffff 100%);
    }
    .icon-circle {
      width: 72px; height: 72px;
      border-radius: 50%;
      display: grid; place-items: center;
      background: #f1f3f5;
    }
    .icon-lock { font-size: 32px; line-height: 1; }
    .img-fixed {
      width: 280px;
      height: auto;
      object-fit: cover;
    }

  `]
  
})
export class ForbiddenComponent {
  selectedLang: Lang = 'en'; // default to English (toggle to 'hi' for Hindi)
  refId = '403-' + Math.random().toString(36).slice(2, 8).toUpperCase();

  // Text dictionary
  readonly TEXT: Record<Lang, any> = {
    en: {
      accessDenied: 'Access denied',
      message: 'You don’t have permission to access this page. If you believe this is a mistake, please contact your administrator.',
      goHome: 'Go to Dashboard',
      goBack: 'Go Back',
      contact: 'Contact Admin',
      hint: 'If you continue to see this message, try signing out and signing back in.'
    },
    hi: {
      accessDenied: 'प्रवेश निषिद्ध',
      message: 'आपको इस पेज तक पहुंच की अनुमति नहीं है। यदि यह गलती लगती है, तो कृपया अपने व्यवस्थापक से संपर्क करें।',
      goHome: 'डैशबोर्ड पर जाएँ',
      goBack: 'वापस जाएँ',
      contact: 'प्रशासक से संपर्क करें',
      hint: 'यदि यह संदेश बार-बार दिख रहा है, तो साइन-आउट करके फिर से साइन-इन करें।'
    }
  };

  constructor(private router: Router, private location: Location, private cdr: ChangeDetectorRef,
  ) { }

  setLang(lang: Lang) { this.selectedLang = lang; this.cdr.detectChanges(); }

  goHome() { this.router.navigateByUrl('/dashboard'); }
  goBack() { history.length > 1 ? this.location.back() : this.router.navigateByUrl('/dashboard'); }
  contact() {
    window.location.href = 'mailto:tarun.sain@haierindia.com?subject=Access%20Request%20(' + this.refId + ')';
  }
}
