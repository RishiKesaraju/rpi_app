import { HttpErrorResponse } from '@angular/common/http';

export const UNREACHABLE_MESSAGE = 'Could not reach the server. Make sure the API is running and try again.';

/** Extracts a readable message from an RFC 7807 problem response. */
export function toErrorMessage(error: unknown, unreachable = UNREACHABLE_MESSAGE): string {
  if (!(error instanceof HttpErrorResponse)) {
    return unreachable;
  }

  if (error.status === 0) {
    return unreachable;
  }

  const body = error.error as { errors?: Record<string, string[]>; detail?: string } | null;

  if (body?.errors && typeof body.errors === 'object') {
    const joined = Object.values(body.errors)
      .flat()
      .filter((message) => !!message?.trim())
      .join('\n');
    if (joined) {
      return joined;
    }
  }

  if (body?.detail) {
    return body.detail;
  }

  return `The request failed (${error.status}).`;
}
