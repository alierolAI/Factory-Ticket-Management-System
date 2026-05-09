// src/utils/auth.js

export const isTokenValid = () => {
    const token = localStorage.getItem('token');
    if (!token) return false;

    try {
        const payload = JSON.parse(atob(token.split('.')[1]));
        const currentTime = Date.now() / 1000;
        
        if (payload.exp < currentTime) {
            // Token süresi dolmuş, localStorage'ı temizle
            localStorage.removeItem('token');
            localStorage.removeItem('userEmail');
            localStorage.removeItem('userDepartment');
            localStorage.removeItem('userName');
            return false;
        }
        
        return true;
    } catch (error) {
        console.error('Token parsing error:', error);
        return false;
    }
};

export const getAuthHeaders = () => {
    const token = localStorage.getItem('token');
    if (!token || !isTokenValid()) {
        throw new Error('Geçerli token bulunamadı. Lütfen tekrar giriş yapın.');
    }
    
    return {
        'Authorization': `Bearer ${token}`,
        'Content-Type': 'application/json'
    };
};

export const logout = () => {
    localStorage.removeItem('token');
    localStorage.removeItem('userEmail');
    localStorage.removeItem('userDepartment');
    localStorage.removeItem('userName');
    window.location.href = '/login';
}; 