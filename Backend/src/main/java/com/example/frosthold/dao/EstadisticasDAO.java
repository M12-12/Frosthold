package com.example.frosthold.dao;

import com.example.frosthold.model.EstadisticasPartida;
import org.springframework.stereotype.Repository;

import java.sql.*;

@Repository
public class EstadisticasDAO {
    
    private final Connection connection;
    
    public EstadisticasDAO(Connection connection) {
        this.connection = connection;
    }
  
    public EstadisticasPartida save(EstadisticasPartida estadisticas) throws SQLException {
        String sql = "INSERT INTO ESTADISTICAS_PARTIDAS (id_partida, ataques, defensas, total_ataque, total_defensa) " +
                     "VALUES (?, ?, ?, ?, ?)";
        
        try (PreparedStatement stmt = connection.prepareStatement(sql, Statement.RETURN_GENERATED_KEYS)) {
            stmt.setInt(1, estadisticas.getIdPartida());
            stmt.setInt(2, estadisticas.getAtaques());
            stmt.setInt(3, estadisticas.getDefensas());
            stmt.setInt(4, estadisticas.getTotalAtaque());
            stmt.setInt(5, estadisticas.getTotalDefensa());
            
            int affectedRows = stmt.executeUpdate();
            
            if (affectedRows == 0) {
                throw new SQLException("Error al crear estadísticas, no se insertó ninguna fila");
            }
            
            try (Statement stmtId = connection.createStatement();
                 ResultSet rs = stmtId.executeQuery("SELECT last_insert_rowid()")) {
                if (rs.next()) {
                    estadisticas.setId(rs.getInt(1));
                } else {
                    throw new SQLException("Error al crear estadísticas, no se obtuvo el ID");
                }
            }
        }
        
        return estadisticas;
    }
    
    public EstadisticasPartida findByPartidaId(Integer partidaId) throws SQLException {
        String sql = "SELECT * FROM ESTADISTICAS_PARTIDAS WHERE id_partida = ?";
        
        try (PreparedStatement stmt = connection.prepareStatement(sql)) {
            stmt.setInt(1, partidaId);
            
            try (ResultSet rs = stmt.executeQuery()) {
                if (rs.next()) {
                    return mapResultSetToEstadisticas(rs);
                }
            }
        }
        
        return null;
    }
    
    private EstadisticasPartida mapResultSetToEstadisticas(ResultSet rs) throws SQLException {
        EstadisticasPartida estadisticas = new EstadisticasPartida();
        estadisticas.setId(rs.getInt("id"));
        estadisticas.setIdPartida(rs.getInt("id_partida"));
        estadisticas.setAtaques(rs.getInt("ataques"));
        estadisticas.setDefensas(rs.getInt("defensas"));
        estadisticas.setTotalAtaque(rs.getInt("total_ataque"));
        estadisticas.setTotalDefensa(rs.getInt("total_defensa"));
        return estadisticas;
    }
}
