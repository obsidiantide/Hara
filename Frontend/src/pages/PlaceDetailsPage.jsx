import { useState, useEffect } from 'react'
import { useParams, Link } from 'react-router-dom'
import { placesAPI } from '../services/api'
import Container from '../components/Container'
import Button from '../components/Button'

const PlaceDetailsPage = () => {
  const { id } = useParams()
  const [place, setPlace] = useState(null)
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState('')

  useEffect(() => {
    const fetchPlace = async () => {
      try {
        setLoading(true)
        const data = await placesAPI.getById(id)
        setPlace(data)
      } catch (err) {
        setError('failed to load place details.')
        console.error(err)
      } finally {
        setLoading(false)
      }
    }

    fetchPlace()
  }, [id])

  if (loading) {
    return (
      <Container>
        <p className="text-muted text-sm">loading...</p>
      </Container>
    )
  }

  if (error || !place) {
    return (
      <Container>
        <p className="text-red-400 text-sm mb-4">{error || 'place not found.'}</p>
        <Link to="/" className="text-accent text-sm hover:underline">go home</Link>
      </Container>
    )
  }

  return (
    <Container>
      <Link to="/" className="text-muted text-sm hover:text-htext">&larr; back</Link>

      <div className="mt-8">
        <h1 className="text-2xl font-bold text-htext">{place.name}</h1>

        <div className="border-t border-hborder mt-6 pt-4 flex flex-col gap-2 text-sm">
          <p><span className="text-muted">category:</span> {place.category.toLowerCase()}</p>
          <p><span className="text-muted">rating:</span> {place.rating}</p>
          <p><span className="text-muted">address:</span> {place.address}</p>
          <p><span className="text-muted">mood:</span> {place.moodTags.map(t => t.toLowerCase()).join(', ')}</p>
        </div>

        <div className="border-t border-hborder mt-6 pt-4">
          <p className="text-muted text-xs mb-2">description</p>
          <p className="text-sm leading-relaxed">{place.description}</p>
        </div>

        <div className="border-t border-hborder mt-6 pt-4">
          <p className="text-muted text-xs mb-2">coordinates</p>
          <p className="text-sm">{place.latitude}, {place.longitude}</p>
          <a
            href={`https://www.google.com/maps?q=${place.latitude},${place.longitude}`}
            target="_blank"
            rel="noopener noreferrer"
          >
            <Button className="mt-3">open in google maps</Button>
          </a>
        </div>
      </div>
    </Container>
  )
}

export default PlaceDetailsPage
