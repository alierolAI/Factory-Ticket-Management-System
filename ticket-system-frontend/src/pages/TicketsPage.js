// src/pages/TicketsPage.js

import React, { useEffect, useState } from 'react';
import { Container, Typography, CircularProgress, Alert, Box, Paper, Button } from '@mui/material';
import { getAuthHeaders, logout } from '../utils/auth';

function TicketsPage() {
    const [tickets, setTickets] = useState([]);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState(null);

    useEffect(() => {
        const fetchTickets = async () => {
            try {
                setLoading(true);
                setError(null);

                // Auth headers'ı al (token kontrolü dahil)
                const headers = getAuthHeaders();

                // API isteğini, Authorization başlığını ekleyerek yapıyoruz.
                const response = await fetch('https://localhost:7260/api/Tickets', {
                    headers: headers
                });

                if (!response.ok) {
                    const errorText = await response.text();
                    throw new Error(`API'den veri çekilirken hata oluştu: ${errorText}. Status: ${response.status}`);
                }

                const data = await response.json();
                setTickets(data);
            } catch (err) {
                console.error("API isteği sırasında hata oluştu:", err);
                
                // Token hatası varsa logout yap
                if (err.message.includes('Geçerli token bulunamadı')) {
                    logout();
                    return;
                }
                
                setError(err.message);
            } finally {
                setLoading(false);
            }
        };

        fetchTickets();
    }, []);

    // ... (rest of your component's rendering logic)

    if (loading) {
        return (
            <Box sx={{ display: 'flex', justifyContent: 'center', mt: 4 }}>
                <CircularProgress />
            </Box>
        );
    }

    if (error) {
        return (
            <Container maxWidth="md" sx={{ mt: 4 }}>
                <Alert severity="error">{error}</Alert>
            </Container>
        );
    }

    return (
        <Container maxWidth="md" sx={{ mt: 4 }}>
            <Typography variant="h4" component="h1" gutterBottom>
                Departmanınıza Ait Ticketlar
            </Typography>
            
            {/* Kullanıcı bilgilerini göster */}
            <Paper sx={{ p: 2, mb: 3, bgcolor: 'primary.light', color: 'white' }}>
                <Box display="flex" justifyContent="space-between" alignItems="center">
                    <Box>
                        <Typography variant="h6" gutterBottom>
                            Hoş Geldiniz, {localStorage.getItem('userName') || 'Kullanıcı'}!
                        </Typography>
                        <Typography variant="body2">
                            E-posta: {localStorage.getItem('userEmail') || 'N/A'} | 
                            Departman: {localStorage.getItem('userDepartment') || 'Belirtilmemiş'}
                        </Typography>
                    </Box>
                    <Button 
                        variant="outlined" 
                        color="inherit" 
                        onClick={logout}
                        sx={{ color: 'white', borderColor: 'white' }}
                    >
                        Çıkış Yap
                    </Button>
                </Box>
            </Paper>
            {tickets.length > 0 ? (
                <Box>
                    {tickets.map(ticket => (
                        <Paper key={ticket.id} sx={{ p: 2, mb: 2 }}>
                            <Typography variant="h6">{ticket.title}</Typography>
                            <Typography variant="body2" color="text.secondary">Durum: {ticket.status}</Typography>
                            <Typography variant="body2" color="text.secondary">Öncelik: {ticket.priority || 'Belirtilmedi'}</Typography>
                            <Typography variant="body2" color="text.secondary">Oluşturulma Tarihi: {new Date(ticket.createdDate).toLocaleDateString()}</Typography>
                        </Paper>
                    ))}
                </Box>
            ) : (
                <Alert severity="info">Görüntülenecek ticket bulunamadı.</Alert>
            )}
        </Container>
    );
}

export default TicketsPage;