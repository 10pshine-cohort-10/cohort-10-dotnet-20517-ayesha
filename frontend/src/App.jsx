import { useEffect, useState } from 'react'
import { Routes, Route, NavLink, Navigate } from 'react-router-dom'
import { Sun, Moon, LayoutDashboard, ListTodo, UserRound, Tags, LogOut, CheckCircle2 } from 'lucide-react'
import Auth from './pages/Auth'
import Dashboard from './pages/Dashboard'
import Tasks from './pages/Tasks'
import TaskForm from './pages/TaskForm'
import TaskDetail from './pages/TaskDetail'
import Categories from './pages/Categories'
import Profile from './pages/Profile'

export default function App() {
  const [theme, setTheme] = useState(localStorage.getItem('tf_theme') || 'light')
  const [token, setToken] = useState(localStorage.getItem('tf_token'))
  const name = localStorage.getItem('tf_name') || 'Account'

  useEffect(() => {
    document.documentElement.dataset.theme = theme
    localStorage.setItem('tf_theme', theme)
  }, [theme])

  const themeButton = (
    <button className="theme" aria-label="Change theme" onClick={() => setTheme(theme === 'light' ? 'dark' : 'light')}>
      {theme === 'light' ? <Moon /> : <Sun />}
    </button>
  )
  const login = (data) => {
    localStorage.setItem('tf_token', data.token)
    localStorage.setItem('tf_name', data.fullName)
    setToken(data.token)
  }
  const logout = () => {
    localStorage.removeItem('tf_token')
    setToken(null)
  }

  if (!token) {
    return (
      <Routes>
        <Route path="/register" element={<Auth key="r" mode="register" themeButton={themeButton} />} />
        <Route path="/login" element={<Auth key="l" mode="login" onLogin={login} themeButton={themeButton} />} />
        <Route path="*" element={<Navigate to="/login" replace />} />
      </Routes>
    )
  }

  return (
    <div className="shell">
      <aside>
        <div className="logo"><CheckCircle2 /> taskflow<span>.</span></div>
        <small>WORKSPACE</small>
        <nav>
          <NavLink to="/" end><LayoutDashboard />Overview</NavLink>
          <NavLink to="/tasks"><ListTodo />My tasks</NavLink>
          <NavLink to="/categories"><Tags />Categories</NavLink>
          <NavLink to="/profile"><UserRound />Profile</NavLink>
        </nav>
        <button className="logout" onClick={logout}><LogOut />Sign out</button>
      </aside>
      <main className="main">
        <header>
          <span>PERSONAL WORKSPACE</span>
          <div>{themeButton}<UserRound size={16} /><b>{name}</b></div>
        </header>
        <div className="content">
          <Routes>
            <Route path="/" element={<Dashboard />} />
            <Route path="/tasks" element={<Tasks />} />
            <Route path="/tasks/new" element={<TaskForm />} />
            <Route path="/tasks/:id" element={<TaskDetail />} />
            <Route path="/tasks/:id/edit" element={<TaskForm />} />
            <Route path="/categories" element={<Categories />} />
            <Route path="/profile" element={<Profile onLogout={logout} />} />
            <Route path="*" element={<Navigate to="/" replace />} />
          </Routes>
        </div>
      </main>
    </div>
  )
}
