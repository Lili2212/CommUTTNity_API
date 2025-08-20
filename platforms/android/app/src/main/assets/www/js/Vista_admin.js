// Simular datos con variables en memoria
let reporteros = [
  { id: 1, nombre: 'Juan Pérez', email: 'juan@utt.com', password: '12345' },
  { id: 2, nombre: 'Ana López', email: 'ana@utt.com', password: '67890' }
];

let usuariosActivos = 5;
let contenidoPublicado = 45;

// Función para cargar estadísticas
function cargarEstadisticas() {
  document.getElementById('usuarios-activos').textContent = usuariosActivos;
  document.getElementById('contenido-publicado').textContent = contenidoPublicado;
  
  // También actualizar versiones móviles
  const mobileActivos = document.getElementById('usuarios-activos-mobile');
  const mobileContenido = document.getElementById('contenido-publicado-mobile');
  if (mobileActivos) mobileActivos.textContent = usuariosActivos;
  if (mobileContenido) mobileContenido.textContent = contenidoPublicado;
}

// Función para cargar los reporteros
function cargarReporteros() {
  const tbody = document.getElementById('reporteros-body');
  tbody.innerHTML = '';

  reporteros.forEach((reportero, index) => {
    const tr = document.createElement('tr');
    tr.innerHTML = `
      <td class="mobile-hide">${reportero.id}</td>
      <td><strong>${reportero.nombre}</strong></td>
      <td><small>${reportero.email}</small></td>
      <td class="d-md-table-cell d-none">${reportero.password}</td>
      <td>
        <button class="btn btn-warning btn-sm btn-sm-mobile" onclick="editarReportero(${index})">
          <i class="fas fa-edit d-md-none"></i>
          <span class="d-md-inline d-none">Editar</span>
        </button>
        <button class="btn btn-danger btn-sm btn-sm-mobile" onclick="eliminarReportero(${index})">
          <i class="fas fa-trash d-md-none"></i>
          <span class="d-md-inline d-none">Eliminar</span>
        </button>
      </td>
    `;
    tbody.appendChild(tr);
  });
}

// Función para agregar un reportero
document.getElementById('addReporteroForm').addEventListener('submit', (e) => {
  e.preventDefault();
  const nombre = document.getElementById('nombreReportero').value;
  const email = document.getElementById('emailReportero').value;
  const password = document.getElementById('passwordReportero').value;

  const newReportero = {
    id: reporteros.length + 1,
    nombre,
    email,
    password
  };
  reporteros.push(newReportero);

  // Actualizar estadísticas
  usuariosActivos++;
  cargarEstadisticas();
  cargarReporteros();
  
  // Cerrar modal y limpiar formulario
  const modal = bootstrap.Modal.getInstance(document.getElementById('addReporteroModal'));
  modal.hide();
  e.target.reset();
});

// Función para editar reportero
function editarReportero(index) {
  const reportero = reporteros[index];

  document.getElementById('editReporteroId').value = reportero.id;
  document.getElementById('editNombreReportero').value = reportero.nombre;
  document.getElementById('editEmailReportero').value = reportero.email;
  document.getElementById('editPasswordReportero').value = reportero.password;

  const modal = new bootstrap.Modal(document.getElementById('editReporteroModal'));
  modal.show();
}

document.getElementById('editReporteroForm').addEventListener('submit', (e) => {
  e.preventDefault();
  const id = parseInt(document.getElementById('editReporteroId').value);
  const nombre = document.getElementById('editNombreReportero').value;
  const email = document.getElementById('editEmailReportero').value;
  const password = document.getElementById('editPasswordReportero').value;

  const reporteroIndex = reporteros.findIndex(r => r.id === id);
  if (reporteroIndex !== -1) {
    reporteros[reporteroIndex] = { id, nombre, email, password };
  }

  cargarReporteros();
  const modal = bootstrap.Modal.getInstance(document.getElementById('editReporteroModal'));
  modal.hide();
});

// Función para eliminar un reportero
function eliminarReportero(index) {
  if (confirm('¿Estás seguro de que deseas eliminar este reportero?')) {
    reporteros.splice(index, 1);
    usuariosActivos = Math.max(0, usuariosActivos - 1);
    cargarEstadisticas();
    cargarReporteros();
  }
}

// Toggle password visibility
document.getElementById('togglePassword').addEventListener('click', function() {
  const passwordInput = document.getElementById('passwordReportero');
  const icon = this.querySelector('i');
  
  if (passwordInput.type === 'password') {
    passwordInput.type = 'text';
    icon.classList.remove('fa-eye');
    icon.classList.add('fa-eye-slash');
  } else {
    passwordInput.type = 'password';
    icon.classList.remove('fa-eye-slash');
    icon.classList.add('fa-eye');
  }
});

document.getElementById('toggleEditPassword').addEventListener('click', function() {
  const passwordInput = document.getElementById('editPasswordReportero');
  const icon = this.querySelector('i');
  
  if (passwordInput.type === 'password') {
    passwordInput.type = 'text';
    icon.classList.remove('fa-eye');
    icon.classList.add('fa-eye-slash');
  } else {
    passwordInput.type = 'password';
    icon.classList.remove('fa-eye-slash');
    icon.classList.add('fa-eye');
  }
});

// Cargar datos iniciales al cargar la página
window.addEventListener('load', () => {
  cargarEstadisticas();
  cargarReporteros();
});

// Actualizar estadísticas periódicamente (simulación)
setInterval(() => {
  const randomIncrement = Math.random() > 0.7 ? 1 : 0;
  contenidoPublicado += randomIncrement;
  cargarEstadisticas();
}, 30000); // Cada 30 segundos

// Función para cerrar sesión
document.getElementById('cerrarSesionBtn').addEventListener('click', function(e) {
  e.preventDefault();
  
  // Mostrar confirmación
  if (confirm('¿Estás seguro de que deseas cerrar sesión?')) {
    // Aquí puedes agregar lógica adicional como:
    // - Limpiar tokens de autenticación
    // - Hacer una petición al servidor para invalidar la sesión
    // - Limpiar datos locales
    
    // Simular cierre de sesión con animación
    document.body.classList.add('loading');
    
    setTimeout(() => {
      // Redirigir a la página de login o inicio
      alert('Sesión cerrada exitosamente');
      // window.location.href = 'login.html'; // Descomenta para redirigir
      document.body.classList.remove('loading');
    }, 1000);
  }
});