import { useState } from 'react'
import { Link } from 'react-router-dom'
import { Plus, Search } from 'lucide-react'
import { STATUS, PRIORITY } from '../api'
import TaskTable from './TaskTable'
import useTasks from './useTasks'

export default function Tasks() {
  const { tasks, error, toggle } = useTasks()
  const [search, setSearch] = useState('')
  const [status, setStatus] = useState('')
  const [priority, setPriority] = useState('')

  const list = tasks.filter((t) =>
    (status === '' || t.status === Number(status)) &&
    (priority === '' || t.priority === Number(priority)) &&
    `${t.title} ${t.description}`.toLowerCase().includes(search.toLowerCase()))

  return (
    <>
      <div className="heading">
        <div><small>KEEP THINGS MOVING</small><h1>Tasks</h1><p className="muted">One clear next step at a time.</p></div>
        <Link className="primary" to="/tasks/new"><Plus />New task</Link>
      </div>
      <div className="filters">
        <div><Search /><input placeholder="Search tasks…" value={search} onChange={(e) => setSearch(e.target.value)} /></div>
        <select aria-label="Status" value={status} onChange={(e) => setStatus(e.target.value)}>
          <option value="">All statuses</option>
          {STATUS.map((s, i) => <option key={s} value={i}>{s}</option>)}
        </select>
        <select aria-label="Priority" value={priority} onChange={(e) => setPriority(e.target.value)}>
          <option value="">All priorities</option>
          {PRIORITY.map((p, i) => <option key={p} value={i}>{p}</option>)}
        </select>
      </div>
      {error && <p className="error">{error}</p>}
      <TaskTable tasks={list} onToggle={toggle} />
    </>
  )
}
