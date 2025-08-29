// ============================================================================
// SISTEMA DE GESTIÓN DE BIBLIOTECA - JAVASCRIPT PRINCIPAL
// ============================================================================
// Este archivo contiene todas las funcionalidades interactivas y efectos
// visuales para mejorar la experiencia del usuario en la aplicación
// ============================================================================

// Documentación de bundling y minificación
// Ver: https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification

// ============================================================================
// EFECTOS PARA TABLAS Y ELEMENTOS DE LA INTERFAZ
// ============================================================================
// Se ejecuta cuando el DOM está completamente cargado
document.addEventListener('DOMContentLoaded', function() {
    
    // ============================================================================
    // ANIMACIÓN DE APARICIÓN GRADUAL PARA FILAS DE TABLA
    // ============================================================================
    // Hace que las filas de la tabla aparezcan una por una con un efecto suave
    const tableRows = document.querySelectorAll('tbody tr');
    tableRows.forEach((row, index) => {
        // Inicialmente ocultar la fila
        row.style.opacity = '0';
        row.style.transform = 'translateY(20px)'; // Desplazada hacia abajo
        
        // Aplicar la animación con un retraso basado en el índice
        setTimeout(() => {
            row.style.transition = 'all 0.5s ease'; // Transición suave
            row.style.opacity = '1'; // Hacer visible
            row.style.transform = 'translateY(0)'; // Posición normal
        }, index * 100); // Cada fila aparece 100ms después que la anterior
    });

    // ============================================================================
    // EFECTO HOVER MEJORADO PARA LAS CARDS
    // ============================================================================
    // Añade efectos de elevación y escala cuando se pasa el mouse sobre las cards
    const cards = document.querySelectorAll('.card');
    cards.forEach(card => {
        // Cuando el mouse entra en la card
        card.addEventListener('mouseenter', function() {
            this.style.transform = 'translateY(-10px) scale(1.02)'; // Elevar y agrandar
        });
        
        // Cuando el mouse sale de la card
        card.addEventListener('mouseleave', function() {
            this.style.transform = 'translateY(0) scale(1)'; // Volver a posición normal
        });
    });

    // ============================================================================
    // EFECTO DE CONTADOR PARA LOS BADGES
    // ============================================================================
    // Añade efectos de rotación y escala a los badges al hacer hover
    const badges = document.querySelectorAll('.badge');
    badges.forEach(badge => {
        // Cuando el mouse entra en el badge
        badge.addEventListener('mouseenter', function() {
            this.style.transform = 'scale(1.1) rotate(5deg)'; // Agrandar y rotar
        });
        
        // Cuando el mouse sale del badge
        badge.addEventListener('mouseleave', function() {
            this.style.transform = 'scale(1) rotate(0deg)'; // Volver a tamaño normal
        });
    });

    // ============================================================================
    // EFECTO DE PULSACIÓN PARA LOS BOTONES
    // ============================================================================
    // Añade un efecto de "pulsación" cuando se hace clic en los botones
    const buttons = document.querySelectorAll('.btn');
    buttons.forEach(button => {
        button.addEventListener('click', function() {
            this.style.transform = 'scale(0.95)'; // Reducir ligeramente el tamaño
            setTimeout(() => {
                this.style.transform = 'scale(1)'; // Volver al tamaño normal
            }, 150); // Después de 150ms
        });
    });

    // ============================================================================
    // EFECTO DE RESALTADO PARA FILAS DE TABLA
    // ============================================================================
    // Añade efectos visuales cuando se pasa el mouse sobre las filas de tabla
    const tableRowsHover = document.querySelectorAll('tbody tr');
    tableRowsHover.forEach(row => {
        // Cuando el mouse entra en la fila
        row.addEventListener('mouseenter', function() {
            this.style.borderLeft = '4px solid #667eea'; // Borde izquierdo azul
            this.style.boxShadow = '0 5px 15px rgba(102, 126, 234, 0.2)'; // Sombra azul
        });
        
        // Cuando el mouse sale de la fila
        row.addEventListener('mouseleave', function() {
            this.style.borderLeft = '4px solid transparent'; // Borde transparente
            this.style.boxShadow = 'none'; // Sin sombra
        });
    });

    // ============================================================================
    // EFECTO DE CARGA PARA FORMULARIOS
    // ============================================================================
    // Cambia el texto del botón de envío y lo deshabilita durante el procesamiento
    const forms = document.querySelectorAll('form');
    forms.forEach(form => {
        form.addEventListener('submit', function() {
            const submitBtn = this.querySelector('button[type="submit"]');
            if (submitBtn) {
                submitBtn.innerHTML = '<i class="bi bi-hourglass-split"></i> Procesando...'; // Cambiar texto
                submitBtn.disabled = true; // Deshabilitar botón
            }
        });
    });

    // ============================================================================
    // TOOLTIP PERSONALIZADO
    // ============================================================================
    // Crea tooltips personalizados con gradientes y efectos modernos
    const tooltipElements = document.querySelectorAll('[title]');
    tooltipElements.forEach(element => {
        // Cuando el mouse entra en el elemento
        element.addEventListener('mouseenter', function(e) {
            // Crear el elemento tooltip
            const tooltip = document.createElement('div');
            tooltip.className = 'custom-tooltip';
            tooltip.textContent = this.getAttribute('title'); // Obtener el texto del tooltip
            
            // Aplicar estilos CSS inline para el tooltip
            tooltip.style.cssText = `
                position: absolute;
                background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
                color: white;
                padding: 8px 12px;
                border-radius: 8px;
                font-size: 12px;
                font-weight: 600;
                z-index: 1000;
                pointer-events: none;
                opacity: 0;
                transition: opacity 0.3s ease;
                box-shadow: 0 4px 12px rgba(0,0,0,0.2);
            `;
            
            // Agregar el tooltip al body
            document.body.appendChild(tooltip);
            
            // Calcular la posición del tooltip
            const rect = this.getBoundingClientRect();
            tooltip.style.left = rect.left + (rect.width / 2) - (tooltip.offsetWidth / 2) + 'px';
            tooltip.style.top = rect.top - tooltip.offsetHeight - 10 + 'px';
            
            // Mostrar el tooltip con animación
            setTimeout(() => {
                tooltip.style.opacity = '1';
            }, 10);
            
            // Guardar referencia al tooltip para poder eliminarlo después
            this._tooltip = tooltip;
        });
        
        // Cuando el mouse sale del elemento
        element.addEventListener('mouseleave', function() {
            if (this._tooltip) {
                this._tooltip.remove(); // Eliminar el tooltip
                this._tooltip = null;
            }
        });
    });

    // ============================================================================
    // CONTADOR ANIMADO PARA ESTADÍSTICAS
    // ============================================================================
    // Crea efectos de contador que se incrementan gradualmente
    const counters = document.querySelectorAll('.counter');
    counters.forEach(counter => {
        const target = parseInt(counter.getAttribute('data-target')); // Valor objetivo
        const duration = 2000; // Duración de la animación (2 segundos)
        const increment = target / (duration / 16); // Incremento por frame (60fps)
        let current = 0;
        
        // Función recursiva para actualizar el contador
        const updateCounter = () => {
            current += increment;
            if (current < target) {
                counter.textContent = Math.floor(current); // Mostrar valor actual
                requestAnimationFrame(updateCounter); // Continuar animación
            } else {
                counter.textContent = target; // Mostrar valor final
            }
        };
        
        updateCounter(); // Iniciar la animación
    });

    // ============================================================================
    // SCROLL SUAVE PARA ENLACES INTERNOS
    // ============================================================================
    // Permite navegación suave a secciones dentro de la misma página
    const internalLinks = document.querySelectorAll('a[href^="#"]');
    internalLinks.forEach(link => {
        link.addEventListener('click', function(e) {
            e.preventDefault(); // Prevenir comportamiento por defecto
            const target = document.querySelector(this.getAttribute('href'));
            if (target) {
                target.scrollIntoView({
                    behavior: 'smooth', // Scroll suave
                    block: 'start' // Alinear al inicio del elemento
                });
            }
        });
    });

    // ============================================================================
    // VALIDACIÓN VISUAL PARA FORMULARIOS
    // ============================================================================
    // Añade feedback visual inmediato en los campos de formulario
    const formInputs = document.querySelectorAll('.form-control, .form-select');
    formInputs.forEach(input => {
        // Cuando el campo pierde el foco
        input.addEventListener('blur', function() {
            if (this.value.trim() !== '') {
                // Campo con contenido válido
                this.style.borderColor = '#00b894'; // Borde verde
                this.style.boxShadow = '0 0 0 0.2rem rgba(0, 184, 148, 0.25)'; // Sombra verde
            } else {
                // Campo vacío
                this.style.borderColor = '#e9ecef'; // Borde gris
                this.style.boxShadow = 'none'; // Sin sombra
            }
        });
        
        // Cuando el campo recibe el foco
        input.addEventListener('focus', function() {
            this.style.borderColor = '#667eea'; // Borde azul
            this.style.boxShadow = '0 0 0 0.2rem rgba(102, 126, 234, 0.25)'; // Sombra azul
        });
    });
});

