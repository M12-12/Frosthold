package com.example.frosthold.dao;

import com.example.frosthold.model.Usuario;
import org.springframework.stereotype.Repository;

import java.sql.*;

@Repository
public class UsuarioDAO {
    
    private final Connection connection;
    
    public UsuarioDAO(Connection connection) {
        this.connection = connection;
    }
    
    public Usuario save(Usuario usuario) throws SQLException {
        String sql = "INSERT INTO USUARIOS (nombre, contrasena_hash) VALUES (?, ?)";
        
        try (PreparedStatement stmt = connection.prepareStatement(sql, Statement.RETURN_GENERATED_KEYS)) {
            stmt.setString(1, usuario.getNombre());
            stmt.setString(2, usuario.getContrasenaHash());
            
            int affectedRows = stmt.executeUpdate();
            
            if (affectedRows == 0) {
                throw new SQLException("Error al crear usuario, no se insertó ninguna fila");
            }
            
            try (Statement stmtId = connection.createStatement();
                 ResultSet rs = stmtId.executeQuery("SELECT last_insert_rowid()")) {
                if (rs.next()) {
                    usuario.setId(rs.getInt(1));
                } else {
                    throw new SQLException("Error al crear usuario, no se obtuvo el ID");
                }
            }
        }
        
        return usuario;
    }
    
    
    public Usuario findByNombre(String nombre) throws SQLException {
        String sql = "SELECT * FROM USUARIOS WHERE nombre = ?";
        
        try (PreparedStatement stmt = connection.prepareStatement(sql)) {
            stmt.setString(1, nombre);
            
            try (ResultSet rs = stmt.executeQuery()) {
                if (rs.next()) {
                    Usuario usuario = new Usuario();
                    usuario.setId(rs.getInt("id"));
                    usuario.setNombre(rs.getString("nombre"));
                    usuario.setContrasenaHash(rs.getString("contrasena_hash"));
                    
                    Timestamp timestamp = rs.getTimestamp("fecha_registro");
                    if (timestamp != null) {
                        usuario.setFechaRegistro(timestamp.toLocalDateTime());
                    }
                    
                    return usuario;
                }
            }
        }
        
        return null;
    }
    
    public boolean existsByNombre(String nombre) throws SQLException {
        return findByNombre(nombre) != null;
    }
    
    public Usuario findById(Integer id) throws SQLException {
        String sql = "SELECT * FROM USUARIOS WHERE id = ?";
        
        try (PreparedStatement stmt = connection.prepareStatement(sql)) {
            stmt.setInt(1, id);
            
            try (ResultSet rs = stmt.executeQuery()) {
                if (rs.next()) {
                    Usuario usuario = new Usuario();
                    usuario.setId(rs.getInt("id"));
                    usuario.setNombre(rs.getString("nombre"));
                    usuario.setContrasenaHash(rs.getString("contrasena_hash"));
                    
                    Timestamp timestamp = rs.getTimestamp("fecha_registro");
                    if (timestamp != null) {
                        usuario.setFechaRegistro(timestamp.toLocalDateTime());
                    }
                    
                    return usuario;
                }
            }
        }
        
        return null;
    }
}
