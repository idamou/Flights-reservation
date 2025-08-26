import { Button } from '@/components/ui/button.jsx'
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card.jsx'
import { Badge } from '@/components/ui/badge.jsx'
import { Plane, Clock, Users, Euro } from 'lucide-react'

export function FlightResults({ flights, onSelectFlight, loading }) {
  if (loading) {
    return (
      <div className="w-full max-w-4xl mx-auto">
        <Card>
          <CardContent className="p-8 text-center">
            <div className="animate-spin rounded-full h-8 w-8 border-b-2 border-blue-600 mx-auto mb-4"></div>
            <p>Recherche de vols en cours...</p>
          </CardContent>
        </Card>
      </div>
    )
  }

  if (!flights || flights.length === 0) {
    return (
      <div className="w-full max-w-4xl mx-auto">
        <Card>
          <CardContent className="p-8 text-center">
            <Plane className="h-12 w-12 text-gray-400 mx-auto mb-4" />
            <p className="text-gray-600">Aucun vol trouvé pour vos critères de recherche.</p>
          </CardContent>
        </Card>
      </div>
    )
  }

  const formatDateTime = (dateTime) => {
    return new Date(dateTime).toLocaleString('fr-FR', {
      day: '2-digit',
      month: '2-digit',
      year: 'numeric',
      hour: '2-digit',
      minute: '2-digit'
    })
  }

  const calculateDuration = (departure, arrival) => {
    const diff = new Date(arrival) - new Date(departure)
    const hours = Math.floor(diff / (1000 * 60 * 60))
    const minutes = Math.floor((diff % (1000 * 60 * 60)) / (1000 * 60))
    return `${hours}h ${minutes}m`
  }

  return (
    <div className="w-full max-w-4xl mx-auto space-y-4">
      <h2 className="text-2xl font-bold mb-4">Vols disponibles ({flights.length})</h2>
      {flights.map((flight) => (
        <Card key={flight.id} className="hover:shadow-lg transition-shadow">
          <CardContent className="p-6">
            <div className="grid grid-cols-1 lg:grid-cols-4 gap-4 items-center">
              <div className="space-y-2">
                <div className="flex items-center gap-2">
                  <Badge variant="outline">{flight.flightNumber}</Badge>
                  <span className="text-sm text-gray-600">{flight.aircraftType}</span>
                </div>
                <div className="text-lg font-semibold">
                  {flight.origin} → {flight.destination}
                </div>
              </div>
              
              <div className="space-y-2">
                <div className="flex items-center gap-2">
                  <Clock className="h-4 w-4 text-gray-500" />
                  <span className="text-sm">
                    {calculateDuration(flight.departureTime, flight.arrivalTime)}
                  </span>
                </div>
                <div className="text-sm text-gray-600">
                  <div>Départ: {formatDateTime(flight.departureTime)}</div>
                  <div>Arrivée: {formatDateTime(flight.arrivalTime)}</div>
                </div>
              </div>
              
              <div className="space-y-2">
                <div className="flex items-center gap-2">
                  <Users className="h-4 w-4 text-gray-500" />
                  <span className="text-sm">
                    {flight.availableSeats} places disponibles
                  </span>
                </div>
                <div className="flex items-center gap-2">
                  <Euro className="h-4 w-4 text-green-600" />
                  <span className="text-lg font-bold text-green-600">
                    {flight.price.toFixed(2)} €
                  </span>
                </div>
              </div>
              
              <div className="flex justify-end">
                <Button 
                  onClick={() => onSelectFlight(flight)}
                  disabled={flight.availableSeats === 0}
                  className="w-full lg:w-auto"
                >
                  {flight.availableSeats === 0 ? 'Complet' : 'Réserver'}
                </Button>
              </div>
            </div>
          </CardContent>
        </Card>
      ))}
    </div>
  )
}

