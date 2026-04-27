import { useState, useEffect, useCallback } from 'react';
import { getTasks, createTask, updateTask, deleteTask } from '../api/client';
import TaskCard from '../components/TaskCard';
import TaskForm from '../components/TaskForm';
import Navbar from '../components/Navbar';

const FILTER_OPTIONS = ['all', 'pending', 'in-progress', 'completed'];

export default function TasksPage() {
  const [tasks, setTasks] = useState([]);
  const [filter, setFilter] = useState('all');
  const [loading, setLoading] = useState(true);
  const [saving, setSaving] = useState(false);
  const [error, setError] = useState('');
  const [showForm, setShowForm] = useState(false);
  const [editingTask, setEditingTask] = useState(null);

  const fetchTasks = useCallback(async () => {
    setLoading(true);
    setError('');
    try {
      const data = await getTasks();
      setTasks(data);
    } catch (err) {
      setError(err.message);
    } finally {
      setLoading(false);
    }
  }, []);

  useEffect(() => {
    fetchTasks();
  }, [fetchTasks]);

  const filteredTasks = filter === 'all' ? tasks : tasks.filter((t) => t.status === filter);

  async function handleCreate(formData) {
    setSaving(true);
    try {
      const created = await createTask(formData);
      setTasks((prev) => [created, ...prev]);
      setShowForm(false);
    } finally {
      setSaving(false);
    }
  }

  async function handleUpdate(formData) {
    setSaving(true);
    try {
      const updated = await updateTask(editingTask.id, formData);
      setTasks((prev) => prev.map((t) => (t.id === updated.id ? updated : t)));
      setEditingTask(null);
    } finally {
      setSaving(false);
    }
  }

  async function handleDelete(id) {
    if (!window.confirm('Delete this task?')) return;
    try {
      await deleteTask(id);
      setTasks((prev) => prev.filter((t) => t.id !== id));
    } catch (err) {
      setError(err.message);
    }
  }

  return (
    <>
      <Navbar />
      <main className="main-content">
        <div className="tasks-header">
          <h2>My Tasks</h2>
          <button className="btn btn-primary" onClick={() => { setShowForm(true); setEditingTask(null); }}>
            + New Task
          </button>
        </div>

        {error && <div className="alert alert-error">{error}</div>}

        {(showForm || editingTask) && (
          <div className="modal-overlay">
            <div className="modal">
              <h3>{editingTask ? 'Edit Task' : 'New Task'}</h3>
              <TaskForm
                initial={editingTask}
                onSubmit={editingTask ? handleUpdate : handleCreate}
                onCancel={() => { setShowForm(false); setEditingTask(null); }}
                loading={saving}
              />
            </div>
          </div>
        )}

        <div className="filter-tabs">
          {FILTER_OPTIONS.map((f) => (
            <button
              key={f}
              className={`filter-tab ${filter === f ? 'active' : ''}`}
              onClick={() => setFilter(f)}
            >
              {f.charAt(0).toUpperCase() + f.slice(1).replace('-', ' ')}
              {f !== 'all' && (
                <span className="filter-count">
                  {tasks.filter((t) => t.status === f).length}
                </span>
              )}
              {f === 'all' && <span className="filter-count">{tasks.length}</span>}
            </button>
          ))}
        </div>

        {loading ? (
          <div className="loading-state">Loading tasks…</div>
        ) : filteredTasks.length === 0 ? (
          <div className="empty-state">
            <p>No tasks found.</p>
            <button className="btn btn-primary" onClick={() => setShowForm(true)}>
              Create your first task
            </button>
          </div>
        ) : (
          <div className="task-grid">
            {filteredTasks.map((task) => (
              <TaskCard
                key={task.id}
                task={task}
                onEdit={(t) => { setEditingTask(t); setShowForm(false); }}
                onDelete={handleDelete}
              />
            ))}
          </div>
        )}
      </main>
    </>
  );
}
