// src/services/destinationService.js
import { API_ENDPOINTS } from '../config/api';

export const destinationService = {
    // Get all destinations with optional filters
    async getAll(filters = {}) {
        const params = new URLSearchParams();

        if (filters.search) params.append('search', filters.search);
        if (filters.categoryId) params.append('categoryId', filters.categoryId);
        if (filters.locationId) params.append('locationId', filters.locationId);
        if (filters.requiresPayment !== undefined) {
            params.append('requiresPayment', filters.requiresPayment);
        }

        const url = `${API_ENDPOINTS.DESTINATIONS}?${params.toString()}`;
        const response = await fetch(url);

        if (!response.ok) {
            throw new Error('Failed to fetch destinations');
        }

        return response.json();
    },

    // Get single destination by ID
    async getById(id) {
        const response = await fetch(`${API_ENDPOINTS.DESTINATIONS}/${id}`);

        if (!response.ok) {
            throw new Error('Failed to fetch destination');
        }

        return response.json();
    },

    // Get featured destinations
    async getFeatured() {
        const response = await fetch(API_ENDPOINTS.FEATURED);

        if (!response.ok) {
            throw new Error('Failed to fetch featured destinations');
        }

        return response.json();
    }
};