package com.example.frosthold.config;

import org.springframework.context.annotation.Bean;
import org.springframework.context.annotation.Configuration;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;

import java.sql.Connection;
import java.sql.DriverManager;
import java.sql.Statement;

@Configuration
public class DatabaseConfig {
    
    private static final Logger logger = LoggerFactory.getLogger(DatabaseConfig.class);
    private static final String DB_URL = "jdbc:sqlite:frosthold.db";
    
    @Bean
    public Connection connection() {
        try {
            Class.forName("org.sqlite.JDBC");
            Connection conn = DriverManager.getConnection(DB_URL);
            initializeTables(conn);
            logger.info("Base de datos inicializada correctamente");
            return conn;
        } catch (Exception e) {
            logger.error("Error al conectar con la base de datos", e);
            throw new RuntimeException("No se pudo conectar con la base de datos", e);
        }
    }
    
    private void initializeTables(Connection conn) {
        try (Statement stmt = conn.createStatement()) {
            
            
            stmt.execute("""
                CREATE TABLE IF NOT EXISTS USUARIOS (
                    id INTEGER PRIMARY KEY AUTOINCREMENT,
                    nombre TEXT UNIQUE NOT NULL,
                    contrasena_hash TEXT NOT NULL,
                    fecha_registro TIMESTAMP DEFAULT CURRENT_TIMESTAMP
                )
            """);
            
            
            stmt.execute("""
                CREATE TABLE IF NOT EXISTS PARTIDAS (
                    id INTEGER PRIMARY KEY AUTOINCREMENT,
                    id_usuario INTEGER NOT NULL,
                    turnos INTEGER NOT NULL,
                    enemigos INTEGER NOT NULL,
                    movimientos INTEGER NOT NULL,
                    fecha TIMESTAMP NOT NULL,
                    FOREIGN KEY (id_usuario) REFERENCES USUARIOS(id)
                )
            """);
            
            
            stmt.execute("""
                CREATE TABLE IF NOT EXISTS ESTADISTICAS_PARTIDAS (
                    id INTEGER PRIMARY KEY AUTOINCREMENT,
                    id_partida INTEGER NOT NULL,
                    ataques INTEGER NOT NULL,
                    defensas INTEGER NOT NULL,
                    total_ataque INTEGER NOT NULL,
                    total_defensa INTEGER NOT NULL,
                    FOREIGN KEY (id_partida) REFERENCES PARTIDAS(id)
                )
            """);
            
            
            stmt.execute("""
                CREATE TABLE IF NOT EXISTS UNIDADES (
                    id INTEGER PRIMARY KEY AUTOINCREMENT,
                    id_partida INTEGER NOT NULL,
                    unidad TEXT NOT NULL,
                    cantidad_movida INTEGER NOT NULL,
                    cantidad_eliminada INTEGER NOT NULL,
                    FOREIGN KEY (id_partida) REFERENCES PARTIDAS(id)
                )
            """);
            
            logger.info("Tablas creadas/verificadas correctamente");
            
        } catch (Exception e) {
            logger.error("Error al crear las tablas", e);
            throw new RuntimeException("Error al inicializar las tablas", e);
        }
    }
}
