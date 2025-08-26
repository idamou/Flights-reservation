import { Button } from '@/components/ui/button.jsx'
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card.jsx'
import { Badge } from '@/components/ui/badge.jsx'
import { CheckCircle, Plane, User, Mail, Phone, Calendar, Users, Euro, Home } from 'lucide-react'

export function ReservationConfirmation({ reservation, onNewSearch }) {
  const formatDateTime = (dateTime) => {
    return new Date(dateTime).toLocaleString('fr-FR', {
      day: '2-digit',
      month: '2-digit',
      year: 'numeric',
      hour: '2-digit',
      minute: '2-digit'
    })
  }

  const formatDate = (dateString) => {
    return new Date(dateString).toLocaleDateString('fr-FR', {
      day: '2-digit',
      month: '2-digit',
      year: 'numeric'
    })
  }

  return (
    <div className="w-full max-w-4xl mx-auto space-y-6">
      <Card className="border-green-200 bg-green-50">
        <CardContent className="p-6">
          <div className="flex items-center gap-4">
            <CheckCircle className="h-12 w-12 text-green-600" />
            <div>
              <h2 className="text-2xl font-bold text-green-800 mb-2">
                Réservation confirmée !
              </h2>
              <p className="text-green-700">
                Votre réservation a été créée avec succès. Vous recevrez un email de confirmation à l'adresse indiquée.
              </p>
            </div>
          </div>
        </CardContent>
      </Card>

      <Card>
        <CardHeader>
          <CardTitle className="flex items-center gap-2">
            <Plane className="h-6 w-6" />
            Détails de votre réservation
          </CardTitle>
        </CardHeader>
        <CardContent className="space-y-6">
          <div className="text-center p-4 bg-blue-50 rounded-lg">
            <p className="text-sm text-blue-600 mb-1">Numéro de réservation</p>
            <p className="text-2xl font-bold text-blue-800">{reservation.reservationNumber}</p>
            <p className="text-sm text-blue-600 mt-1">
              Conservez ce numéro pour vos démarches
            </p>
          </div>

          {reservation.flight && (
            <div className="space-y-4">
              <h3 className="text-lg font-semibold border-b pb-2">Informations du vol</h3>
              <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
                <div>
                  <div className="flex items-center gap-2 mb-2">
                    <Badge variant="outline">{reservation.flight.flightNumber}</Badge>
                    <span className="text-sm text-gray-600">{reservation.flight.aircraftType}</span>
                  </div>
                  <div className="text-lg font-semibold mb-2">
                    {reservation.flight.origin} → {reservation.flight.destination}
                  </div>
                  <div className="text-sm text-gray-600">
                    <div>Départ: {formatDateTime(reservation.flight.departureTime)}</div>
                    <div>Arrivée: {formatDateTime(reservation.flight.arrivalTime)}</div>
                  </div>
                </div>
                <div className="space-y-2">
                  <div className="flex items-center gap-2">
                    <Users className="h-4 w-4 text-gray-500" />
                    <span>{reservation.numberOfSeats} place(s) réservée(s)</span>
                  </div>
                  <div className="flex items-center gap-2">
                    <Euro className="h-4 w-4 text-green-600" />
                    <span className="text-lg font-bold text-green-600">
                      {reservation.totalPrice.toFixed(2)} € (total)
                    </span>
                  </div>
                </div>
              </div>
            </div>
          )}

          <div className="space-y-4">
            <h3 className="text-lg font-semibold border-b pb-2">Informations du passager</h3>
            <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
              <div className="space-y-3">
                <div className="flex items-center gap-2">
                  <User className="h-4 w-4 text-gray-500" />
                  <span>{reservation.passenger.fullName}</span>
                </div>
                <div className="flex items-center gap-2">
                  <Mail className="h-4 w-4 text-gray-500" />
                  <span>{reservation.passenger.email}</span>
                </div>
              </div>
              <div className="space-y-3">
                {reservation.passenger.phoneNumber && (
                  <div className="flex items-center gap-2">
                    <Phone className="h-4 w-4 text-gray-500" />
                    <span>{reservation.passenger.phoneNumber}</span>
                  </div>
                )}
                <div className="flex items-center gap-2">
                  <Calendar className="h-4 w-4 text-gray-500" />
                  <span>Né(e) le {formatDate(reservation.passenger.dateOfBirth)}</span>
                </div>
              </div>
            </div>
          </div>

          <div className="space-y-4">
            <h3 className="text-lg font-semibold border-b pb-2">Statut de la réservation</h3>
            <div className="flex items-center justify-between">
              <div className="flex items-center gap-2">
                <Badge variant="default" className="bg-green-100 text-green-800">
                  {reservation.status === 'Pending' ? 'En attente' : 
                   reservation.status === 'Confirmed' ? 'Confirmée' : 
                   reservation.status === 'Cancelled' ? 'Annulée' : reservation.status}
                </Badge>
              </div>
              <div className="text-sm text-gray-600">
                Réservé le {formatDateTime(reservation.reservationDate)}
              </div>
            </div>
          </div>
        </CardContent>
      </Card>

      <div className="flex justify-center">
        <Button onClick={onNewSearch} size="lg">
          <Home className="h-4 w-4 mr-2" />
          Nouvelle recherche
        </Button>
      </div>
    </div>
  )
}

