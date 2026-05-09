import React, { useState } from "react";
import {
  Container,
  Typography,
  TextField,
  Button,
  Box,
  MenuItem,
  FormControl,
  InputLabel,
  Select,
} from "@mui/material";
import { useNavigate } from "react-router-dom";

function NewTicketPage() {
  const [title, setTitle] = useState("");
  const [description, setDescription] = useState("");
  const [priority, setPriority] = useState("Low");
  const [status, setStatus] = useState("New");
  const [department, setDepartment] = useState("IT"); // <<<--- YENİ STATE EKLE

  const navigate = useNavigate();

  const handleSubmit = (e) => {
    e.preventDefault();

    const newTicket = {
      title,
      description,
      priority,
      status,
      department, // <<<--- DEPARTMENT BİLGİSİNİ EKLE
    };

    fetch("https://localhost:7260/api/tickets", {
      method: "POST",
      headers: {
        "Content-Type": "application/json",
      },
      body: JSON.stringify(newTicket),
    })
      .then((response) => {
        if (!response.ok) {
          throw new Error(`HTTP error: Status is ${response.status}`);
        }
        return response.json();
      })
      .then((data) => {
        console.log("Success:", data);
        alert("Yeni ticket başarıyla oluşturuldu!");
        navigate("/tickets");
      })
      .catch((error) => {
        console.error("Error:", error);
        alert("Hata oluştu, ticket oluşturulamadı.");
      });
  };

  return (
    <Container maxWidth="sm" sx={{ mt: 4 }}>
      <Typography variant="h4" component="h1" gutterBottom align="center">
        Yeni Ticket Oluştur
      </Typography>
      <Box component="form" onSubmit={handleSubmit} noValidate sx={{ mt: 1 }}>
        <TextField
          margin="normal"
          required
          fullWidth
          id="title"
          label="Ticket Başlığı"
          name="title"
          autoFocus
          value={title}
          onChange={(e) => setTitle(e.target.value)}
        />
        <TextField
          margin="normal"
          required
          fullWidth
          multiline
          rows={4}
          id="description"
          label="Açıklama"
          name="description"
          value={description}
          onChange={(e) => setDescription(e.target.value)}
        />


        
        <FormControl fullWidth margin="normal" required>
          {"Lütfen İletilmesi İstediğiniz Departmanı Belirtiniz"}
          <InputLabel id="department-label">Departman</InputLabel>
          <Select
            labelId="department-label"
            id="department"
            value={department}
            label="Departman"
            onChange={(e) => setDepartment(e.target.value)}
          >
            <MenuItem value="IT">IT</MenuItem>
            <MenuItem value="HR">İnsan Kaynakları</MenuItem>
            <MenuItem value="Finance">Finans</MenuItem>
            <MenuItem value="Sales">Satış</MenuItem>
          </Select>
        </FormControl>

        <FormControl fullWidth margin="normal" required>
          {"Öncelik Belirtiniz"}
          <InputLabel id="priority-label">Öncelik</InputLabel>
          <Select
            labelId="priority-label"
            id="priority"
            value={priority}
            label="Öncelik"
            onChange={(e) => setPriority(e.target.value)}
          >
            <MenuItem value="Low">Düşük</MenuItem>
            <MenuItem value="Medium">Orta</MenuItem>
            <MenuItem value="High">Yüksek</MenuItem>
          </Select>
        </FormControl>
        <Button
          type="submit"
          fullWidth
          variant="contained"
          sx={{ mt: 3, mb: 2 }}
        >
          Ticket Oluştur
        </Button>
      </Box>
    </Container>
  );
}

export default NewTicketPage;
