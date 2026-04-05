import { Injectable } from '@angular/core';
import { map, Observable } from 'rxjs';
import { HttpClient } from '@angular/common/http';
import { UserModel } from '../../models/user.model';
import { environment } from '../../../../../environments/environment';

import { ApiService } from 'src/app/services/api.service';
import { GeneratePasswordDto } from '../../models/generatePassword.model';


const authUrlV1 = `${environment.apiBaseUrls.v1}auth`;
const authUrlV2 = `${environment.apiBaseUrls.v2}auth`;

@Injectable({
  providedIn: 'root',
})

export class AuthHTTPService {

  constructor(private http: HttpClient, private apiService: ApiService) { }

  // public methods
  login(username: string, password: string, isRemember: boolean = true): Observable<any> {
    return this.http.post<any>(`${authUrlV2}/login`, {
      username,
      password,
      isRemember
    }).pipe(
      map((res) => {
        // Extract and return only the jwtToken
        const jwtToken = res.data?.jwtToken;
        if (!jwtToken) {
          throw new Error('JWT token not found in the response');
        }
        return jwtToken;
      })
    );;
  }


  // CREATE =>  POST: add a new user to the server
  createUser(user: UserModel): Observable<UserModel> {
    return this.http.post<UserModel>(authUrlV1, user);
  }

  // Your server should check email => If email exists send link to the user and return true | If email doesn't exist return false
  // forgotPassword(email: string): Observable<boolean> {
  // return this.http.post<boolean>(`${authUrlV1}/forgot-password/send-otp?email=${encodeURIComponent(email)}`, {
  // email,
  // });
  // }

  forgotPassword(email: string): Observable<boolean> {
    return this.http.post<boolean>(
      `${authUrlV1}/forgot-password/send-otp?email=${encodeURIComponent(email)}`,
      {}
    );
  }

  getUserByToken(token: string): Observable<UserModel> {
    return this.http.get<UserModel>(`${authUrlV1}/me`);
  }

  resetPasswordWithOTP(generatePassword: GeneratePasswordDto): Observable<GeneratePasswordDto> {
    return this.http.post<GeneratePasswordDto>(`${authUrlV1}/reset-password-with-otp`, generatePassword);
  }
}
