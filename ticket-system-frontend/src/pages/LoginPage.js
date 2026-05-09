// src/pages/LoginPage.js
import React, { useState } from 'react';
import { Container, Typography, TextField, Button, Box, Paper, Alert, Link } from '@mui/material';
import { useNavigate } from 'react-router-dom';

function LoginPage() {
    const [email, setEmail] = useState('');
    const [password, setPassword] = useState('');
    const [error, setError] = useState('');
    const navigate = useNavigate();

    const handleSubmit = async (e) => {
        e.preventDefault();
        setError('');

        try {
            const response = await fetch('https://localhost:7260/api/Auth/Login', {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json',
                },
                body: JSON.stringify({ email, password }),
            });

            if (!response.ok) {
                const errorData = await response.json();
                setError(errorData.message || 'Giriş başarısız oldu. Lütfen bilgilerinizi kontrol edin.');
                return;
            }

            const data = await response.json();
            
            // Başarılı giriş durumunda, backend'den gelen token'ı localStorage'a kaydet.
            localStorage.setItem('token', data.token);
            
            // Token'dan kullanıcı bilgilerini çıkar ve sakla
            try {
                const tokenPayload = JSON.parse(atob(data.token.split('.')[1]));
                localStorage.setItem('userEmail', tokenPayload.email || '');
                localStorage.setItem('userDepartment', tokenPayload.department || '');
                localStorage.setItem('userName', tokenPayload.name || '');
            } catch (err) {
                console.warn('Token parsing failed:', err);
            }
            
            // Kullanıcıyı ticket sayfasına yönlendir.
            navigate('/tickets');

        } catch (err) {
            setError('Sunucuya bağlanılamadı. Lütfen backend uygulamasının çalıştığından emin olun.');
            console.error(err);
        }
    };

    return (
        <Container component="main" maxWidth="xs">
            <Box
                sx={{
                    marginTop: 8,
                    display: 'flex',
                    flexDirection: 'column',
                    alignItems: 'center',
                }}
            >
                <Paper elevation={3} sx={{ p: 4, width: '100%' }}>
                    <Typography component="h1" variant="h5" align="center">
                        Giriş Yap
                    </Typography>
                    {error && (
                        <Alert severity="error" sx={{ mt: 2 }}>
                            {error}
                        </Alert>
                    )}
                    <Box component="form" onSubmit={handleSubmit} noValidate sx={{ mt: 1 }}>
                        <TextField
                            margin="normal"
                            required
                            fullWidth
                            id="email"
                            label="E-posta Adresi"
                            name="email"
                            autoComplete="email"
                            autoFocus
                            value={email}
                            onChange={(e) => setEmail(e.target.value)}
                        />
                        <TextField
                            margin="normal"
                            required
                            fullWidth
                            name="password"
                            label="Şifre"
                            type="password"
                            id="password"
                            autoComplete="current-password"
                            value={password}
                            onChange={(e) => setPassword(e.target.value)}
                        />
                        <Button
                            type="submit"
                            fullWidth
                            variant="contained"
                            sx={{ mt: 3, mb: 2 }}
                        >
                            Giriş Yap
                        </Button>
                        <Box textAlign="center">
                            <Link href="/register" variant="body2">
                                Hesabınız yok mu? Kayıt olun
                            </Link>
                        </Box>
                    </Box>
                </Paper>
            </Box>
        </Container>
    );
}

export default LoginPage;