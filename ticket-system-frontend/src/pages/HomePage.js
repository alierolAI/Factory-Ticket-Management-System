import React from 'react';
import { Container, Typography, Box } from '@mui/material';

function HomePage() {
  return (
    <Container maxWidth="md" sx={{ mt: 4 }}>
      <Box sx={{ my: 4, textAlign: 'center' }}>
        <Typography variant="h3" component="h1" gutterBottom>
          Ticket Sistemi Uygulamasına Hoş Geldiniz
        </Typography>
        <Typography variant="body1">
          Bu uygulama, ASP.NET Core API ve React kullanılarak geliştirilmiştir.
        </Typography>
      </Box>
    </Container>
  );
}

export default HomePage;