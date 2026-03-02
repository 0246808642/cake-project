import './Footer.css';
import { CakeSlice, Instagram, Twitter, Facebook } from 'lucide-react';

export function Footer() {
    return (
        <footer className="footer-container">
            <div className="container footer-content">
                <div className="footer-brand">
                    <div className="footer-logo">
                        <CakeSlice size={28} color="var(--accent-color)" />
                        <span>Loja Bolo</span>
                    </div>
                    <p>Bolos artesanais para momentos inesquecíveis. Feitos com amor, dedicação e os melhores ingredientes.</p>
                </div>

                <div className="footer-links">
                    <h4>Navegação</h4>
                    <a href="/">Cardápio</a>
                    <a href="#">Sobre Nós</a>
                    <a href="#">Contato</a>
                </div>

                <div className="footer-social">
                    <h4>Siga-nos</h4>
                    <div className="social-icons">
                        <a href="#" className="social-icon"><Instagram size={24} /></a>
                        <a href="#" className="social-icon"><Twitter size={24} /></a>
                        <a href="#" className="social-icon"><Facebook size={24} /></a>
                    </div>
                </div>
            </div>
            <div className="footer-bottom">
                <p>&copy; {new Date().getFullYear()} Loja de Bolo. Todos os direitos reservados.</p>
            </div>
        </footer>
    );
}
