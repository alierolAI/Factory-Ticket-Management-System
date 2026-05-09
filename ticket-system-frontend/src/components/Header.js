// src/components/Header.js dosyasının son hali
import React from 'react';
import { AppBar, Toolbar, Typography, Button } from '@mui/material';
import { Link } from 'react-router-dom';

function Header() {
  return (
    <AppBar position="static">
      <Toolbar>
        <Typography variant="h6" component="div" sx={{ flexGrow: 1 }}>
          <Link to="/" style={{ textDecoration: 'none', color: 'inherit' }}>
            Ticket System
          </Link>
        </Typography>
         
        <Button color="inherit" component={Link} to="/">Ana Sayfa</Button>
        <Button color="inherit" component={Link} to="/tickets">Ticket'lar</Button>
        <Button color="inherit" component={Link} to="/tickets/new">Yeni Ticket</Button>
        <Button color="inherit" component={Link} to="/login">Giriş Yap</Button>
        <Button color="inherit" component={Link} to="/register">Kayıt Ol</Button>
      </Toolbar>
    </AppBar>
  );
}

export default Header;