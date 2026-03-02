import { Link, useNavigate } from 'react-router-dom';
import { ShoppingCart, User, LogOut, CakeSlice } from 'lucide-react';
import { useAuth } from '../contexts/AuthContext';
import { useCart } from '../contexts/CartContext';
import './Navbar.css';

export function Navbar() {
    const { user, isAuthenticated, signOut } = useAuth();
    const { totalItems } = useCart();
    const navigate = useNavigate();

    const handleLogout = () => {
        signOut();
        navigate('/');
    };

    return (
        <header className="navbar-container">
            <div className="container navbar-content">
                <Link to="/" className="navbar-logo">
                    <CakeSlice size={32} color="var(--accent-color)" />
                    <span>Loja Bolo</span>
                </Link>

                <nav className="navbar-links">
                    <Link to="/" className="nav-link">Cardápio</Link>

                    <div className="navbar-actions">
                        <Link to="/cart" className="cart-link">
                            <ShoppingCart size={24} />
                            {totalItems > 0 && <span className="cart-badge">{totalItems}</span>}
                        </Link>

                        {isAuthenticated ? (
                            <div className="user-menu">
                                <Link to="/orders" className="user-info">
                                    <User size={20} />
                                    <span>{user?.fullName.split(' ')[0]}</span>
                                </Link>
                                <button onClick={handleLogout} className="logout-btn" title="Sair">
                                    <LogOut size={20} />
                                </button>
                            </div>
                        ) : (
                            <div className="auth-links">
                                <Link to="/login" className="nav-link">Entrar</Link>
                                <Link to="/register" className="btn btn-primary" style={{ padding: '8px 16px' }}>Cadastrar</Link>
                            </div>
                        )}
                    </div>
                </nav>
            </div>
        </header>
    );
}
