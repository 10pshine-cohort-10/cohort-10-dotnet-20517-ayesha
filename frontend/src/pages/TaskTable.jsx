import { Link } from 'react-router-dom'
import { STATUS, PRIORITY, DONE } from '../api'

export default function TaskTable({ tasks, onToggle }) {
  return (
    <div className="tablewrap">
      <table>
        <thead><tr><th>Task</th><th>Status</th><th>Priority</th><th>Due date</th></tr></thead>
        <tbody>
          {tasks.map((t) => (
            <tr key={t.id} className={t.status === DONE ? 'done' : ''}>
              <td>
                <input type="checkbox" className="check" aria-label={`Mark ${t.title} completed`}
                  checked={t.status === DONE} onChange={() => onToggle(t)} />
                <Link to={`/tasks/${t.id}`}>{t.title}</Link>
                <small>{t.description || 'No description'}</small>
              </td>
              <td><span className={'pill ' + STATUS[t.status].replace(' ', '').toLowerCase()}>{STATUS[t.status]}</span></td>
              <td>{PRIORITY[t.priority]}</td>
              <td>{t.dueDate?.slice(0, 10)}</td>
            </tr>
          ))}
          {!tasks.length && <tr><td colSpan="4" className="empty">No tasks to show.</td></tr>}
        </tbody>
      </table>
    </div>
  )
}
