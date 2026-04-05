import { Injectable, OnDestroy } from '@angular/core';
import { Observable, BehaviorSubject, of, Subscription, ReplaySubject } from 'rxjs';
import { map, catchError, switchMap, finalize } from 'rxjs/operators';
import { UserModel } from '../models/user.model';
import { AuthModel } from '../models/auth.model';
import { AuthHTTPService } from './auth-http';
import { environment } from 'src/environments/environment';
import { Router } from '@angular/router';
import { AppSetting } from '../models/appSettings';
import { GeneratePasswordDto } from '../models/generatePassword.model';
import { JwtHelperService } from '@auth0/angular-jwt';
import { UserRole } from 'src/app/models/enums/user-role.enum';

export type UserType = UserModel | undefined;

@Injectable({
  providedIn: 'root',
})
export class AuthService implements OnDestroy {
  //#region 🔹 Private fields
  private unsubscribe: Subscription[] = [];
  private authLocalStorageToken = `${environment.appVersion}-${environment.USERDATA_KEY}`;
  private currentUserSource = new ReplaySubject<UserType>(1);
  //#endregion

  //#region 🔹 Public fields
  currentUser1$ = this.currentUserSource.asObservable();
  currentUser$: Observable<UserType>;
  isLoading$: Observable<boolean>;
  currentUserSubject: BehaviorSubject<UserType>;
  isLoadingSubject: BehaviorSubject<boolean>;
  //#endregion

  //#region 🔹 Constructor
  constructor(
    private authHttpService: AuthHTTPService,
    private router: Router
  ) {
    this.isLoadingSubject = new BehaviorSubject<boolean>(false);
    this.currentUserSubject = new BehaviorSubject<UserType>(undefined);
    this.currentUser$ = this.currentUserSubject.asObservable();
    this.isLoading$ = this.isLoadingSubject.asObservable();

    const subscr = this.getUserByToken().subscribe();
    this.unsubscribe.push(subscr);
  }
  //#endregion

  //#region 🔹 Getter / Setter
  get currentUserValue(): UserType {
    return this.currentUserSubject.value;
  }

  set currentUserValue(user: UserType) {
    this.currentUserSubject.next(user);
  }
  //#endregion

  //#region 🔹 Auth methods
  login(email: string, password: string): Observable<UserType> {
    this.isLoadingSubject.next(true);
    return this.authHttpService.login(email, password).pipe(
      map((auth: AuthModel) => this.setAuthFromLocalStorage(auth)),
      switchMap(() => this.getUserByToken()),
      catchError((err) => {
        console.error('err', err);
        return of(undefined);
      }),
      finalize(() => this.isLoadingSubject.next(false))
    );
  }

  logout(): void {
    localStorage.removeItem(this.authLocalStorageToken);
    this.router.navigate(['/auth/login']);
  }

  registration(user: UserModel): Observable<any> {
    this.isLoadingSubject.next(true);
    return this.authHttpService.createUser(user).pipe(
      map(() => this.isLoadingSubject.next(false)),
      switchMap(() => this.login(user.email, user.password)),
      catchError((err) => {
        console.error('err', err);
        return of(undefined);
      }),
      finalize(() => this.isLoadingSubject.next(false))
    );
  }

  forgotPassword(email: string): Observable<boolean> {
    this.isLoadingSubject.next(true);
    return this.authHttpService
      .forgotPassword(email)
      .pipe(finalize(() => this.isLoadingSubject.next(false)));
  }

  resetPasswordWithOTP(generatePassword: GeneratePasswordDto): Observable<any> {
    this.isLoadingSubject.next(true);
    return this.authHttpService
      .resetPasswordWithOTP(generatePassword)
      .pipe(finalize(() => this.isLoadingSubject.next(false)));
  }
  //#endregion

