import { useEffect, useRef ,useState } from 'react'
import { api, errorText, isAdmin } from '../api'

export default function Categories() {
  const admin = isAdmin()
  const [items, setItems] = useState([])
  const [name, setName] = useState('')
  const [error, setError] = useState('')

   const latest = useRef(0)
  const [saving, setSaving] = useState(false)

  const load = () => {
    const request = ++latest.current
    return api.get('/Categories')
      .then((r) => { if (request === latest.current) setItems(r.data) })
      .catch((e) => { if (request === latest.current) setError(errorText(e)) })
  }

  useEffect(() => {
    void load()
  }, [])

  async function run(request) {
    setError('')

    try {
      await request()
    } catch (e) {
      setError(errorText(e))
    }

    await load()
  }

   const add = (e) => {
    e.preventDefault()
    setSaving(true)

    void run(async () => {
      await api.post('/Categories', { name })
      setName('')
    }).finally(() => setSaving(false))
  }

  const getSafeCategoryId = (id) => {
    const categoryId = Number(id)

    if (!Number.isSafeInteger(categoryId) || categoryId <= 0) {
      setError('Invalid category ID.')
      return null
    }

    return encodeURIComponent(String(categoryId))
  }

  const rename = (c) => {
    const categoryId = getSafeCategoryId(c.id)

    if (categoryId === null) return

    const next = window.prompt('New name', c.name)

    if (next) {
      void run(() =>
        api.put(`/Categories/${categoryId}`, {
          name: next,
          rowVersion: c.rowVersion,
        })
      )
    }
  }

  const remove = (c) => {
    const categoryId = getSafeCategoryId(c.id)

    if (categoryId === null) return

    if (window.confirm(`Delete ${c.name}?`)) {
      void run(() => api.delete(`/Categories/${categoryId}`))
    }
  }

  return (
    <>
      <div className="heading">
        <div>
          <small>ORGANISE</small>
          <h1>Categories</h1>
          <p className="muted">
            {admin
              ? 'Group related tasks.'
              : 'Only admins can change categories.'}
          </p>
        </div>
      </div>

      {admin && (
        <form className="row" onSubmit={add}>
          <input
            required
            minLength="2"
            maxLength="100"
            placeholder="New category"
            value={name}
            onChange={(e) => setName(e.target.value)}
          />
          <button type="submit" className="primary">
            Add category
          </button>
        </form>
      )}

      {error && <p className="error">{error}</p>}

      {items.map((c) => (
        <div className="row" key={c.id}>
          <b style={{ flex: 1 }}>{c.name}</b>

          {admin && (
            <>
              <button
                type="button"
                className="secondary"
                onClick={() => rename(c)}
              >
                Rename
              </button>

              <button
                type="button"
                className="secondary"
                onClick={() => remove(c)}
              >
                Delete
              </button>
            </>
          )}
        </div>
      ))}

      {!items.length && (
        <p className="muted">No categories yet.</p>
      )}
    </>
  )
}