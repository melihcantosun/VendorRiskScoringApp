export interface AppResult<T> {
  success: boolean;
  errorCode: string | null;
  errorMessage: string | null;
  value: T | null;
}