  //#region 🔹 User methods
  setCurrentUser(user: any): void {
    user.roles = [];
    const roles = this.getDecodecToken(user.authToken).roles;
    if (!roles) {
      this.logout(); // or simply return
      return;
    }
    Array.isArray(roles) ? (user.roles = roles) : user.roles.push(roles);
    localStorage.setItem('user', JSON.stringify(user));
    this.currentUserSource.next(user);
  }

  resetCurrentUser(): void {
    this.currentUserValue = undefined;
    localStorage.removeItem(this.authLocalStorageToken);
    this.currentUserSource.next(undefined);
  }

  getDecodecToken(token: string) {
    const decoded = JSON.parse(atob(token.split('.')[1]));

    // Normalize role claim into a roles array expected by the UI
    const rawRoles = decoded.roles ?? decoded.role;
    if (Array.isArray(rawRoles)) {
      decoded.roles = rawRoles;
    } else if (rawRoles) {
      decoded.roles = [rawRoles];
    } else {
      decoded.roles = [];
    }

    return decoded;
  }

  getUserByToken(): Observable<UserType> {
    console.log('Every Reload');
    const auth = this.getAuthFromLocalStorage();
    if (!auth || !auth.authToken) {
      return of(undefined);
    }
    this.setCurrentUser(auth);
    this.isLoadingSubject.next(true);
    return this.authHttpService.getUserByToken(auth.authToken).pipe(
      map((user: any) => {
        if (user) {
          localStorage.setItem('appSettings', JSON.stringify(user.data.appSettings));
          this.currentUserSubject.next(user);
        } else {
          this.logout();
        }
        return user;
      }),
      finalize(() => this.isLoadingSubject.next(false))
    );
  }
  //#endregion

  //#region 🔹 Token & Claims
  public getToken(): string | null {
    const auth = this.getAuthFromLocalStorage();
    return auth?.authToken || null;
  }

  public getJwtClaims(): any | null {
    const token = this.getToken();
    if (!token) {
      return null;
    }
    try {
      const helper = new JwtHelperService();
      return helper.decodeToken(token);
    } catch (err) {
      console.error('Invalid token', err);
      return null;
    }
  }

  public computeUserRole(): UserRole | null {
    const decodedToken = this.getJwtClaims();
    if (!decodedToken) return null;

    if (decodedToken.role === 'SuperAdmin') {
      return UserRole.SuperAdmin;
    }

    if (decodedToken.department === 'IT' && decodedToken.role === 'DepartmentHead') {
      return UserRole.ITDepartmentHead;
    }

    return UserRole.NonITDepartmentHead;
  }
  //#endregion

  //#region 🔹 LocalStorage Helpers
  private setAuthFromLocalStorage(auth: AuthModel): boolean {
    if (auth && auth.authToken) {
      localStorage.setItem(this.authLocalStorageToken, JSON.stringify(auth));
      return true;
    }
    return false;
  }

  private getAuthFromLocalStorage(): AuthModel | undefined {
    try {
      const lsValue = localStorage.getItem(this.authLocalStorageToken);
      return lsValue ? (JSON.parse(lsValue) as AuthModel) : undefined;
    } catch (error) {
      console.error(error);
      return undefined;
    }
  }

  public getAppsettingsFromLocalStorage(): AppSetting | undefined {
    try {
      const lsValue = localStorage.getItem('appSettings');
      return lsValue ? (JSON.parse(lsValue) as AppSetting) : undefined;
    } catch (error) {
      console.error('Error parsing appSettings from localStorage:', error);
      return undefined;
    }
  }
  //#endregion

  public getLoggedInUserId(): number {
    const claims = this.getJwtClaims();
    if (!claims) return 0;

    // Common JWT fields — try one by one
    return Number(
      claims.userid || claims.userId || claims.nameid || claims.sub || 0
    );
  }



  //#region 🔹 Lifecycle
  ngOnDestroy(): void {
    this.unsubscribe.forEach((sb) => sb.unsubscribe());
  }
  //#endregion
}
