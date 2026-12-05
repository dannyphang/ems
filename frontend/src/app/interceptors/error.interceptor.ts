import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { catchError, throwError } from 'rxjs';

/**
 * Turns any HTTP error into a single readable message so components
 * only need to display `err.message`.
 */
export const errorInterceptor: HttpInterceptorFn = (req, next) =>
  next(req).pipe(
    catchError((err: HttpErrorResponse) => {
      let message = 'Something went wrong. Please try again.';

      if (err.status === 0) {
        message = 'Cannot reach the server. Is the API running?';
      } else if (err.error?.errors) {
        // ASP.NET Core model-validation errors: { errors: { Field: ["msg"] } }
        message = Object.values(err.error.errors as Record<string, string[]>).flat().join(' ');
      } else if (err.error?.detail) {
        message = err.error.detail;           // ProblemDetails from our middleware
      } else if (err.status === 404) {
        message = 'The record was not found. It may have been deleted.';
      }

      return throwError(() => new Error(message));
    })
  );
