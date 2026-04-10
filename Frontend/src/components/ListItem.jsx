import { useNavigate } from 'react-router-dom'

const ListItem = ({ place }) => {
  const navigate = useNavigate()

  return (
    <div
      onClick={() => navigate(`/place/${place.id}`)}
      className="border border-hborder p-4 cursor-pointer hover:bg-surface"
    >
      <p className="text-htext font-bold">{place.name}</p>
      <p className="text-muted text-sm mt-1">category: {place.category.toLowerCase()}</p>
      <p className="text-muted text-sm">mood: {place.moodTags.map(t => t.toLowerCase()).join(', ')}</p>
      <p className="text-muted text-sm">rating: {place.rating}</p>
    </div>
  )
}

export default ListItem
