import { useAuth } from '../context/AuthContext';

export default function Navbar() {
  const { user, logout } = useAuth();

  return (
    <nav className="navbar">
      <div className="navbar-brand">
        <span className="navbar-logo">✓</span> Task Manager
      </div>
      {user && (
        <div className="navbar-user">
          <span>Hi, {user.username}</span>
          <button className="btn btn-sm btn-secondary" onClick={logout}>
            Sign Out
          </button>
        </div>
      )}
    </nav>
  );
}
