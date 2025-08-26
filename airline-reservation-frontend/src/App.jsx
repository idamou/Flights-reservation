import { useState } from 'react'
import { FlightSearch } from './components/FlightSearch.jsx'
import { FlightResults } from './components/FlightResults.jsx'
import { ReservationForm } from './components/ReservationForm.jsx'
import { ReservationConfirmation } from './components/ReservationConfirmation.jsx'
import { apiService } from './services/api.js'
import { Plane, AlertCircle } from 'lucide-react'
import { Alert, AlertDescription } from '@/components/ui/alert.jsx'
import './App.css'

function App() {
  const [currentStep, setCurrentStep] = useState('search') 
  const [flights, setFlights] = useState([])
  const [selectedFlight, setSelectedFlight] = useState(null)
  const [reservation, setReservation] = useState(null)
  const [loading, setLoading] = useState(false)
  const [error, setError] = useState('')

  const handleSearch = async (searchParams) => {
    setLoading(true)
    setError('')
    
    try {
      const results = await apiService.searchFlights(searchParams)
      setFlights(results)
      setCurrentStep('results')
    } catch (err) {
      setError(`Erreur lors de la recherche: ${err.message}`)
    } finally {
      setLoading(false)
    }
  }

  const handleSelectFlight = (flight) => {
    setSelectedFlight(flight)
    setCurrentStep('reservation')
  }

  const handleReservationSubmit = async (reservationData) => {
    setLoading(true)
    setError('')
    
    try {
      const result = await apiService.createReservation(reservationData)
      setReservation(result)
      setCurrentStep('confirmation')
    } catch (err) {
      setError(`Erreur lors de la réservation: ${err.message}`)
    } finally {
      setLoading(false)
    }
  }

  const handleBackToResults = () => {
    setCurrentStep('results')
    setSelectedFlight(null)
  }

  const handleNewSearch = () => {
    setCurrentStep('search')
    setFlights([])
    setSelectedFlight(null)
    setReservation(null)
    setError('')
  }

  return (
    <div className="min-h-screen bg-gray-50">
      <header className="bg-white shadow-sm border-b">
        <div className="container mx-auto px-4 py-6">
          <div className="flex items-center gap-3">
            <Plane className="h-8 w-8 text-blue-600" />
            <h1 className="text-3xl font-bold text-gray-900">
              Réservation de Billets d'Avion
            </h1>
          </div>
        </div>
      </header>

      <main className="container mx-auto px-4 py-8">
        {error && (
          <Alert className="mb-6 border-red-200 bg-red-50">
            <AlertCircle className="h-4 w-4 text-red-600" />
            <AlertDescription className="text-red-800">
              {error}
            </AlertDescription>
          </Alert>
        )}

        {currentStep === 'search' && (
          <FlightSearch onSearch={handleSearch} />
        )}

        {currentStep === 'results' && (
          <FlightResults 
            flights={flights}
            onSelectFlight={handleSelectFlight}
            loading={loading}
          />
        )}

        {currentStep === 'reservation' && selectedFlight && (
          <ReservationForm 
            flight={selectedFlight}
            onSubmit={handleReservationSubmit}
            onBack={handleBackToResults}
            loading={loading}
          />
        )}

        {currentStep === 'confirmation' && reservation && (
          <ReservationConfirmation 
            reservation={reservation}
            onNewSearch={handleNewSearch}
          />
        )}
      </main>

      <footer className="bg-white border-t mt-16">
        <div className="container mx-auto px-4 py-6">
          <div className="text-center text-gray-600">
            <p>© 2024 Airline Reservation System - Démonstration d'architecture Clean avec .NET 9 et React</p>
          </div>
        </div>
      </footer>
    </div>
  )
}

export default App

