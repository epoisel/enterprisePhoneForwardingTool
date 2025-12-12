// API Types matching backend DTOs

export enum ForwardStatus {
  Active = 0,
  Completed = 1,
  Failed = 2,
  Cancelled = 3
}

export interface PhoneInfo {
  phoneNumber: string;
  extension?: string;
  phoneType: string;
  isForwarded: boolean;
  forwardedTo?: string;
}

export interface OracleSearchResult {
  oracleNumber: string;
  oracleName: string;
  location: string;
  phones: PhoneInfo[];
}

export interface CreateForwardRequest {
  oracleNumber: string;
  oracleName: string;
  phoneNumber: string;
  extension?: string;
  destinationNumber: string;
  scheduledUnforwardAt: string;
  forwardedBy: string;
}

export interface PhoneForwardResponse {
  id: number;
  oracleNumber: string;
  oracleName: string;
  phoneNumber: string;
  extension?: string;
  destinationNumber: string;
  forwardedAt: string;
  forwardedBy: string;
  scheduledUnforwardAt: string;
  unforwardedAt?: string;
  status: ForwardStatus;
  retryCount: number;
  lastErrorMessage?: string;
}

