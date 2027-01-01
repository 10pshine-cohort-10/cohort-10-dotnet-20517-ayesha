import { useEffect, useRef , useState } from 'react'
import { api, errorText, DONE } from '../api'

export default function useTasks() {
  const [tasks, setTasks] = useState([])
  const [error, setError] = useState('')
    const latest = useRef(0)
    const load = () => {
    const request = ++latest.current
    return api.get('/Tasks')
      .then((r) => { if (request === latest.current) setTasks(r.data) })
      .catch((e) => { if (request === latest.current) setError(errorText(e)) })
  }

  useEffect(() => {
  void load()
}, [])

async function toggle(task) {
  const taskId = Number(task.id);

  if (!Number.isSafeInteger(taskId) || taskId <= 0) {
    setError('Invalid task ID.');
    return;
  }

  setError('');

  try {
    await api.patch(`/Tasks/${taskId}/status`, {
      status: task.status === DONE ? 0 : DONE,
      rowVersion: task.rowVersion,
    });
  } catch (e) {
    setError(errorText(e));
  }

  await load();
}

  return { tasks, error, toggle }
}
