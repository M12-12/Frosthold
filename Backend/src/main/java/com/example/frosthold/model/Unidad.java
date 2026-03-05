package com.example.frosthold.model;

public class Unidad {
    
    private Integer id;
    private Integer idPartida;
    private String unidad;
    private Integer cantidadMovida;
    private Integer cantidadEliminada;
    
    // Constructor vacío
    public Unidad() {
    }
    
    // Constructor con parámetros
    public Unidad(Integer idPartida, String unidad, Integer cantidadMovida, Integer cantidadEliminada) {
        this.idPartida = idPartida;
        this.unidad = unidad;
        this.cantidadMovida = cantidadMovida;
        this.cantidadEliminada = cantidadEliminada;
    }
    
    // Getters y Setters
    public Integer getId() {
        return id;
    }
    
    public void setId(Integer id) {
        this.id = id;
    }
    
    public Integer getIdPartida() {
        return idPartida;
    }
    
    public void setIdPartida(Integer idPartida) {
        this.idPartida = idPartida;
    }
    
    public String getUnidad() {
        return unidad;
    }
    
    public void setUnidad(String unidad) {
        this.unidad = unidad;
    }
    
    public Integer getCantidadMovida() {
        return cantidadMovida;
    }
    
    public void setCantidadMovida(Integer cantidadMovida) {
        this.cantidadMovida = cantidadMovida;
    }
    
    public Integer getCantidadEliminada() {
        return cantidadEliminada;
    }
    
    public void setCantidadEliminada(Integer cantidadEliminada) {
        this.cantidadEliminada = cantidadEliminada;
    }
    
    @Override
    public String toString() {
        return "Unidad{" +
                "id=" + id +
                ", idPartida=" + idPartida +
                ", unidad='" + unidad + '\'' +
                ", cantidadMovida=" + cantidadMovida +
                ", cantidadEliminada=" + cantidadEliminada +
                '}';
    }
}
