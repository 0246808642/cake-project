import { useState, useEffect } from 'react';
import { apiFetch } from '../services/api';
import { useCart } from '../contexts/CartContext';
import type { Product } from '../contexts/CartContext';
import { ShoppingBag, Loader2, CakeSlice } from 'lucide-react';
import './Home.css';

interface Category {
    id: string;
    name: string;
}

export function Home() {
    const [products, setProducts] = useState<Product[]>([]);
    const [categories, setCategories] = useState<Category[]>([]);
    const [activeCategory, setActiveCategory] = useState<string>('all');
    const [isLoading, setIsLoading] = useState(true);
    const [error, setError] = useState('');

    const { addItem } = useCart();

    useEffect(() => {
        async function loadData() {
            try {
                const [prodRes, catRes] = await Promise.all([
                    apiFetch<any>('/products'),
                    apiFetch<any>('/categories')
                ]);

                if (prodRes.success) setProducts(prodRes.data);
                if (catRes.success) setCategories(catRes.data);
            } catch (err: any) {
                setError('Não foi possível carregar o cardápio no momento.');
            } finally {
                setIsLoading(false);
            }
        }

        loadData();
    }, []);

    const handleAddToCart = (product: Product) => {
        addItem(product, 1);
    };

    const filteredProducts = activeCategory === 'all'
        ? products
        : products.filter((p: any) => p.categoryId === activeCategory);

    if (isLoading) {
        return (
            <div className="container loading-container">
                <Loader2 className="spinner" size={48} color="var(--accent-color)" />
                <p>Carregando as delícias...</p>
            </div>
        );
    }

    if (error) {
        return (
            <div className="container">
                <div className="auth-error" style={{ marginTop: 40 }}>{error}</div>
            </div>
        );
    }

    return (
        <div className="home-container">
            {/* Hero Section */}
            <section className="hero-section">
                <div className="hero-overlay"></div>
                <div className="container hero-content">
                    <h1>Momentos Doces, <br />Lembranças Eternas</h1>
                    <p>Descubra nossa seleção premium de bolos artesanais, feitos para celebrar a vida.</p>
                    <a href="#menu" className="btn btn-primary" style={{ marginTop: 24, padding: '16px 32px', fontSize: '1.1rem' }}>
                        Ver Cardápio
                    </a>
                </div>
            </section>

            {/* Menu / Categories */}
            <section id="menu" className="container menu-section">
                <div className="page-header center">
                    <h2 className="page-title">Nosso Cardápio</h2>
                    <p className="page-subtitle">Escolha a perfeição em forma de bolo.</p>
                </div>

                <div className="category-filters">
                    <button
                        className={`category-btn ${activeCategory === 'all' ? 'active' : ''}`}
                        onClick={() => setActiveCategory('all')}
                    >
                        Todos
                    </button>
                    {categories.map(cat => (
                        <button
                            key={cat.id}
                            className={`category-btn ${activeCategory === cat.id ? 'active' : ''}`}
                            onClick={() => setActiveCategory(cat.id)}
                        >
                            {cat.name}
                        </button>
                    ))}
                </div>

                <div className="products-grid">
                    {filteredProducts.map(product => (
                        <div key={product.id} className="product-card glass-panel">
                            <div className="product-image-container">
                                {product.imageUrl ? (
                                    <img src={product.imageUrl} alt={product.name} className="product-image" />
                                ) : (
                                    <div className="product-image-fallback">
                                        <CakeSlice size={48} color="rgba(255,255,255,0.2)" />
                                    </div>
                                )}
                                <div className="price-tag">
                                    {new Intl.NumberFormat('pt-BR', { style: 'currency', currency: product.price.currency }).format(product.price.amount)}
                                </div>
                            </div>
                            <div className="product-info">
                                <h3>{product.name}</h3>
                                <p>{product.description}</p>
                                <button className="btn btn-primary btn-add-cart" onClick={() => handleAddToCart(product)}>
                                    <ShoppingBag size={20} />
                                    Adicionar
                                </button>
                            </div>
                        </div>
                    ))}
                </div>

                {filteredProducts.length === 0 && (
                    <div className="empty-state">
                        <p>Nenhum bolo encontrado nesta categoria.</p>
                    </div>
                )}
            </section>
        </div>
    );
}
