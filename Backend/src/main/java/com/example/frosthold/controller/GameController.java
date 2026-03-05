package com.example.frosthold.controller;

import com.example.frosthold.dao.*;
import com.example.frosthold.dto.*;
import com.example.frosthold.model.*;
import jakarta.validation.Valid;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.http.HttpStatus;
import org.springframework.http.ResponseEntity;
import org.springframework.web.bind.annotation.*;

import java.sql.SQLException;
import java.util.*;
import java.util.stream.Collectors;

@RestController
@RequestMapping("/api/game")
@CrossOrigin(origins = "*")
public class GameController {

    private static final Logger logger = LoggerFactory.getLogger(GameController.class);

    private final UsuarioDAO usuarioDAO;
    private final PartidaDAO partidaDAO;
    private final EstadisticasDAO estadisticasDAO;
    private final UnidadDAO unidadDAO;

    public GameController(UsuarioDAO usuarioDAO, PartidaDAO partidaDAO,
            EstadisticasDAO estadisticasDAO, UnidadDAO unidadDAO) {
        this.usuarioDAO = usuarioDAO;
        this.partidaDAO = partidaDAO;
        this.estadisticasDAO = estadisticasDAO;
        this.unidadDAO = unidadDAO;
    }

    @PostMapping("/save")
    public ResponseEntity<Map<String, Object>> saveGameData(@Valid @RequestBody GameRequest request) {
        Map<String, Object> response = new HashMap<>();

        try {
            Usuario usuario = usuarioDAO.findByNombre(request.getUsuario());
            if (usuario == null) {
                response.put("success", false);
                response.put("message", "Usuario no encontrado");
                return ResponseEntity.status(HttpStatus.NOT_FOUND).body(response);
            }

            Partida partida = new Partida(
                    usuario.getId(),
                    request.getPartida().getTurnos(),
                    request.getPartida().getEnemigos(),
                    request.getPartida().getMovimientos(),
                    request.getPartida().getFecha()
            );
            partida = partidaDAO.save(partida);
            logger.info("Partida guardada con ID: {}", partida.getId());

            EstadisticasPartida estadisticas = new EstadisticasPartida(
                    partida.getId(),
                    request.getEstadisticas().getAtaques(),
                    request.getEstadisticas().getDefensas(),
                    request.getEstadisticas().getTotalAtaque(),
                    request.getEstadisticas().getTotalDefensa()
            );
            estadisticas = estadisticasDAO.save(estadisticas);
            logger.info("Estadísticas guardadas con ID: {}", estadisticas.getId());

            final Integer partidaId = partida.getId();
            List<Unidad> unidades = request.getUnidades().stream()
                    .map(dto -> new Unidad(
                    partidaId,
                    dto.getUnidad(),
                    dto.getCantidadMovida(),
                    dto.getCantidadEliminada()
            ))
                    .collect(Collectors.toList());

            unidadDAO.saveAll(unidades);
            logger.info("Guardadas {} unidades", unidades.size());

            response.put("success", true);
            response.put("message", "Datos de partida guardados exitosamente");
            response.put("partidaId", partida.getId());
            response.put("usuario", usuario.getNombre());
            response.put("turnos", partida.getTurnos());
            response.put("enemigosEliminados", partida.getEnemigos());

            return ResponseEntity.status(HttpStatus.CREATED).body(response);

        } catch (SQLException e) {
            logger.error("Error de base de datos al guardar partida", e);
            response.put("success", false);
            response.put("message", "Error al guardar datos: " + e.getMessage());
            return ResponseEntity.status(HttpStatus.INTERNAL_SERVER_ERROR).body(response);

        } catch (Exception e) {
            logger.error("Error inesperado al guardar partida", e);
            response.put("success", false);
            response.put("message", "Error inesperado: " + e.getMessage());
            return ResponseEntity.status(HttpStatus.INTERNAL_SERVER_ERROR).body(response);
        }
    }
    
