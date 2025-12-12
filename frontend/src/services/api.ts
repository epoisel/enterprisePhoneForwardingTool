import axios from 'axios';
import type { OracleSearchResult, PhoneInfo, CreateForwardRequest, PhoneForwardResponse } from '../types';

const API_BASE_URL = import.meta.env.VITE_API_BASE_URL || 'https://localhost:7000';

const api = axios.create({
  baseURL: API_BASE_URL,
  headers: {
    'Content-Type': 'application/json',
  },
});

// Oracle Search API
export const oracleApi = {
  search: async (query: string): Promise<OracleSearchResult[]> => {
    const response = await api.get(`/api/oraclesearch?search=${encodeURIComponent(query)}`);
    return response.data;
  },

  getPhones: async (oracleNumber: string): Promise<PhoneInfo[]> => {
    const response = await api.get(`/api/oraclesearch/${oracleNumber}/phones`);
    return response.data;
  },

  checkForwardStatus: async (phoneNumber: string): Promise<{ phoneNumber: string; isForwarded: boolean; forwardedTo?: string }> => {
    const response = await api.get(`/api/oraclesearch/check-forward/${phoneNumber}`);
    return response.data;
  },
};

// Phone Forwards API
export const forwardsApi = {
  getActive: async (): Promise<PhoneForwardResponse[]> => {
    const response = await api.get('/api/phoneforwards');
    return response.data;
  },

  getAll: async (): Promise<PhoneForwardResponse[]> => {
    const response = await api.get('/api/phoneforwards/all');
    return response.data;
  },

  getById: async (id: number): Promise<PhoneForwardResponse> => {
    const response = await api.get(`/api/phoneforwards/${id}`);
    return response.data;
  },

  create: async (request: CreateForwardRequest): Promise<PhoneForwardResponse> => {
    const response = await api.post('/api/phoneforwards', request);
    return response.data;
  },

  cancel: async (id: number, cancelledBy: string): Promise<void> => {
    await api.delete(`/api/phoneforwards/${id}?cancelledBy=${encodeURIComponent(cancelledBy)}`);
  },

  reschedule: async (id: number, newScheduledTime: string): Promise<PhoneForwardResponse> => {
    const response = await api.put(`/api/phoneforwards/${id}/reschedule`, `"${newScheduledTime}"`, {
      headers: { 'Content-Type': 'application/json' },
    });
    return response.data;
  },
};

export default api;

