package com.example.frosthold.controller;

import com.example.frosthold.dao.*;
import com.example.frosthold.model.*;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.http.HttpStatus;
import org.springframework.http.ResponseEntity;
import org.springframework.web.bind.annotation.*;

import java.util.*;

@RestController
@RequestMapping("/api/stats")
@CrossOrigin(origins = "*")
public class StatsController {
    
    private static final Logger logger = LoggerFactory.getLogger(StatsController.class);
    
    private final UsuarioDAO usuarioDAO;
    private final PartidaDAO partidaDAO;
    private final EstadisticasDAO estadisticasDAO;
    private final UnidadDAO unidadDAO;
    
    public StatsController(UsuarioDAO usuarioDAO, PartidaDAO partidaDAO,
                          EstadisticasDAO estadisticasDAO, UnidadDAO unidadDAO) {
        this.usuarioDAO = usuarioDAO;
        this.partidaDAO = partidaDAO;
        this.estadisticasDAO = estadisticasDAO;
        this.unidadDAO = unidadDAO;
    }
    
    @GetMapping("/user/{usuario}")
    public ResponseEntity<Map<String, Object>> getUserStats(@PathVariable String usuario) {
        Map<String, Object> response = new HashMap<>();
        
        try {
            Usuario user = usuarioDAO.findByNombre(usuario);
            if (user == null) {
                response.put("success", false);
                response.put("message", "Usuario no encontrado");
                return ResponseEntity.status(HttpStatus.NOT_FOUND).body(response);
            }
            
            List<Partida> partidas = partidaDAO.findByUsuarioId(user.getId());
            
            int totalPartidas = partidas.size();
            int totalTurnos = 0;
            int totalEnemigos = 0;
            int totalMovimientos = 0;
            int totalAtaques = 0;
            int totalDefensas = 0;
            int totalTotalAtaque = 0;
            int totalTotalDefensa = 0;
            
            for (Partida partida : partidas) {
                totalTurnos += partida.getTurnos();
                totalEnemigos += partida.getEnemigos();
                totalMovimientos += partida.getMovimientos();
                
                EstadisticasPartida stats = estadisticasDAO.findByPartidaId(partida.getId());
                if (stats != null) {
                    totalAtaques += stats.getAtaques();
                    totalDefensas += stats.getDefensas();
                    totalTotalAtaque += stats.getTotalAtaque();
                    totalTotalDefensa += stats.getTotalDefensa();
                }
            }
            
            double promedioTurnos = totalPartidas > 0 ? (double) totalTurnos / totalPartidas : 0;
            double promedioEnemigos = totalPartidas > 0 ? (double) totalEnemigos / totalPartidas : 0;
            double promedioMovimientos = totalPartidas > 0 ? (double) totalMovimientos / totalPartidas : 0;
            
            Map<String, Object> stats = new HashMap<>();
            stats.put("totalPartidas", totalPartidas);
            stats.put("totalTurnos", totalTurnos);
            stats.put("totalEnemigosEliminados", totalEnemigos);
            stats.put("totalMovimientos", totalMovimientos);
            stats.put("totalAtaques", totalAtaques);
            stats.put("totalDefensas", totalDefensas);
            stats.put("totalAtaque", totalTotalAtaque);
            stats.put("totalDefensa", totalTotalDefensa);
            stats.put("promedioTurnosPorPartida", Math.round(promedioTurnos * 100.0) / 100.0);
            stats.put("promedioEnemigosPorPartida", Math.round(promedioEnemigos * 100.0) / 100.0);
            stats.put("promedioMovimientosPorPartida", Math.round(promedioMovimientos * 100.0) / 100.0);
            
            response.put("success", true);
            response.put("usuario", usuario);
            response.put("estadisticas", stats);
            
            return ResponseEntity.ok(response);
            
        } catch (Exception e) {
            logger.error("Error al obtener estadísticas de usuario", e);
            response.put("success", false);
            response.put("message", "Error al obtener estadísticas: " + e.getMessage());
            return ResponseEntity.status(HttpStatus.INTERNAL_SERVER_ERROR).body(response);
        }
    }
    
    @GetMapping("/units/{usuario}")
    public ResponseEntity<Map<String, Object>> getUserUnitStats(@PathVariable String usuario) {
        Map<String, Object> response = new HashMap<>();
        
        try {
            Usuario user = usuarioDAO.findByNombre(usuario);
            if (user == null) {
                response.put("success", false);
                response.put("message", "Usuario no encontrado");
                return ResponseEntity.status(HttpStatus.NOT_FOUND).body(response);
            }
            
            List<Partida> partidas = partidaDAO.findByUsuarioId(user.getId());
           
            Map<String, Map<String, Integer>> unitStats = new HashMap<>();
            
            for (Partida partida : partidas) {
                List<Unidad> unidades = unidadDAO.findByPartidaId(partida.getId());
                
                for (Unidad unidad : unidades) {
                    String tipoUnidad = unidad.getUnidad();
                    
                    unitStats.putIfAbsent(tipoUnidad, new HashMap<>());
                    Map<String, Integer> stats = unitStats.get(tipoUnidad);
                    
                    stats.put("movidas", stats.getOrDefault("movidas", 0) + unidad.getCantidadMovida());
                    stats.put("eliminadas", stats.getOrDefault("eliminadas", 0) + unidad.getCantidadEliminada());
                    stats.put("usos", stats.getOrDefault("usos", 0) + 1);
                }
            }
            
            response.put("success", true);
            response.put("usuario", usuario);
            response.put("estadisticasUnidades", unitStats);
            
            return ResponseEntity.ok(response);
            
        } catch (Exception e) {
            logger.error("Error al obtener estadísticas de unidades", e);
            response.put("success", false);
            response.put("message", "Error al obtener estadísticas: " + e.getMessage());
            return ResponseEntity.status(HttpStatus.INTERNAL_SERVER_ERROR).body(response);
        }
    }
}
