package com.example.frosthold.controller;

import com.example.frosthold.dao.UsuarioDAO;
import com.example.frosthold.dto.LoginRequest;
import com.example.frosthold.dto.RegisterRequest;
import com.example.frosthold.model.Usuario;
import com.example.frosthold.util.HashUtil;
import jakarta.validation.Valid;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.http.HttpStatus;
import org.springframework.http.ResponseEntity;
import org.springframework.web.bind.annotation.*;

import java.util.HashMap;
import java.util.Map;

@RestController
@RequestMapping("/api/auth")
@CrossOrigin(origins = "*")
public class AuthController {
    
    private static final Logger logger = LoggerFactory.getLogger(AuthController.class);
    private final UsuarioDAO usuarioDAO;
    
    public AuthController(UsuarioDAO usuarioDAO) {
        this.usuarioDAO = usuarioDAO;
    }
    
    /**
     * Endpoint para registrar un nuevo usuario
     * POST /api/auth/register
     */
    @PostMapping("/register")
    public ResponseEntity<Map<String, Object>> register(@Valid @RequestBody RegisterRequest request) {
        Map<String, Object> response = new HashMap<>();
        
        try {
            // Validar campos vacíos
            if (request.getUsuario() == null || request.getUsuario().trim().isEmpty()) {
                response.put("success", false);
                response.put("message", "Por favor, introduce un nombre de usuario");
                return ResponseEntity.status(HttpStatus.BAD_REQUEST).body(response);
            }
            
            if (request.getContrasena() == null || request.getContrasena().isEmpty()) {
                response.put("success", false);
                response.put("message", "Por favor, introduce una contraseña");
                return ResponseEntity.status(HttpStatus.BAD_REQUEST).body(response);
            }
            
            // Validar longitud mínima
            if (request.getUsuario().length() < 3) {
                response.put("success", false);
                response.put("message", "El usuario debe tener al menos 3 caracteres");
                return ResponseEntity.status(HttpStatus.BAD_REQUEST).body(response);
            }
            
            if (request.getContrasena().length() < 6) {
                response.put("success", false);
                response.put("message", "La contraseña debe tener al menos 6 caracteres");
                return ResponseEntity.status(HttpStatus.BAD_REQUEST).body(response);
            }
            
            // Verificar si el usuario ya existe
            if (usuarioDAO.existsByNombre(request.getUsuario())) {
                response.put("success", false);
                response.put("message", "Este nombre de usuario ya está en uso.\nPrueba con otro.");
                return ResponseEntity.status(HttpStatus.CONFLICT).body(response);
            }
            
            // Crear usuario
            String hashedPassword = HashUtil.hashPassword(request.getContrasena());
            Usuario nuevoUsuario = new Usuario(request.getUsuario(), hashedPassword);
            usuarioDAO.save(nuevoUsuario);
            
            logger.info("Usuario registrado exitosamente: {}", request.getUsuario());
            
            response.put("success", true);
            response.put("message", "¡Cuenta creada!\nYa puedes iniciar sesión.");
            response.put("userId", nuevoUsuario.getId());
            response.put("usuario", nuevoUsuario.getNombre());
            
            return ResponseEntity.status(HttpStatus.CREATED).body(response);
            
        } catch (Exception e) {
            logger.error("Error al registrar usuario", e);
            response.put("success", false);
            response.put("message", "Hubo un problema al crear tu cuenta.\nPor favor, inténtalo de nuevo.");
            return ResponseEntity.status(HttpStatus.INTERNAL_SERVER_ERROR).body(response);
        }
    }
    
    /**
     * Endpoint para login de usuario
     * POST /api/auth/login
     */
    @PostMapping("/login")
    public ResponseEntity<Map<String, Object>> login(@Valid @RequestBody LoginRequest request) {
        Map<String, Object> response = new HashMap<>();
        
        try {
            // Validar campos vacíos
            if (request.getUsuario() == null || request.getUsuario().trim().isEmpty()) {
                response.put("success", false);
                response.put("message", "Por favor, introduce tu nombre de usuario");
                return ResponseEntity.status(HttpStatus.BAD_REQUEST).body(response);
            }
            
            if (request.getContrasena() == null || request.getContrasena().isEmpty()) {
                response.put("success", false);
                response.put("message", "Por favor, introduce tu contraseña");
                return ResponseEntity.status(HttpStatus.BAD_REQUEST).body(response);
            }
            
            // Buscar usuario
            Usuario usuario = usuarioDAO.findByNombre(request.getUsuario());
            
            if (usuario == null) {
                response.put("success", false);
                response.put("message", "Este usuario no existe.\n¿Quieres registrarte?");
                return ResponseEntity.status(HttpStatus.NOT_FOUND).body(response);
            }
            
            // Verificar contraseña
            boolean passwordMatch = HashUtil.verifyPassword(
                request.getContrasena(), 
                usuario.getContrasenaHash()
            );
            
            if (!passwordMatch) {
                response.put("success", false);
                response.put("message", "Contraseña incorrecta.\nInténtalo de nuevo.");
                return ResponseEntity.status(HttpStatus.UNAUTHORIZED).body(response);
            }
            
            // Login exitoso
            logger.info("Login exitoso para usuario: {}", request.getUsuario());
            
            response.put("success", true);
            response.put("message", "¡Bienvenido de nuevo, " + usuario.getNombre() + "!");
            response.put("userId", usuario.getId());
            response.put("usuario", usuario.getNombre());
            
            return ResponseEntity.ok(response);
            
        } catch (Exception e) {
            logger.error("Error en login", e);
            response.put("success", false);
            response.put("message", "Hubo un problema al iniciar sesión.\nPor favor, inténtalo de nuevo.");
            return ResponseEntity.status(HttpStatus.INTERNAL_SERVER_ERROR).body(response);
        }
    }
    
    /**
     * Verificar si un usuario existe
     * GET /api/auth/check/{usuario}
     */
    @GetMapping("/check/{usuario}")
    public ResponseEntity<Map<String, Object>> checkUser(@PathVariable String usuario) {
        Map<String, Object> response = new HashMap<>();
        
        try {
            boolean exists = usuarioDAO.existsByNombre(usuario);
            response.put("exists", exists);
            
            if (exists) {
                response.put("message", "Este nombre de usuario ya está en uso");
            } else {
                response.put("message", "Este nombre de usuario está disponible");
            }
            
            return ResponseEntity.ok(response);
            
        } catch (Exception e) {
            logger.error("Error al verificar usuario", e);
            response.put("error", "No se pudo verificar el usuario.\nInténtalo de nuevo.");
            return ResponseEntity.status(HttpStatus.INTERNAL_SERVER_ERROR).body(response);
        }
    }
}