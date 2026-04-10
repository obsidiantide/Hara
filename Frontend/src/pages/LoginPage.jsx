import { useState } from 'react'
import { useNavigate, Link } from 'react-router-dom'
import { useAuth } from '../context/AuthContext'
import Container from '../components/Container'
import Button from '../components/Button'

const LoginPage = () => {
  const [email, setEmail] = useState('')
  const [password, setPassword] = useState('')
  const [error, setError] = useState('')
  const [loading, setLoading] = useState(false)
  const { login } = useAuth()
  const navigate = useNavigate()

  const handleSubmit = async (e) => {
    e.preventDefault()
    setError('')
    setLoading(true)

    try {
      await login(email, password)
      navigate('/')
    } catch (err) {
      setError(err.response?.data?.message || 'invalid email or password')
    } finally {
      setLoading(false)
    }
  }

  return (
    <Container className="max-w-[400px]">
      <div className="mt-16">
        <h1 className="text-xl font-bold text-htext">login</h1>
        <p className="text-muted text-sm mt-1">sign in to your account</p>
      </div>

      {error && (
        <p className="text-red-400 text-sm mt-4">{error}</p>
      )}

      <form onSubmit={handleSubmit} className="mt-8 flex flex-col gap-4">
        <div>
          <label htmlFor="email" className="block text-muted text-xs mb-1">email</label>
          <input
            id="email"
            type="email"
            required
            value={email}
            onChange={(e) => setEmail(e.target.value)}
            className="w-full bg-transparent border border-hborder px-3 py-2 text-sm text-htext rounded-sm outline-none focus:border-accent"
            placeholder="you@example.com"
          />
        </div>

        <div>
          <label htmlFor="password" className="block text-muted text-xs mb-1">password</label>
          <input
            id="password"
            type="password"
            required
            value={password}
            onChange={(e) => setPassword(e.target.value)}
            className="w-full bg-transparent border border-hborder px-3 py-2 text-sm text-htext rounded-sm outline-none focus:border-accent"
            placeholder="••••••••"
          />
        </div>

        <Button type="submit" disabled={loading} className="w-full mt-2">
          {loading ? 'signing in...' : 'login'}
        </Button>
      </form>

      <p className="text-muted text-sm mt-6">
        no account?{' '}
        <Link to="/register" className="text-accent hover:underline">register</Link>
      </p>
    </Container>
  )
}

export default LoginPage
