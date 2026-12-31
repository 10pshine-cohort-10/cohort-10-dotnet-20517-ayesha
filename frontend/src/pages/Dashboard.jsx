import { useEffect, useState } from 'react'
import { Link } from 'react-router-dom'
import { Plus } from 'lucide-react'
import { api, errorText } from '../api'
import TaskTable from './TaskTable'
import useTasks from './useTasks'

const CARDS = [
  ['Completed', 'completedTasks', 'green'],
  ['In progress', 'inProgressTasks', 'blue'],
  ['Pending', 'pendingTasks', 'amber'],
  ['On hold', 'onHoldTasks', 'amber'],
  ['Overdue', 'overdueTasks', 'amber'],
  ['Total', 'totalTasks', 'green'],
]

export default function Dashboard() {
  const { tasks, error, toggle } = useTasks()
  const [summary, setSummary] = useState(null)
  const [failed, setFailed] = useState('')

  
    useEffect(() => {
    let active = true
    api.get('/Dashboard/summary')
      .then((r) => { if (active) { setSummary(r.data); setFailed('') } })
      .catch((e) => { if (active) setFailed(errorText(e)) })
    return () => { active = false }
  }, [tasks])

  return (
    <>
      <div className="heading">
        <div><small>YOUR OVERVIEW</small><h1>Dashboard</h1><p className="muted">What’s moving and what needs attention.</p></div>
        <Link className="primary" to="/tasks/new"><Plus />New task</Link>
      </div>
      {(error || failed) && <p className="error">{error || failed}</p>}
      <div className="stats">
        {CARDS.map(([label, key, color]) => (
          <article className="stat" key={key}><small>{label}</small><strong>{summary?.[key] ?? '—'}</strong><i className={color} /></article>
        ))}
      </div>
      <div className="sectiontitle"><h2>Recent tasks</h2><Link to="/tasks">View all</Link></div>
      <TaskTable tasks={[...tasks].sort((a, b) => b.id - a.id).slice(0, 5)} onToggle={toggle} />
    </>
  )
}
