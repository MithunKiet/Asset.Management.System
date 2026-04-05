// role.guard.ts
import { Injectable } from '@angular/core';
import { CanActivate, CanMatch, Route, UrlSegment, ActivatedRouteSnapshot, Router, UrlTree } from '@angular/router';
import { AuthService } from '../services/auth.service';


@Injectable({ providedIn: 'root' })
export class RoleGuard implements CanActivate, CanMatch {
  constructor(private authService: AuthService, private router: Router) { }

  private allowed1(allowedRoles?: string[]): boolean | UrlTree {
    if (!this.authService.currentUserValue) return this.router.parseUrl('/auth/login');
    const token = this.authService.getToken() || '';
    const roles = this.authService.getDecodecToken(token).roles?.toLowerCase();
    const ok = allowedRoles?.some(r => roles.includes(r));
    return ok ? true : this.router.parseUrl('/forbidden');

  }
  private allowed(allowedRoles?: string[]): boolean | UrlTree {
    if (!this.authService.currentUserValue) {
      return this.router.parseUrl('/auth/login');
    }

    const token = this.authService.getToken() || '';
    const decodedToken = this.authService.getDecodecToken(token);

    if (!decodedToken) {
      return this.router.parseUrl('/auth/login');
    }

    const userRoles = this.normalizeRoles(decodedToken.roles);
    const requiredRoles = (allowedRoles ?? []).map(r => r.toLowerCase());

    const ok =
      requiredRoles.length === 0 ||
      userRoles.some(role => requiredRoles.includes(role));

    return ok ? true : this.router.parseUrl('/forbidden');
  }

  private normalizeRoles(roles: string | string[] | undefined): string[] {
    if (!roles) return [];

    return Array.isArray(roles)
      ? roles.map(r => r.toLowerCase())
      : [roles.toLowerCase()];
  }

  canActivate(route: ActivatedRouteSnapshot) {
    const roles = (route.data?.['roles'] ?? []) as string[];
    return this.allowed(roles);
  }


  canMatch(route: Route, _segments: UrlSegment[]) {
    return this.allowed(route.data?.['roles'] as string[] | undefined);
  }
}
