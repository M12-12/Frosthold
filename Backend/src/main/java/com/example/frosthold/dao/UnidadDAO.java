package com.example.frosthold.dao;

import com.example.frosthold.model.Unidad;
import org.springframework.stereotype.Repository;

import java.sql.*;
import java.util.ArrayList;
import java.util.List;

@Repository
public class UnidadDAO {

    private final Connection connection;

    public UnidadDAO(Connection connection) {
        this.connection = connection;
    }

    public Unidad save(Unidad unidad) throws SQLException {
        String sql = "INSERT INTO UNIDADES (id_partida, unidad, cantidad_movida, cantidad_eliminada) "
                + "VALUES (?, ?, ?, ?)";

        try (PreparedStatement stmt = connection.prepareStatement(sql, Statement.RETURN_GENERATED_KEYS)) {
            stmt.setInt(1, unidad.getIdPartida());
            stmt.setString(2, unidad.getUnidad());
            stmt.setInt(3, unidad.getCantidadMovida());
            stmt.setInt(4, unidad.getCantidadEliminada());

            int affectedRows = stmt.executeUpdate();

            if (affectedRows == 0) {
                throw new SQLException("Error al crear unidad, no se insertó ninguna fila");
            }

             try (Statement stmtId = connection.createStatement();
                 ResultSet rs = stmtId.executeQuery("SELECT last_insert_rowid()")) {
                if (rs.next()) {
                    unidad.setId(rs.getInt(1));
                } else {
                    throw new SQLException("Error al crear unidad, no se obtuvo el ID");
                }
            }
        }

        return unidad;
    }

    public void saveAll(List<Unidad> unidades) throws SQLException {
        for (Unidad unidad : unidades) {
            save(unidad);
        }
    }

    public List<Unidad> findByPartidaId(Integer partidaId) throws SQLException {
        String sql = "SELECT * FROM UNIDADES WHERE id_partida = ?";
        List<Unidad> unidades = new ArrayList<>();

        try (PreparedStatement stmt = connection.prepareStatement(sql)) {
            stmt.setInt(1, partidaId);

            try (ResultSet rs = stmt.executeQuery()) {
                while (rs.next()) {
                    unidades.add(mapResultSetToUnidad(rs));
                }
            }
        }

        return unidades;
    }
    
    private Unidad mapResultSetToUnidad(ResultSet rs) throws SQLException {
        Unidad unidad = new Unidad();
        unidad.setId(rs.getInt("id"));
        unidad.setIdPartida(rs.getInt("id_partida"));
        unidad.setUnidad(rs.getString("unidad"));
        unidad.setCantidadMovida(rs.getInt("cantidad_movida"));
        unidad.setCantidadEliminada(rs.getInt("cantidad_eliminada"));
        return unidad;
    }
}
