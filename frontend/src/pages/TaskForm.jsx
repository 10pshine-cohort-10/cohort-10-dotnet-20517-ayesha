import { useEffect, useState } from 'react'
import { Link, useNavigate, useParams } from 'react-router-dom'
import { api, errorText, STATUS, PRIORITY } from '../api'

const EMPTY = { title: '', description: '', status: 0, priority: 1, dueDate: '', categoryId: '', assignedToId: '' }

export default function TaskForm() {
  const { id } = useParams()
  const nav = useNavigate()
  const [form, setForm] = useState(EMPTY)
  const [categories, setCategories] = useState([])
  const [users, setUsers] = useState([])
  const [error, setError] = useState('')
  const [busy, setBusy] = useState(false)
  const [loadedId, setLoadedId] = useState(null)
  const loading = Boolean(id) && loadedId !== id
  const change = (e) => setForm({ ...form, [e.target.name]: e.target.value })

  useEffect(() => {
    const fail = (e) => setError(errorText(e))
    api.get('/Categories').then((r) => setCategories(r.data)).catch(fail)
    api.get('/Users').then((r) => setUsers(r.data)).catch(fail)
    if (id) {
      api.get('/Tasks').then((r) => {
        const task = r.data.find((t) => t.id === Number(id))
        setLoadedId(id)
        if (!task) return setError('Task not found.')
        setForm({ ...task, dueDate: task.dueDate.slice(0, 10), categoryId: task.categoryId ?? '' })
      }).catch(fail)
    } else setForm(EMPTY)
  }, [id])

  async function save(e) {
    e.preventDefault()
    setBusy(true)
    setError('')
    const body = {
      ...form,
      status: Number(form.status),
      priority: Number(form.priority),
      categoryId: form.categoryId ? Number(form.categoryId) : null,
      assignedToId: form.assignedToId || null,
    }
    try {
      if (id) await api.put(`/Tasks/${id}`, body)
      else await api.post('/Tasks', body)
      nav('/tasks')
    } catch (x) {
      setError(errorText(x))
    } finally {
      setBusy(false)
    }
  }

  const select = (name, label, options) => (
    <label>{label}
      <select name={name} value={form[name]} onChange={change}>
        {options.map(([value, text]) => <option key={value} value={value}>{text}</option>)}
      </select>
    </label>
  )

  return (
    <>
      <div className="heading"><div><small>TASK MANAGEMENT</small><h1>{id ? 'Edit task' : 'Create a task'}</h1></div></div>
      <form className="panel form" onSubmit={save}>
        <fieldset disabled={loading} style={{ display: 'contents' }}>
        <label>Task title<input name="title" required maxLength="100" value={form.title} onChange={change} /></label>
        <label>Description<textarea name="description" rows="4" maxLength="500" value={form.description} onChange={change} /></label>
        <div className="grid">
          {id && select('status', 'Status', STATUS.map((s, i) => [i, s]))}
          {select('priority', 'Priority', PRIORITY.map((p, i) => [i, p]))}
          <label>Due date<input type="date" name="dueDate" required value={form.dueDate} onChange={change} /></label>
          {select('categoryId', 'Category', [['', 'None'], ...categories.map((c) => [c.id, c.name])])}
          {select('assignedToId', 'Assign to', [['', id ? 'Keep current' : 'Me'], ...users.map((u) => [u.id, u.fullName])])}
        </div>
        {error && <p className="error">{error}</p>}
        <div className="actions">
          <Link className="secondary" to="/tasks">Cancel</Link>
          <button type="submit" className="primary" disabled={busy}>{busy ? 'Saving…' : 'Save task'}</button>
        </div>
        </fieldset>
      </form>
    </>
  )
}
