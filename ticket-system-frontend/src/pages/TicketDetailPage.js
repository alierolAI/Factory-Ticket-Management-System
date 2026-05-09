import React, { useState, useEffect } from "react";
import { useParams } from "react-router-dom";
import {
  Container,
  Typography,
  CircularProgress,
  Box,
  Paper,
} from "@mui/material";

function TicketDetailPage() {
  const { id } = useParams(); // URL'den id parametresini alıyoruz
  const [ticket, setTicket] = useState(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);

  useEffect(() => {
    fetch(`https://localhost:7260/api/tickets/${id}`)
      .then((response) => {
        if (!response.ok) {
          throw new Error(`HTTP error: Status is ${response.status}`);
        }
        return response.json();
      })
      .then((actualData) => {
        setTicket(actualData);
        setError(null);
      })
      .catch((err) => {
        setError(err.message);
        setTicket(null);
      })
      .finally(() => {
        setLoading(false);
      });
  }, [id]); // id değiştiğinde useEffect tekrar çalışır

  if (loading) {
    return (
      <Box sx={{ textAlign: "center", mt: 4 }}>
        <CircularProgress />
        <Typography variant="body1">Ticket yükleniyor...</Typography>
      </Box>
    );
  }

  if (error) {
    return (
      <Typography color="error" align="center" sx={{ mt: 4 }}>
        Ticket çekilirken hata oluştu: {error}
      </Typography>
    );
  }

  if (!ticket) {
    return (
      <Typography variant="h5" align="center" sx={{ mt: 4 }}>
        Böyle bir ticket bulunamadı.
      </Typography>
    );
  }

  return (
    <Container maxWidth="md" sx={{ mt: 4 }}>
      <Paper elevation={3} sx={{ p: 4, mt: 3 }}>
        <Typography variant="h5" gutterBottom>
          Başlık: {ticket.title}
        </Typography>
        <Typography variant="body1" color="text.secondary" sx={{ mt: 2 }}>
          **Durum:** {ticket.status}
        </Typography>
        <Typography variant="body1" color="text.secondary">
          **Öncelik:** {ticket.priority || "Belirtilmedi"}
        </Typography>
        <Typography variant="body1" color="text.secondary">
          **Departman:** {ticket.department || "Belirtilmedi"}{" "}
          {/* <<<--- BU SATIRI EKLEYİN */}
        </Typography>
        <Typography variant="body1" color="text.secondary">
          **Oluşturulma Tarihi:**{" "}
          {new Date(ticket.createdDate).toLocaleString()}
        </Typography>
        <Box sx={{ mt: 3 }}>
          <Typography variant="h6" gutterBottom>
            Açıklama:
          </Typography>
          <Typography variant="body1" paragraph>
            {ticket.description}
          </Typography>
        </Box>
      </Paper>
      // ...
    </Container>
  );
}

export default TicketDetailPage;
