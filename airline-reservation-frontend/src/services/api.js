const API_BASE_URL = 'http://localhost:5270/api'

class ApiService {
  async request(endpoint, options = {}) {
    const url = `${API_BASE_URL}${endpoint}`
    
    const config = {
      headers: {
        'Content-Type': 'application/json',
        ...options.headers,
      },
      ...options,
    }

    try {
      const response = await fetch(url, config)
      
      if (!response.ok) {
        const errorData = await response.json().catch(() => ({}))
        throw new Error(errorData.message || `HTTP error! status: ${response.status}`)
      }

      return await response.json()
    } catch (error) {
      console.error('API request failed:', error)
      throw error
    }
  }

  async searchFlights(searchParams) {
    const queryParams = new URLSearchParams()
    
    if (searchParams.origin) {
      queryParams.append('origin', searchParams.origin)
    }
    if (searchParams.destination) {
      queryParams.append('destination', searchParams.destination)
    }
    if (searchParams.departureDate) {
      queryParams.append('departureDate', searchParams.departureDate)
    }

    const endpoint = `/flights${queryParams.toString() ? `?${queryParams.toString()}` : ''}`
    return this.request(endpoint)
  }

  async createReservation(reservationData) {
    return this.request('/reservations', {
      method: 'POST',
      body: JSON.stringify(reservationData),
    })
  }

  async getReservation(reservationNumber) {
    return this.request(`/reservations/${reservationNumber}`)
  }

  async cancelReservation(reservationId) {
    return this.request(`/reservations/${reservationId}`, {
      method: 'DELETE',
    })
  }
}

export const apiService = new ApiService()

