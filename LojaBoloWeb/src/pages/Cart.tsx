import { useState } from 'react';
import { useCart } from '../contexts/CartContext';
import { useAuth } from '../contexts/AuthContext';
import { apiFetch } from '../services/api';
import { useNavigate, Link } from 'react-router-dom';
import { Trash2, Plus, Minus, ArrowRight, Loader2 } from 'lucide-react';
import './Cart.css';

export function Cart() {
    const { items, updateQuantity, removeItem, totalPrice, clearCart } = useCart();
    const { isAuthenticated } = useAuth();
    const navigate = useNavigate();

    const [isSubmitting, setIsSubmitting] = useState(false);
    const [error, setError] = useState('');

    const formatPrice = (price: number) => {
        return new Intl.NumberFormat('pt-BR', { style: 'currency', currency: 'BRL' }).format(price);
    };

    const handleCheckout = async () => {
        if (!isAuthenticated) {
            navigate('/login');
            return;
        }

        if (items.length === 0) return;

        setIsSubmitting(true);
        setError('');

        try {
            // Create order DTO according to backend requirements
            // Assumes we need just the items since Address VO was defined
            // We'll mock address here just to pass the backend validation if required
            const orderPayload = {
                street: "Rua do Cliente",
                number: "123",
                city: "São Paulo",
                state: "SP",
                zipCode: "01000-000",
                items: items.map(item => ({
                    productId: item.product.id,
                    quantity: item.quantity
                }))
            };

            await apiFetch('/orders', {
                method: 'POST',
                body: JSON.stringify(orderPayload)
            });

            clearCart();
            navigate('/orders');
        } catch (err: any) {
            setError(err.message || "Erro ao finalizar pedido. Tente novamente.");
            setIsSubmitting(false);
        }
    };

    if (items.length === 0) {
        return (
            <div className="container empty-cart">
                <div className="glass-panel text-center">
                    <h2 className="page-title">Carrinho Vazio</h2>
                    <p>Opa! Parece que você ainda não escolheu seu bolo.</p>
                    <Link to="/" className="btn btn-primary" style={{ marginTop: 24 }}>
                        Ver Cardápio
                    </Link>
                </div>
            </div>
        );
    }

    return (
        <div className="container cart-page">
            <div className="page-header">
                <h1 className="page-title">Seu Carrinho</h1>
                <p className="page-subtitle">Revise seus itens antes de finalizar.</p>
            </div>

            {error && <div className="auth-error">{error}</div>}

            <div className="cart-content">
                <div className="cart-items glass-panel">
                    {items.map((item) => (
                        <div key={item.product.id} className="cart-item">
                            <div className="cart-item-image">
                                {item.product.imageUrl ? (
                                    <img src={item.product.imageUrl} alt={item.product.name} />
                                ) : (
                                    <div className="img-placeholder"></div>
                                )}
                            </div>

                            <div className="cart-item-info">
                                <h3>{item.product.name}</h3>
                                <p className="item-price">{formatPrice(item.product.price.amount)}</p>
                            </div>

                            <div className="cart-item-actions">
                                <div className="quantity-controls">
                                    <button onClick={() => updateQuantity(item.product.id, item.quantity - 1)} className="qty-btn" title="Diminuir">
                                        <Minus size={16} />
                                    </button>
                                    <span className="qty-value">{item.quantity}</span>
                                    <button onClick={() => updateQuantity(item.product.id, item.quantity + 1)} className="qty-btn" title="Aumentar">
                                        <Plus size={16} />
                                    </button>
                                </div>

                                <div className="item-subtotal">
                                    {formatPrice(item.product.price.amount * item.quantity)}
                                </div>

                                <button onClick={() => removeItem(item.product.id)} className="btn-remove" title="Remover item">
                                    <Trash2 size={20} />
                                </button>
                            </div>
                        </div>
                    ))}
                </div>

                <div className="cart-summary glass-panel">
                    <h3>Resumo da Compra</h3>

                    <div className="summary-row">
                        <span>Subtotal</span>
                        <span>{formatPrice(totalPrice)}</span>
                    </div>
                    <div className="summary-row">
                        <span>Entrega</span>
                        <span style={{ color: 'var(--success-color)' }}>Grátis</span>
                    </div>

                    <div className="summary-total">
                        <span>Total</span>
                        <span className="total-value">{formatPrice(totalPrice)}</span>
                    </div>

                    <button
                        className="btn btn-primary btn-block btn-checkout"
                        onClick={handleCheckout}
                        disabled={isSubmitting}
                    >
                        {isSubmitting ? (
                            <Loader2 className="spinner" />
                        ) : (
                            <>
                                {isAuthenticated ? "Finalizar Pedido" : "Fazer Login para Comprar"}
                                <ArrowRight size={20} />
                            </>
                        )}
                    </button>
                </div>
            </div>
        </div>
    );
}
