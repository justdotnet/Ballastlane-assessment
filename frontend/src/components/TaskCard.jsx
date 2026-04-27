const STATUS_CLASSES = {
  pending: 'badge badge-pending',
  'in-progress': 'badge badge-progress',
  completed: 'badge badge-done',
};

function formatDate(iso) {
  if (!iso) return '';
  return new Date(iso).toLocaleDateString(undefined, { year: 'numeric', month: 'short', day: 'numeric' });
}

export default function TaskCard({ task, onEdit, onDelete }) {
  return (
    <div className="task-card">
      <div className="task-card-header">
        <h3 className="task-title">{task.title}</h3>
        <span className={STATUS_CLASSES[task.status] || 'badge'}>{task.status}</span>
      </div>
      {task.description && <p className="task-description">{task.description}</p>}
      <div className="task-card-footer">
        <span className="task-due">Due: {formatDate(task.dueDate)}</span>
        <div className="task-actions">
          <button className="btn btn-sm btn-secondary" onClick={() => onEdit(task)}>
            Edit
          </button>
          <button className="btn btn-sm btn-danger" onClick={() => onDelete(task.id)}>
            Delete
          </button>
        </div>
      </div>
    </div>
  );
}
