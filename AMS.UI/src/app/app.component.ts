import { ChangeDetectionStrategy, Component, OnInit } from '@angular/core';
import { Input } from '@angular/core';
import { TranslationService } from './modules/i18n';
// language list
import { locale as enLang } from './modules/i18n/vocabs/en';
import { locale as chLang } from './modules/i18n/vocabs/ch';
import { locale as esLang } from './modules/i18n/vocabs/es';
import { locale as jpLang } from './modules/i18n/vocabs/jp';
import { locale as deLang } from './modules/i18n/vocabs/de';
import { locale as frLang } from './modules/i18n/vocabs/fr';
import { ThemeModeService } from './_metronic/partials/layout/theme-mode-switcher/theme-mode.service';
import { UserTrackingService } from './services/signalR/user-tracking.service';
import { environment } from 'src/environments/environment';
import { AuthModel } from './modules/auth/models/auth.model';

@Component({
  // tslint:disable-next-line:component-selector
  // eslint-disable-next-line @angular-eslint/component-selector
  selector: 'body[root]',
  templateUrl: './app.component.html',
  styleUrls: ['./app.component.scss'],
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class AppComponent implements OnInit {
  private authLocalStorageToken = `${environment.appVersion}-${environment.USERDATA_KEY}`;

  @Input() modalConfig: any; // Ensure this property exists
  constructor(
    private translationService: TranslationService,
    private modeService: ThemeModeService,
    private userTrackingService: UserTrackingService
  ) {
    // register translations
    this.translationService.loadTranslations(
      enLang,
      chLang,
      esLang,
      jpLang,
      deLang,
      frLang
    );
  }

  ngOnInit() {
    // const token = this.getToken();
    // if (token) {
    //   this.userTrackingService.startConnection(token);
    // }
    this.modeService.init();

  }
  // //#region 🔹 Token & Claims
  // public getToken(): string | null {
  //   const auth = this.getAuthFromLocalStorage();
  //   return auth?.authToken || null;
  // }

  // private getAuthFromLocalStorage(): AuthModel | undefined {
  //   try {
  //     const lsValue = localStorage.getItem(this.authLocalStorageToken);
  //     return lsValue ? (JSON.parse(lsValue) as AuthModel) : undefined;
  //   } catch (error) {
  //     console.error(error);
  //     return undefined;
  //   }
  // }
}
