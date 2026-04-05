// src/app/shared/auth-utility.service.ts

import { Injectable } from '@angular/core';
import { JwtPayload } from 'src/app/models/jwt-payload.model';
import { environment } from 'src/environments/environment';

@Injectable({
    providedIn: 'root'
})
export class AuthUtilityService {
    private readonly authTokenKey = `${environment.appVersion}-${environment.USERDATA_KEY}`;
    constructor() { }

    getUserRole(): string | null {
        const storedAuth = localStorage.getItem(this.authTokenKey);
        if (!storedAuth) return null;

        try {
            const parsedAuth = JSON.parse(storedAuth);
            const decodedToken = this.decodeJwtToken(parsedAuth.authToken);
            return decodedToken?.role ?? null;
        } catch (error) {
            console.error('Error retrieving user role from token:', error);
            return null;
        }
    }
    getCurrentUserIdentity(): JwtPayload | null {
        const storedAuth = localStorage.getItem(this.authTokenKey);
    if (!storedAuth) {
        console.warn('No authentication token found in localStorage');
        return null;
    }

    try {
        const parsedAuth = JSON.parse(storedAuth);
        if (!parsedAuth?.authToken) {
            console.warn('Invalid authentication data in localStorage');
            return null;
        }

        const decodedToken = this.decodeJwtToken(parsedAuth.authToken) as JwtPayload | null;
        if (!decodedToken?.nameid) {
            console.warn('No user ID found in JWT token');
            return null;
        }

        return decodedToken;
    } catch (error) {
        console.error('Failed to retrieve user ID from token:', error, { storedAuth });
        localStorage.removeItem(this.authTokenKey); // Optional: Clear invalid token
        return null;
    }
    }

    public decodeJwtToken(token: string): any {
        try {
            const payload = token.split('.')[1];
            const decoded = atob(payload);
            return JSON.parse(decoded);
        } catch (err) {
            console.error('Invalid JWT token format:', err);
            return null;
        }
    }
}
