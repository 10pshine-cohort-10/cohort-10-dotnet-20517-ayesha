import { useState } from 'react'
import { Link, useNavigate } from 'react-router-dom'
import { CheckCircle2 } from 'lucide-react'
import { api, errorText } from '../api'

export default function Auth({ mode, onLogin, themeButton }) {
  const nav = useNavigate()
  const register = mode === 'register'
  const [form, setForm] = useState({ fullName: '', email: '', password: '' })
  const [error, setError] = useState('')
  const [busy, setBusy] = useState(false)
  const change = (e) => setForm({ ...form, [e.target.name]: e.target.value })

  async function submit(e) {
    e.preventDefault()
    setBusy(true)
    setError('')
    try {
      const { data } = await api.post(register ? '/Auth/register' : '/Auth/login', form)
      if (register) nav('/login')
      else {
        onLogin(data)
        nav('/')
      }
    } catch (x) {
      setError(errorText(x))
    } finally {
      setBusy(false)
    }
  }

  return (
    <main className="auth">
      {themeButton}
      <section className="authbox">
        <div className="logo"><CheckCircle2 /> taskflow<span>.</span></div>
        <small>{register ? 'GET STARTED' : 'WELCOME BACK'}</small>
        <h1>{register ? 'Create your account.' : 'Good to see you.'}</h1>
        <p className="muted">{register ? 'A focused space for the work that matters.' : 'Sign in to pick up where you left off.'}</p>
        <form onSubmit={submit}>
          {register && <label>Full name<input name="fullName" required value={form.fullName} onChange={change} /></label>}
          <label>Email address<input name="email" type="email" required value={form.email} onChange={change} /></label>
          <label>Password<input name="password" type="password" required minLength={register ? 8 : 1} value={form.password} onChange={change} /></label>
          {error && <p className="error">{error}</p>}
          <button type="submit" className="primary" disabled={busy}>{busy ? 'Please wait…' : register ? 'Create account' : 'Sign in'}</button>
        </form>
        <p className="switch">
          {register
            ? <>Already registered? <Link to="/login">Sign in</Link></>
            : <>New to Taskflow? <Link to="/register">Create an account</Link></>}
        </p>
      </section>
    </main>
  )
}