    @GetMapping("/history/{usuario}")
    public ResponseEntity<Map<String, Object>> getUserHistory(@PathVariable String usuario) {
        Map<String, Object> response = new HashMap<>();

        try {
            Usuario user = usuarioDAO.findByNombre(usuario);
            if (user == null) {
                response.put("success", false);
                response.put("message", "Usuario no encontrado");
                return ResponseEntity.status(HttpStatus.NOT_FOUND).body(response);
            }

            List<Partida> partidas = partidaDAO.findByUsuarioId(user.getId());

            response.put("success", true);
            response.put("usuario", usuario);
            response.put("totalPartidas", partidas.size());
            response.put("partidas", partidas);

            return ResponseEntity.ok(response);

        } catch (Exception e) {
            logger.error("Error al obtener historial", e);
            response.put("success", false);
            response.put("message", "Error al obtener historial: " + e.getMessage());
            return ResponseEntity.status(HttpStatus.INTERNAL_SERVER_ERROR).body(response);
        }
    }

    @GetMapping("/details/{partidaId}")
    public ResponseEntity<Map<String, Object>> getGameDetails(@PathVariable Integer partidaId) {
        Map<String, Object> response = new HashMap<>();

        try {
            Partida partida = partidaDAO.findById(partidaId);
            if (partida == null) {
                response.put("success", false);
                response.put("message", "Partida no encontrada");
                return ResponseEntity.status(HttpStatus.NOT_FOUND).body(response);
            }

            EstadisticasPartida estadisticas = estadisticasDAO.findByPartidaId(partidaId);

            List<Unidad> unidades = unidadDAO.findByPartidaId(partidaId);

            Usuario usuario = usuarioDAO.findById(partida.getIdUsuario());

            response.put("success", true);
            response.put("partida", partida);
            response.put("estadisticas", estadisticas);
            response.put("unidades", unidades);
            response.put("usuario", usuario != null ? usuario.getNombre() : null);

            return ResponseEntity.ok(response);

        } catch (Exception e) {
            logger.error("Error al obtener detalles de partida", e);
            response.put("success", false);
            response.put("message", "Error al obtener detalles: " + e.getMessage());
            return ResponseEntity.status(HttpStatus.INTERNAL_SERVER_ERROR).body(response);
        }
    }

    @GetMapping("/leaderboard")
    public ResponseEntity<Map<String, Object>> getLeaderboard(
            @RequestParam(defaultValue = "10") int limit) {

        Map<String, Object> response = new HashMap<>();

        try {
            List<Map<String, Object>> leaderboard = partidaDAO.getTopSingleGameLeaderboard(limit);

            response.put("success", true);
            response.put("totalRegistros", leaderboard.size());
            response.put("leaderboard", leaderboard);

            return ResponseEntity.ok(response);

        } catch (Exception e) {
            logger.error("Error al obtener leaderboard", e);
            response.put("success", false);
            response.put("message", "Error al obtener leaderboard: " + e.getMessage());
            return ResponseEntity.status(HttpStatus.INTERNAL_SERVER_ERROR).body(response);
        }
    }

    @GetMapping("/my-rank/{usuario}")
    public ResponseEntity<Map<String, Object>> getMyRank(@PathVariable String usuario) {

        Map<String, Object> response = new HashMap<>();

        try {
            Usuario user = usuarioDAO.findByNombre(usuario);
            if (user == null) {
                response.put("success", false);
                response.put("message", "Usuario no encontrado");
                return ResponseEntity.status(HttpStatus.NOT_FOUND).body(response);
            }

            Map<String, Object> posicion = partidaDAO.getUserRankPosition(user.getId());

            response.put("success", true);
            response.put("miPosicion", posicion);

            return ResponseEntity.ok(response);

        } catch (Exception e) {
            logger.error("Error al obtener posición", e);
            response.put("success", false);
            response.put("message", "Error: " + e.getMessage());
            return ResponseEntity.status(HttpStatus.INTERNAL_SERVER_ERROR).body(response);
        }
    }
}
