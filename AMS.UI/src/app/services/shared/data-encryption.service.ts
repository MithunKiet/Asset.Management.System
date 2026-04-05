import { Injectable } from '@angular/core';
import * as CryptoJS from 'crypto-js';
import { environment } from 'src/environments/environment';
const secretKey = `${environment.encryptionSecureKey}`;

@Injectable({
  providedIn: 'root'
})
export class DataEncryptionService {
  encryptData(data: any): string {
    try {
      const encrypted = CryptoJS.AES.encrypt(JSON.stringify(data), secretKey).toString();
      return encodeURIComponent(encrypted); // Make it URL-safe
    } catch (error) {
      console.error('Encryption Error:', error);
      return '';
    }
  }
  decryptData(encryptedData: string): any {
    try {
      const bytes = CryptoJS.AES.decrypt(decodeURIComponent(encryptedData), secretKey);
      return JSON.parse(bytes.toString(CryptoJS.enc.Utf8));
    } catch (error) {
      console.error('Decryption Error:', error);
      return null;
    }
  }
}
