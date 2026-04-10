import { useNavigate } from 'react-router-dom'
import Container from '../components/Container'
import Button from '../components/Button'

const moods = ['Chill', 'Romantic', 'Fun', 'Productive', 'Social']

const HomePage = () => {
  const navigate = useNavigate()

  return (
    <Container>
      <div className="mt-16 mb-12">
        <h1 className="text-3xl font-bold text-accent">hara?</h1>
        <p className="text-muted mt-2 text-sm">choose your mood</p>
      </div>

      <div className="flex flex-col gap-3 sm:flex-row sm:flex-wrap">
        {moods.map((mood) => (
          <Button key={mood} onClick={() => navigate(`/results/${mood}`)}>
            {mood.toLowerCase()}
          </Button>
        ))}
      </div>

      <div className="border-t border-hborder mt-16 pt-8">
        <p className="text-muted text-sm leading-relaxed max-w-[600px]">
          discover places in baku based on how you feel.
          select a mood and get recommendations — restaurants, cafes, parks, events.
        </p>
      </div>
    </Container>
  )
}

export default HomePage
