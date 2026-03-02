import { createContext, useContext, useState, useEffect } from 'react';
import type { ReactNode } from 'react';
import { apiFetch } from '../services/api';

interface User {
    id: string;
    fullName: string;
    email: string;
    roles: string[];
}

interface AuthResponse {
    success: boolean;
    message: string;
    data: {
        accessToken: string;
        refreshToken: string;
        expiresAt: string;
        userId: string;
        email: string;
        fullName: string;
        roles: string[];
    };
}

interface AuthContextData {
    user: User | null;
    isAuthenticated: boolean;
    signIn: (credentials: any) => Promise<void>;
    signOut: () => void;
    isLoading: boolean;
}

const AuthContext = createContext<AuthContextData>({} as AuthContextData);

export function AuthProvider({ children }: { children: ReactNode }) {
    const [user, setUser] = useState<User | null>(null);
    const [isLoading, setIsLoading] = useState(true);

    useEffect(() => {
        // Check if user has an active session on mount
        const loadStorageData = () => {
            const storedToken = localStorage.getItem('@LojaBolo:token');
            const storedUser = localStorage.getItem('@LojaBolo:user');

            if (storedToken && storedUser) {
                setUser(JSON.parse(storedUser));
            }
            setIsLoading(false);
        };

        loadStorageData();
    }, []);

    const signIn = async (credentials: any) => {
        try {
            const response = await apiFetch<AuthResponse>('/auth/login', {
                method: 'POST',
                body: JSON.stringify(credentials),
            });

            if (response.success && response.data) {
                const { accessToken, userId, fullName, email, roles } = response.data;
                const loggedUser = { id: userId, fullName, email, roles };

                localStorage.setItem('@LojaBolo:token', accessToken);
                localStorage.setItem('@LojaBolo:user', JSON.stringify(loggedUser));

                setUser(loggedUser);
            }
        } catch (error) {
            console.error("SignIn error:", error);
            throw error;
        }
    };

    const signOut = () => {
        localStorage.removeItem('@LojaBolo:token');
        localStorage.removeItem('@LojaBolo:user');
        setUser(null);
    };

    return (
        <AuthContext.Provider value={{ user, isAuthenticated: !!user, signIn, signOut, isLoading }}>
            {children}
        </AuthContext.Provider>
    );
}

export function useAuth() {
    const context = useContext(AuthContext);
    if (!context) {
        throw new Error('useAuth must be used within an AuthProvider');
    }
    return context;
}
