package com.example.frosthold.dto;

import jakarta.validation.constraints.NotBlank;
import jakarta.validation.constraints.NotNull;
import java.util.List;

public class GameRequest {
    
    @NotBlank(message = "El nombre de usuario es obligatorio")
    private String usuario;
    
    @NotNull(message = "Los datos de la partida son obligatorios")
    private PartidaDTO partida;
    
    @NotNull(message = "Las estadísticas son obligatorias")
    private EstadisticasDTO estadisticas;
    
    @NotNull(message = "Las unidades son obligatorias")
    private List<UnidadDTO> unidades;
    
    // Constructor vacío
    public GameRequest() {
    }
    
    // Getters y Setters
    public String getUsuario() {
        return usuario;
    }
    
    public void setUsuario(String usuario) {
        this.usuario = usuario;
    }
    
    public PartidaDTO getPartida() {
        return partida;
    }
    
    public void setPartida(PartidaDTO partida) {
        this.partida = partida;
    }
    
    public EstadisticasDTO getEstadisticas() {
        return estadisticas;
    }
    
    public void setEstadisticas(EstadisticasDTO estadisticas) {
        this.estadisticas = estadisticas;
    }
    
    public List<UnidadDTO> getUnidades() {
        return unidades;
    }
    
    public void setUnidades(List<UnidadDTO> unidades) {
        this.unidades = unidades;
    }
}
