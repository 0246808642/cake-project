import { useState } from 'react';
import { useNavigate, Link } from 'react-router-dom';
import { apiFetch } from '../services/api';
import { CakeSlice, Loader2 } from 'lucide-react';
import './AuthForm.css';

export function Register() {
    const [fullName, setFullName] = useState('');
    const [email, setEmail] = useState('');
    const [phone, setPhone] = useState('');
    const [password, setPassword] = useState('');
    const [error, setError] = useState('');
    const [isLoading, setIsLoading] = useState(false);
    const [success, setSuccess] = useState(false);

    const navigate = useNavigate();

    const handleSubmit = async (e: React.FormEvent) => {
        e.preventDefault();
        setError('');
        setIsLoading(true);

        try {
            await apiFetch('/auth/register', {
                method: 'POST',
                body: JSON.stringify({ fullName, email, phone, password }),
            });
            setSuccess(true);
            setTimeout(() => navigate('/login'), 2500);
        } catch (err: any) {
            setError(err.message || 'Falha ao registrar a conta. Verifique os dados.');
        } finally {
            setIsLoading(false);
        }
    };

    if (success) {
        return (
            <div className="auth-container">
                <div className="auth-card glass-panel" style={{ textAlign: 'center' }}>
                    <CakeSlice size={48} color="var(--success-color)" style={{ margin: '0 auto 16px' }} />
                    <h2 style={{ color: 'var(--success-color)' }}>Cadastro Realizado!</h2>
                    <p>Sua conta foi criada com sucesso. Você será redirecionado para o login.</p>
                </div>
            </div>
        );
    }

    return (
        <div className="auth-container">
            <div className="auth-card glass-panel">
                <div className="auth-header">
                    <CakeSlice size={48} color="var(--accent-color)" />
                    <h2>Criar Conta</h2>
                    <p>Junte-se à nossa Loja de Bolo</p>
                </div>

                {error && <div className="auth-error">{error}</div>}

                <form onSubmit={handleSubmit} className="auth-form">
                    <div className="input-group">
                        <label htmlFor="name">Nome Completo</label>
                        <input
                            type="text"
                            id="name"
                            value={fullName}
                            onChange={(e) => setFullName(e.target.value)}
                            required
                        />
                    </div>
                    <div className="input-group">
                        <label htmlFor="email">E-mail</label>
                        <input
                            type="email"
                            id="email"
                            value={email}
                            onChange={(e) => setEmail(e.target.value)}
                            required
                        />
                    </div>
                    <div className="input-group">
                        <label htmlFor="phone">Telefone</label>
                        <input
                            type="text"
                            id="phone"
                            value={phone}
                            onChange={(e) => setPhone(e.target.value)}
                        />
                    </div>
                    <div className="input-group">
                        <label htmlFor="password">Senha</label>
                        <input
                            type="password"
                            id="password"
                            value={password}
                            onChange={(e) => setPassword(e.target.value)}
                            required
                        />
                    </div>

                    <button type="submit" className="btn btn-primary btn-block" disabled={isLoading}>
                        {isLoading ? <Loader2 className="spinner" /> : 'Cadastrar'}
                    </button>
                </form>

                <div className="auth-footer">
                    <p>Já tem uma conta? <Link to="/login">Entre aqui</Link></p>
                </div>
            </div>
        </div>
    );
}
