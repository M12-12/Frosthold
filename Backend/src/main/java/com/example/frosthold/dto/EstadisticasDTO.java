package com.example.frosthold.dto;

public class EstadisticasDTO {
    
    private Integer ataques;
    private Integer defensas;
    private Integer totalAtaque;
    private Integer totalDefensa;
    
    // Constructor vacío
    public EstadisticasDTO() {
    }
    
    // Getters y Setters
    public Integer getAtaques() {
        return ataques;
    }
    
    public void setAtaques(Integer ataques) {
        this.ataques = ataques;
    }
    
    public Integer getDefensas() {
        return defensas;
    }
    
    public void setDefensas(Integer defensas) {
        this.defensas = defensas;
    }
    
    public Integer getTotalAtaque() {
        return totalAtaque;
    }
    
    public void setTotalAtaque(Integer totalAtaque) {
        this.totalAtaque = totalAtaque;
    }
    
    public Integer getTotalDefensa() {
        return totalDefensa;
    }
    
    public void setTotalDefensa(Integer totalDefensa) {
        this.totalDefensa = totalDefensa;
    }
}
