package com.example.frosthold.dto;

import java.time.LocalDateTime;

public class PartidaDTO {
    
    private Integer turnos;
    private Integer enemigos;
    private Integer movimientos;
    private LocalDateTime fecha;
    
    // Constructor vacío
    public PartidaDTO() {
    }
    
    // Getters y Setters
    public Integer getTurnos() {
        return turnos;
    }
    
    public void setTurnos(Integer turnos) {
        this.turnos = turnos;
    }
    
    public Integer getEnemigos() {
        return enemigos;
    }
    
    public void setEnemigos(Integer enemigos) {
        this.enemigos = enemigos;
    }
    
    public Integer getMovimientos() {
        return movimientos;
    }
    
    public void setMovimientos(Integer movimientos) {
        this.movimientos = movimientos;
    }
    
    public LocalDateTime getFecha() {
        return fecha;
    }
    
    public void setFecha(LocalDateTime fecha) {
        this.fecha = fecha;
    }
}
