package com.example.frosthold.dao;

import com.example.frosthold.model.Partida;
import org.springframework.stereotype.Repository;

import java.sql.*;
import java.util.ArrayList;
import java.util.HashMap;
import java.util.List;
import java.util.Map;

@Repository
public class PartidaDAO {

    private final Connection connection;

    public PartidaDAO(Connection connection) {
        this.connection = connection;
    }

    
    public Partida save(Partida partida) throws SQLException {
        String sql = "INSERT INTO PARTIDAS (id_usuario, turnos, enemigos, movimientos, fecha) VALUES (?, ?, ?, ?, ?)";

        try (PreparedStatement stmt = connection.prepareStatement(sql, Statement.RETURN_GENERATED_KEYS)) {
            stmt.setInt(1, partida.getIdUsuario());
            stmt.setInt(2, partida.getTurnos());
            stmt.setInt(3, partida.getEnemigos());
            stmt.setInt(4, partida.getMovimientos());
            stmt.setTimestamp(5, Timestamp.valueOf(partida.getFecha()));

            int affectedRows = stmt.executeUpdate();

            if (affectedRows == 0) {
                throw new SQLException("Error al crear partida, no se insertó ninguna fila");
            }

            try (Statement stmtId = connection.createStatement(); ResultSet rs = stmtId.executeQuery("SELECT last_insert_rowid()")) {
                if (rs.next()) {
                    partida.setId(rs.getInt(1));
                } else {
                    throw new SQLException("Error al crear partida, no se obtuvo el ID");
                }
            }
        }

        return partida;
    }

    public Partida findById(Integer id) throws SQLException {
        String sql = "SELECT * FROM PARTIDAS WHERE id = ?";

        try (PreparedStatement stmt = connection.prepareStatement(sql)) {
            stmt.setInt(1, id);

            try (ResultSet rs = stmt.executeQuery()) {
                if (rs.next()) {
                    return mapResultSetToPartida(rs);
                }
            }
        }

        return null;
    }

    public List<Partida> findByUsuarioId(Integer usuarioId) throws SQLException {
        String sql = "SELECT * FROM PARTIDAS WHERE id_usuario = ? ORDER BY fecha DESC";
        List<Partida> partidas = new ArrayList<>();

        try (PreparedStatement stmt = connection.prepareStatement(sql)) {
            stmt.setInt(1, usuarioId);

            try (ResultSet rs = stmt.executeQuery()) {
                while (rs.next()) {
                    partidas.add(mapResultSetToPartida(rs));
                }
            }
        }

        return partidas;
    }

    private Partida mapResultSetToPartida(ResultSet rs) throws SQLException {
        Partida partida = new Partida();
        partida.setId(rs.getInt("id"));
        partida.setIdUsuario(rs.getInt("id_usuario"));
        partida.setTurnos(rs.getInt("turnos"));
        partida.setEnemigos(rs.getInt("enemigos"));
        partida.setMovimientos(rs.getInt("movimientos"));

        Timestamp timestamp = rs.getTimestamp("fecha");
        if (timestamp != null) {
            partida.setFecha(timestamp.toLocalDateTime());
        }

        return partida;
    }

    public List<Map<String, Object>> getTopSingleGameLeaderboard(int limit) throws SQLException {
        String sql = """
        WITH mejores_partidas AS (
            SELECT 
                p.id AS partida_id,
                p.id_usuario,
                u.nombre AS jugador,
                p.enemigos,
                p.turnos,
                p.movimientos,
                p.fecha,
                e.ataques,
                e.total_ataque,
                ROUND(CAST(p.enemigos AS FLOAT) / p.turnos, 2) AS eficiencia,
                ROW_NUMBER() OVER (
                    PARTITION BY p.id_usuario 
                    ORDER BY p.enemigos DESC, p.turnos ASC
                ) AS ranking_usuario
            FROM PARTIDAS p
            INNER JOIN USUARIOS u ON p.id_usuario = u.id
            LEFT JOIN ESTADISTICAS_PARTIDAS e ON p.id = e.id_partida
        )
        SELECT 
            ROW_NUMBER() OVER (ORDER BY enemigos DESC, turnos ASC) AS posicion,
            jugador,
            enemigos,
            turnos,
            movimientos,
            eficiencia,
            ataques,
            total_ataque,
            strftime('%Y-%m-%d %H:%M', fecha) AS fecha,
            partida_id
        FROM mejores_partidas
        WHERE ranking_usuario = 1
        ORDER BY enemigos DESC, turnos ASC
        LIMIT ?
    """;

        List<Map<String, Object>> leaderboard = new ArrayList<>();

        try (PreparedStatement stmt = connection.prepareStatement(sql)) {
            stmt.setInt(1, limit);

            try (ResultSet rs = stmt.executeQuery()) {
                while (rs.next()) {
                    Map<String, Object> record = new HashMap<>();
                    record.put("posicion", rs.getInt("posicion"));
                    record.put("jugador", rs.getString("jugador"));
                    record.put("enemigos", rs.getInt("enemigos"));
                    record.put("turnos", rs.getInt("turnos"));
                    record.put("movimientos", rs.getInt("movimientos"));
                    record.put("eficiencia", rs.getDouble("eficiencia"));
                    record.put("ataques", rs.getInt("ataques"));
                    record.put("totalAtaque", rs.getInt("total_ataque"));
                    record.put("fecha", rs.getString("fecha"));
                    record.put("partidaId", rs.getInt("partida_id"));

                    leaderboard.add(record);
                }
            }
        }

        return leaderboard;
    }

    public Map<String, Object> getUserRankPosition(Integer usuarioId) throws SQLException {
        String sql = """
        WITH todos_records AS (
            SELECT 
                p.id_usuario,
                u.nombre AS jugador,
                MAX(p.enemigos) AS mejor_partida,
                MIN(p.turnos) AS turnos_mejor,
                ROW_NUMBER() OVER (ORDER BY MAX(p.enemigos) DESC, MIN(p.turnos) ASC) AS posicion
            FROM PARTIDAS p
            INNER JOIN USUARIOS u ON p.id_usuario = u.id
            GROUP BY p.id_usuario, u.nombre
        )
        SELECT 
            posicion,
            jugador,
            mejor_partida,
            turnos_mejor,
            (SELECT COUNT(*) FROM todos_records) AS total_jugadores
        FROM todos_records
        WHERE id_usuario = ?
    """;

        Map<String, Object> posicion = new HashMap<>();

        try (PreparedStatement stmt = connection.prepareStatement(sql)) {
            stmt.setInt(1, usuarioId);

            try (ResultSet rs = stmt.executeQuery()) {
                if (rs.next()) {
                    posicion.put("posicion", rs.getInt("posicion"));
                    posicion.put("jugador", rs.getString("jugador"));
                    posicion.put("mejorPartida", rs.getInt("mejor_partida"));
                    posicion.put("turnosMejor", rs.getInt("turnos_mejor"));
                    posicion.put("totalJugadores", rs.getInt("total_jugadores"));
                }
            }
        }

        return posicion;
    }

}
