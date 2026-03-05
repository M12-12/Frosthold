package com.example.frosthold.model;

import java.time.LocalDateTime;

public class Partida {
    
    private Integer id;
    private Integer idUsuario;
    private Integer turnos;
    private Integer enemigos;
    private Integer movimientos;
    private LocalDateTime fecha;
    
    // Constructor vacío
    public Partida() {
    }
    
    // Constructor con parámetros
    public Partida(Integer idUsuario, Integer turnos, Integer enemigos, Integer movimientos, LocalDateTime fecha) {
        this.idUsuario = idUsuario;
        this.turnos = turnos;
        this.enemigos = enemigos;
        this.movimientos = movimientos;
        this.fecha = fecha;
    }
    
    // Getters y Setters
    public Integer getId() {
        return id;
    }
    
    public void setId(Integer id) {
        this.id = id;
    }
    
    public Integer getIdUsuario() {
        return idUsuario;
    }
    
    public void setIdUsuario(Integer idUsuario) {
        this.idUsuario = idUsuario;
    }
    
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
    
    @Override
    public String toString() {
        return "Partida{" +
                "id=" + id +
                ", idUsuario=" + idUsuario +
                ", turnos=" + turnos +
                ", enemigos=" + enemigos +
                ", movimientos=" + movimientos +
                ", fecha=" + fecha +
                '}';
    }
}
