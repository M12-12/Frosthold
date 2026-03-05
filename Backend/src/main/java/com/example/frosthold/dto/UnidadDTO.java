package com.example.frosthold.dto;

public class UnidadDTO {
    
    private String unidad;
    private Integer cantidadMovida;
    private Integer cantidadEliminada;
    
    // Constructor vacío
    public UnidadDTO() {
    }
    
    // Getters y Setters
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
}
