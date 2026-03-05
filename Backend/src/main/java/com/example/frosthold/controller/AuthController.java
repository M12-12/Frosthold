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
    
    @PostMapping("/register")
    public ResponseEntity<Map<String, Object>> register(@Valid @RequestBody RegisterRequest request) {
        Map<String, Object> response = new HashMap<>();
        
        try {
            if (usuarioDAO.existsByNombre(request.getUsuario())) {
                response.put("success", false);
                response.put("message", "El nombre de usuario ya está registrado");
                return ResponseEntity.status(HttpStatus.CONFLICT).body(response);
            }
            
            String hashedPassword = HashUtil.hashPassword(request.getContrasena());
            
            Usuario nuevoUsuario = new Usuario(request.getUsuario(), hashedPassword);
            usuarioDAO.save(nuevoUsuario);
            
            logger.info("Usuario registrado exitosamente: {}", request.getUsuario());
            
            response.put("success", true);
            response.put("message", "Usuario registrado exitosamente");
            response.put("userId", nuevoUsuario.getId());
            response.put("usuario", nuevoUsuario.getNombre());
            
            return ResponseEntity.status(HttpStatus.CREATED).body(response);
            
        } catch (Exception e) {
            logger.error("Error al registrar usuario", e);
            response.put("success", false);
            response.put("message", "Error al registrar usuario: " + e.getMessage());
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
            Usuario usuario = usuarioDAO.findByNombre(request.getUsuario());
            
            if (usuario == null) {
                response.put("success", false);
                response.put("message", "Usuario no encontrado");
                return ResponseEntity.status(HttpStatus.UNAUTHORIZED).body(response);
            }
            
            boolean passwordMatch = HashUtil.verifyPassword(request.getContrasena(), usuario.getContrasenaHash());
            
            if (!passwordMatch) {
                response.put("success", false);
                response.put("message", "Contraseña incorrecta");
                return ResponseEntity.status(HttpStatus.UNAUTHORIZED).body(response);
            }
            
            logger.info("Login exitoso para usuario: {}", request.getUsuario());
            
            response.put("success", true);
            response.put("message", "Login exitoso");
            response.put("userId", usuario.getId());
            response.put("usuario", usuario.getNombre());
            
            return ResponseEntity.ok(response);
            
        } catch (Exception e) {
            logger.error("Error en login", e);
            response.put("success", false);
            response.put("message", "Error en login: " + e.getMessage());
            return ResponseEntity.status(HttpStatus.INTERNAL_SERVER_ERROR).body(response);
        }
    }
    
    @GetMapping("/check/{usuario}")
    public ResponseEntity<Map<String, Object>> checkUser(@PathVariable String usuario) {
        Map<String, Object> response = new HashMap<>();
        
        try {
            boolean exists = usuarioDAO.existsByNombre(usuario);
            response.put("exists", exists);
            return ResponseEntity.ok(response);
            
        } catch (Exception e) {
            logger.error("Error al verificar usuario", e);
            response.put("error", "Error al verificar usuario");
            return ResponseEntity.status(HttpStatus.INTERNAL_SERVER_ERROR).body(response);
        }
    }
}
