// src/config/api.js
const API_BASE_URL = import.meta.env.VITE_API_URL || 'https://localhost:7000/api';

export const API_ENDPOINTS = {
    DESTINATIONS: `${API_BASE_URL}/destinations`,
    CATEGORIES: `${API_BASE_URL}/categories`,
    LOCATIONS: `${API_BASE_URL}/locations`,
    FEATURED: `${API_BASE_URL}/destinations/featured`,
};

export default API_BASE_URL;