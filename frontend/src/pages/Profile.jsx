import { useEffect, useState } from 'react'
import { api, errorText } from '../api'

export default function Profile({ onLogout }) {
  const [user, setUser] = useState(null)
  const [error, setError] = useState('')

  useEffect(() => {
    api.get('/Profile/me').then((r) => setUser(r.data)).catch((e) => setError(errorText(e)))
  }, [])

  return (
    <>
      <div className="heading"><div><small>ACCOUNT</small><h1>Your profile</h1></div></div>
      {error && <p className="error">{error}</p>}
      {user && (
        <article className="panel profile">
          <div className="profileavatar">{(user.fullName || user.email || 'U')[0].toUpperCase()}</div>
          <div>
            <h2>{user.fullName}</h2>
            <p>{user.email}</p>
            <span className="pill">{[].concat(user.roles || user.role || 'User').join(', ')}</span>
          </div>
        </article>
      )}
      <p><button className="secondary" onClick={onLogout}>Sign out</button></p>
    </>
  )
}
