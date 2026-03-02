import { useState, useEffect } from 'react';
import { apiFetch } from '../services/api';
import { useAuth } from '../contexts/AuthContext';
import { Navigate } from 'react-router-dom';
import { Loader2, Package, Calendar, MapPin, ReceiptText } from 'lucide-react';
import './Orders.css';

interface OrderItem {
    id: string;
    productName: string;
    quantity: number;
    unitPrice: number;
}

interface Order {
    id: string;
    orderDate: string;
    status: string;
    totalAmount: number;
    items: OrderItem[];
    shippingAddress: {
        street: string;
        number: string;
        city: string;
        state: string;
        zipCode: string;
    }
}

export function Orders() {
    const { isAuthenticated, user, isLoading: authLoading } = useAuth();
    const [orders, setOrders] = useState<Order[]>([]);
    const [isLoading, setIsLoading] = useState(true);
    const [error, setError] = useState('');

    useEffect(() => {
        if (!isAuthenticated) return;

        async function loadOrders() {
            try {
                // Assume backend has a /orders endpoint that returns orders for the logged in user
                const response = await apiFetch<any>('/orders');
                if (response.success) {
                    setOrders(response.data);
                }
            } catch (err: any) {
                setError('Não foi possível carregar seu histórico de pedidos.');
            } finally {
                setIsLoading(false);
            }
        }

        loadOrders();
    }, [isAuthenticated]);

    if (authLoading) return null;

    if (!isAuthenticated) {
        return <Navigate to="/login" replace />;
    }

    const formatPrice = (price: number) => {
        return new Intl.NumberFormat('pt-BR', { style: 'currency', currency: 'BRL' }).format(price);
    };

    const formatDate = (dateString: string) => {
        return new Intl.DateTimeFormat('pt-BR', {
            day: '2-digit', month: 'long', year: 'numeric',
            hour: '2-digit', minute: '2-digit'
        }).format(new Date(dateString));
    };

    const translateStatus = (status: string) => {
        const statusMap: Record<string, string> = {
            'Pending': 'Pendente',
            'Processing': 'Em Preparo',
            'Shipped': 'A Caminho',
            'Delivered': 'Entregue',
            'Cancelled': 'Cancelado'
        };
        return statusMap[status] || status;
    };

    return (
        <div className="container orders-page">
            <div className="page-header">
                <h1 className="page-title">Meus Pedidos</h1>
                <p className="page-subtitle">Olá, {user?.fullName}. Acompanhe aqui o histórico das suas delícias.</p>
            </div>

            {isLoading ? (
                <div className="loading-container">
                    <Loader2 className="spinner" size={48} color="var(--accent-color)" />
                    <p>Buscando seus pedidos...</p>
                </div>
            ) : error ? (
                <div className="auth-error">{error}</div>
            ) : orders.length === 0 ? (
                <div className="empty-state">
                    <Package size={48} style={{ marginBottom: 16, opacity: 0.5 }} />
                    <p>Você ainda não fez nenhum pedido.</p>
                </div>
            ) : (
                <div className="orders-list">
                    {orders.map((order) => (
                        <div key={order.id} className="order-card glass-panel">
                            <div className="order-header">
                                <div className="order-id">
                                    <ReceiptText size={20} />
                                    <span>Pedido #{order.id.substring(0, 8).toUpperCase()}</span>
                                </div>
                                <div className={`status-badge status-${order.status.toLowerCase()}`}>
                                    {translateStatus(order.status)}
                                </div>
                            </div>

                            <div className="order-details">
                                <div className="detail-item">
                                    <Calendar size={18} />
                                    <span>{formatDate(order.orderDate)}</span>
                                </div>
                                <div className="detail-item">
                                    <MapPin size={18} />
                                    <span>
                                        Entrega: {order.shippingAddress.street}, {order.shippingAddress.number} - {order.shippingAddress.city}/{order.shippingAddress.state}
                                    </span>
                                </div>
                            </div>

                            <div className="order-items">
                                <h4>Itens do Pedido</h4>
                                <ul>
                                    {order.items.map(item => (
                                        <li key={item.id}>
                                            <span className="item-qty">{item.quantity}x</span>
                                            <span className="item-name">{item.productName}</span>
                                            <span className="item-price">{formatPrice(item.unitPrice * item.quantity)}</span>
                                        </li>
                                    ))}
                                </ul>
                            </div>

                            <div className="order-footer">
                                <span>Total Gasto:</span>
                                <span className="total-value">{formatPrice(order.totalAmount)}</span>
                            </div>
                        </div>
                    ))}
                </div>
            )}
        </div>
    );
}
