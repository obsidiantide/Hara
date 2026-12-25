import { useState } from 'react'
import { useNavigate, Link } from 'react-router-dom'
import { useAuth } from '../context/AuthContext'
import Container from '../components/Container'
import Button from '../components/Button'

const inputClass = 'w-full bg-transparent border border-hborder px-3 py-2 text-sm text-htext rounded-sm outline-none focus:border-accent'

const RegisterPage = () => {
  const [name, setName] = useState('')
  const [email, setEmail] = useState('')
  const [password, setPassword] = useState('')
  const [confirmPassword, setConfirmPassword] = useState('')
  const [error, setError] = useState('')
  const [loading, setLoading] = useState(false)
  const { register } = useAuth()
  const navigate = useNavigate()

  const handleSubmit = async (e) => {
    e.preventDefault()
    setError('')

    if (password !== confirmPassword) {
      setError('passwords do not match')
      return
    }

    if (password.length < 8) {
      setError('password must be at least 8 characters')
      return
    }

    setLoading(true)

    try {
      await register(name, email, password)
      navigate('/')
    } catch (err) {
      setError(err.response?.data?.message || 'registration failed.')
    } finally {
      setLoading(false)
    }
  }

  return (
    <Container className="max-w-[400px]">
      <div className="mt-16">
        <h1 className="text-xl font-bold text-htext">register</h1>
        <p className="text-muted text-sm mt-1">create a new account</p>
      </div>

      {error && (
        <p className="text-red-400 text-sm mt-4">{error}</p>
      )}

      <form onSubmit={handleSubmit} className="mt-8 flex flex-col gap-4">
        <div>
          <label htmlFor="name" className="block text-muted text-xs mb-1">name</label>
          <input id="name" type="text" required value={name} onChange={(e) => setName(e.target.value)} className={inputClass} placeholder="your name" />
        </div>

        <div>
          <label htmlFor="email" className="block text-muted text-xs mb-1">email</label>
          <input id="email" type="email" required value={email} onChange={(e) => setEmail(e.target.value)} className={inputClass} placeholder="you@example.com" />
        </div>

        <div>
          <label htmlFor="password" className="block text-muted text-xs mb-1">password</label>
          <input id="password" type="password" required value={password} onChange={(e) => setPassword(e.target.value)} className={inputClass} placeholder="••••••••" />
        </div>

        <div>
          <label htmlFor="confirmPassword" className="block text-muted text-xs mb-1">confirm password</label>
          <input id="confirmPassword" type="password" required value={confirmPassword} onChange={(e) => setConfirmPassword(e.target.value)} className={inputClass} placeholder="••••••••" />
        </div>

        <Button type="submit" disabled={loading} className="w-full mt-2">
          {loading ? 'creating...' : 'register'}
        </Button>
      </form>

      <p className="text-muted text-sm mt-6">
        already have an account?{' '}
        <Link to="/login" className="text-accent hover:underline">login</Link>
      </p>
    </Container>
  )
}

export default RegisterPage
