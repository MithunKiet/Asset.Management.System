export interface ApiResponse<T> {
    isSucceeded: boolean;
    message: string;
    data: T;
  }
  