// ============================================================================
// FUNCIONES UTILITARIAS GLOBALES
// ============================================================================

/**
 * Muestra una notificación toast personalizada
 * @param {string} message - Mensaje a mostrar
 * @param {string} type - Tipo de notificación ('success', 'error', 'info')
 */
function showToast(message, type = 'success') {
    // Crear el elemento toast
    const toast = document.createElement('div');
    toast.className = `toast-notification toast-${type}`;
    
    // Definir el icono según el tipo
    const iconClass = type === 'success' ? 'check-circle' : 
                     type === 'error' ? 'exclamation-triangle' : 'info-circle';
    
    // Estructura HTML del toast
    toast.innerHTML = `
        <div class="toast-content">
            <i class="bi bi-${iconClass}"></i>
            <span>${message}</span>
        </div>
    `;
    
    // Definir colores según el tipo
    const colors = {
        success: ['#00b894', '#00a085'],
        error: ['#e17055', '#d63031'],
        info: ['#74b9ff', '#0984e3']
    };
    
    // Aplicar estilos CSS inline
    toast.style.cssText = `
        position: fixed;
        top: 20px;
        right: 20px;
        background: linear-gradient(135deg, ${colors[type][0]} 0%, ${colors[type][1]} 100%);
        color: white;
        padding: 15px 20px;
        border-radius: 10px;
        box-shadow: 0 8px 25px rgba(0,0,0,0.2);
        z-index: 9999;
        transform: translateX(400px);
        transition: transform 0.3s ease;
        font-weight: 600;
    `;
    
    // Agregar el toast al body
    document.body.appendChild(toast);
    
    // Animar la entrada
    setTimeout(() => {
        toast.style.transform = 'translateX(0)';
    }, 100);
    
    // Auto-eliminar después de 3 segundos
    setTimeout(() => {
        toast.style.transform = 'translateX(400px)';
        setTimeout(() => {
            toast.remove();
        }, 300);
    }, 3000);
}

/**
 * Muestra un diálogo de confirmación personalizado
 * @param {string} message - Mensaje de confirmación
 * @returns {boolean} - true si el usuario confirma, false si cancela
 */
function confirmDelete(message = '¿Está seguro de que desea eliminar este elemento?') {
    return confirm(message);
}
