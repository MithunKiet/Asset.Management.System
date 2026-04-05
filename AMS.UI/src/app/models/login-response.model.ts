export class JwtToken {
    token: string;
    validFrom: string;
    validTo: string;
    refreshToken: string;
    refreshTokenExpiryTime: string;
    setAuth(auth: JwtToken) {
        this.token = auth.token;
        this.refreshToken = auth.refreshToken;
        this.validTo = auth.validTo;
      }
      
  }

  
  export interface Role {
    id: number;
    name: string;
  }
  
  export interface User {
    id: number;
    userName: string;
    firstName: string;
    lastName: string;
    profilePicture: string | null;
    lastActive: string;
    jwtToken: JwtToken;
    roles: Role[];
  }
  
  export interface LoginResponse {
    isSucceeded: boolean;
    message: string;
    data: User;
  }
  