import { useEffect, useState } from 'react'
import { Link, useNavigate, useParams } from 'react-router-dom'
import { api, errorText, STATUS, PRIORITY } from '../api'

export default function TaskDetail() {
  const { id } = useParams()
  return <TaskDetailView key={id} id={id} />
}

function TaskDetailView({ id }) {
  const nav = useNavigate()
  const [task, setTask] = useState(null)
  const [error, setError] = useState('')

  useEffect(() => {
    api.get(`/Tasks/${id}`).then((r) => setTask(r.data)).catch((e) => setError(errorText(e)))
  }, [id])

  async function remove() {
    if (!window.confirm('Delete this task?')) return
    try {
      await api.delete(`/Tasks/${id}`)
      nav('/tasks')
    } catch (e) {
      setError(e.response?.status === 403 ? 'Only the creator or an admin can delete this task.' : errorText(e))
    }
  }

  if (!task) return <p>{error || 'Loading task…'}</p>
  return (
    <>
      <div className="heading">
        <div><small>TASK DETAILS</small><h1>{task.title}</h1></div>
        <Link className="primary" to={`/tasks/${id}/edit`}>Edit task</Link>
      </div>
      <article className="panel detail">
        <span className="pill">{STATUS[task.status]}</span>
        <h2>About this task</h2>
        <p>{task.description || 'No description added.'}</p>
        <div className="grid">
          <div><small>Priority</small><b>{PRIORITY[task.priority]}</b></div>
          <div><small>Due date</small><b>{task.dueDate.slice(0, 10)}</b></div>
        </div>
        {error && <p className="error">{error}</p>}
        <button className="delete" onClick={remove}>Delete task</button>
      </article>
    </>
  )
}
