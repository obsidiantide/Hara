import { Link, useNavigate } from 'react-router-dom'
import { useAuth } from '../context/AuthContext'

const Navbar = () => {
  const { user, logout, isAuthenticated } = useAuth()
  const navigate = useNavigate()

  const handleLogout = () => {
    logout()
    navigate('/')
  }

  return (
    <nav className="border-b border-hborder">
      <div className="max-w-[900px] mx-auto px-6 h-14 flex items-center justify-between">
        <Link to="/" className="text-accent font-bold text-lg">
          hara?
        </Link>

        <div className="flex items-center gap-4 text-sm">
          {isAuthenticated ? (
            <>
              <span className="text-muted">{user?.name}</span>
              <button onClick={handleLogout} className="text-muted hover:text-htext">
                logout
              </button>
            </>
          ) : (
            <>
              <Link to="/login" className="text-muted hover:text-htext">login</Link>
              <Link to="/register" className="text-muted hover:text-htext">register</Link>
            </>
          )}
        </div>
      </div>
    </nav>
  )
}

export default Navbar
