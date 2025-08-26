import { useState } from 'react'
import { Button } from '@/components/ui/button.jsx'
import { Input } from '@/components/ui/input.jsx'
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card.jsx'
import { Search, Plane } from 'lucide-react'

export function FlightSearch({ onSearch }) {
  const [searchParams, setSearchParams] = useState({
    origin: '',
    destination: '',
    departureDate: ''
  })

  const handleSubmit = (e) => {
    e.preventDefault()
    onSearch(searchParams)
  }

  const handleInputChange = (field, value) => {
    setSearchParams(prev => ({
      ...prev,
      [field]: value
    }))
  }

  return (
    <Card className="w-full max-w-4xl mx-auto">
      <CardHeader>
        <CardTitle className="flex items-center gap-2">
          <Plane className="h-6 w-6" />
          Rechercher des vols
        </CardTitle>
      </CardHeader>
      <CardContent>
        <form onSubmit={handleSubmit} className="space-y-4">
          <div className="grid grid-cols-1 md:grid-cols-3 gap-4">
            <div className="space-y-2">
              <label htmlFor="origin" className="text-sm font-medium">
                Ville de départ
              </label>
              <Input
                id="origin"
                type="text"
                placeholder="Paris, Londres..."
                value={searchParams.origin}
                onChange={(e) => handleInputChange('origin', e.target.value)}
              />
            </div>
            <div className="space-y-2">
              <label htmlFor="destination" className="text-sm font-medium">
                Ville de destination
              </label>
              <Input
                id="destination"
                type="text"
                placeholder="New York, Tokyo..."
                value={searchParams.destination}
                onChange={(e) => handleInputChange('destination', e.target.value)}
              />
            </div>
            <div className="space-y-2">
              <label htmlFor="departureDate" className="text-sm font-medium">
                Date de départ
              </label>
              <Input
                id="departureDate"
                type="date"
                value={searchParams.departureDate}
                onChange={(e) => handleInputChange('departureDate', e.target.value)}
                min={new Date().toISOString().split('T')[0]}
              />
            </div>
          </div>
          <Button type="submit" className="w-full md:w-auto">
            <Search className="h-4 w-4 mr-2" />
            Rechercher des vols
          </Button>
        </form>
      </CardContent>
    </Card>
  )
}

