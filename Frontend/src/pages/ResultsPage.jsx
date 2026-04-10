import { useState, useEffect } from 'react'
import { useParams, Link } from 'react-router-dom'
import { placesAPI } from '../services/api'
import Container from '../components/Container'
import ListItem from '../components/ListItem'

const ResultsPage = () => {
  const { mood } = useParams()
  const [places, setPlaces] = useState([])
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState('')

  useEffect(() => {
    const fetchPlaces = async () => {
      try {
        setLoading(true)
        const data = await placesAPI.getByMood(mood)
        setPlaces(data)
      } catch (err) {
        setError('failed to load places.')
        console.error(err)
      } finally {
        setLoading(false)
      }
    }

    fetchPlaces()
  }, [mood])

  if (loading) {
    return (
      <Container>
        <p className="text-muted text-sm">loading...</p>
      </Container>
    )
  }

  return (
    <Container>
      <Link to="/" className="text-muted text-sm hover:text-htext">&larr; back</Link>

      <div className="mt-8 mb-6">
        <h1 className="text-xl font-bold text-htext">mood: {mood.toLowerCase()}</h1>
        <p className="text-muted text-sm mt-1">{places.length} results</p>
      </div>

      {error && (
        <p className="text-red-400 text-sm mb-4">{error}</p>
      )}

      {places.length === 0 ? (
        <p className="text-muted text-sm">no places found for this mood.</p>
      ) : (
        <div className="flex flex-col gap-2">
          {places.map((place) => (
            <ListItem key={place.id} place={place} />
          ))}
        </div>
      )}
    </Container>
  )
}

export default ResultsPage
