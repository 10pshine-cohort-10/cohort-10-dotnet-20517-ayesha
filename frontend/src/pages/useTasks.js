import { useEffect, useState } from 'react'
import { api, errorText, DONE } from '../api'

export default function useTasks() {
  const [tasks, setTasks] = useState([])
  const [error, setError] = useState('')
  const load = () => api.get('/Tasks').then((r) => setTasks(r.data)).catch((e) => setError(errorText(e)))

  useEffect(() => { load() }, [])

  async function toggle(task) {
    setError('')
    try {
      // unticking a completed task puts it back to Pending
      await api.patch(`/Tasks/${task.id}/status`, {
        status: task.status === DONE ? 0 : DONE,
        rowVersion: task.rowVersion,
      })
    } catch (e) {
      setError(errorText(e))
    }
    await load()
  }

  return { tasks, error, toggle }
}
