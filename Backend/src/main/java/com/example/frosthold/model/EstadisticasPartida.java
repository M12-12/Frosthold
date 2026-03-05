package com.example.frosthold.model;

public class EstadisticasPartida {
    
    private Integer id;
    private Integer idPartida;
    private Integer ataques;
    private Integer defensas;
    private Integer totalAtaque;
    private Integer totalDefensa;
    
    // Constructor vacío
    public EstadisticasPartida() {
    }
    
    // Constructor con parámetros
    public EstadisticasPartida(Integer idPartida, Integer ataques, Integer defensas, 
                               Integer totalAtaque, Integer totalDefensa) {
        this.idPartida = idPartida;
        this.ataques = ataques;
        this.defensas = defensas;
        this.totalAtaque = totalAtaque;
        this.totalDefensa = totalDefensa;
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
    
    @Override
    public String toString() {
        return "EstadisticasPartida{" +
                "id=" + id +
                ", idPartida=" + idPartida +
                ", ataques=" + ataques +
                ", defensas=" + defensas +
                ", totalAtaque=" + totalAtaque +
                ", totalDefensa=" + totalDefensa +
                '}';
    }
}
