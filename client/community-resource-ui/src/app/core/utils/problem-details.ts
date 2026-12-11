import { HttpErrorResponse } from '@angular/common/http';

export interface ApiProblemDetails {
  title?: string;
  detail?: string;
  status?: number;
  errors?: Record<string, string[]>;
}

function isRecord(value: unknown): value is Record<string, unknown> {
  return typeof value === 'object' && value !== null;
}

export function getProblemDetails(error: unknown): ApiProblemDetails | null {
  const body = error instanceof HttpErrorResponse ? error.error : error;
  if (!isRecord(body)) {
    return null;
  }

  const problem: ApiProblemDetails = {};
  if (typeof body['title'] === 'string') {
    problem.title = body['title'];
  }
  if (typeof body['detail'] === 'string') {
    problem.detail = body['detail'];
  }
  if (typeof body['status'] === 'number') {
    problem.status = body['status'];
  }

  const rawErrors = body['errors'];
  if (isRecord(rawErrors)) {
    problem.errors = {};
    for (const [field, messages] of Object.entries(rawErrors)) {
      if (Array.isArray(messages)) {
        problem.errors[field] = messages.filter(
          (message): message is string => typeof message === 'string'
        );
      } else if (typeof messages === 'string') {
        problem.errors[field] = [messages];
      }
    }
  }

  return problem;
}

export function getErrorStatus(error: unknown): number | undefined {
  if (error instanceof HttpErrorResponse) {
    return error.status;
  }

  return getProblemDetails(error)?.status;
}

export function getProblemMessage(error: unknown, fallback: string): string {
  const problem = getProblemDetails(error);
  return problem?.detail || problem?.title || fallback;
}
