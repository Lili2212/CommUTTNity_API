// Inicializar reporteros desde localStorage
function cargarReporteros() {
  const reporteros = JSON.parse(localStorage.getItem('reporteros')) || [];
  const tableBody = document.querySelector("#reporteros-table tbody");
  tableBody.innerHTML = ""; // Limpiar tabla antes de cargar los datos

  reporteros.forEach((reportero, index) => {
    const row = document.createElement('tr');
    row.innerHTML = `
      <td>${index + 1}</td>
      <td>${reportero.nombre}</td>
      <td>${reportero.email}</td>
      <td>******</td>
      <td>
        <button class="btn btn-warning" onclick="editarReportero(${index})">Editar</button>
        <button class="btn btn-danger" onclick="eliminarReportero(${index})">Eliminar</button>
      </td>
    `;
    tableBody.appendChild(row);
  });

  // Actualizar el número de usuarios activos
  document.getElementById("usuarios-activos").textContent = reporteros.length;
}

// Agregar un nuevo reportero
document.getElementById("addReporteroForm").addEventListener("submit", function(event) {
  event.preventDefault();
  
  const nombre = document.getElementById("nombreReportero").value;
  const email = document.getElementById("emailReportero").value;
  const password = document.getElementById("passwordReportero").value;

  // Verificar si el formulario tiene los campos completos
  if (nombre === "" || email === "" || password === "") {
    alert("Todos los campos son obligatorios");
    return;
  }

  const reporteros = JSON.parse(localStorage.getItem('reporteros')) || [];
  reporteros.push({ nombre, email, password });
  localStorage.setItem('reporteros', JSON.stringify(reporteros));

  // Cerrar modal y recargar la tabla
  $('#addReporteroModal').modal('hide');
  cargarReporteros();
});

// Editar un reportero
function editarReportero(index) {
  const reporteros = JSON.parse(localStorage.getItem('reporteros')) || [];
  const reportero = reporteros[index];

  document.getElementById("editReporteroId").value = index;
  document.getElementById("editNombreReportero").value = reportero.nombre;
  document.getElementById("editEmailReportero").value = reportero.email;
  document.getElementById("editPasswordReportero").value = reportero.password;

  // Mostrar el modal
  $('#editReporteroModal').modal('show');
}

// Guardar cambios de edición
document.getElementById("editReporteroForm").addEventListener("submit", function(event) {
  event.preventDefault();

  const index = document.getElementById("editReporteroId").value;
  const nombre = document.getElementById("editNombreReportero").value;
  const email = document.getElementById("editEmailReportero").value;
  const password = document.getElementById("editPasswordReportero").value;

  const reporteros = JSON.parse(localStorage.getItem('reporteros')) || [];
  reporteros[index] = { nombre, email, password };
  localStorage.setItem('reporteros', JSON.stringify(reporteros));

  // Cerrar modal y recargar la tabla
  $('#editReporteroModal').modal('hide');
  cargarReporteros();
});

// Eliminar un reportero
function eliminarReportero(index) {
  const confirmacion = confirm("¿Estás seguro de eliminar este reportero?");
  if (confirmacion) {
    const reporteros = JSON.parse(localStorage.getItem('reporteros')) || [];
    reporteros.splice(index, 1);
    localStorage.setItem('reporteros', JSON.stringify(reporteros));
    cargarReporteros();
  }
}

// Mostrar u ocultar la contraseña
document.getElementById("togglePassword").addEventListener("click", function() {
  const passwordField = document.getElementById("passwordReportero");
  const type = passwordField.type === "password" ? "text" : "password";
  passwordField.type = type;
  this.textContent = type === "password" ? "Ver" : "Ocultar";
});

document.getElementById("toggleEditPassword").addEventListener("click", function() {
  const passwordField = document.getElementById("editPasswordReportero");
  const type = passwordField.type === "password" ? "text" : "password";
  passwordField.type = type;
  this.textContent = type === "password" ? "Ver" : "Ocultar";
});

// Cargar los reporteros al iniciar la página
window.onload = cargarReporteros;


// Al hacer login, guardamos el rol en sessionStorage
sessionStorage.setItem('modoUsuario', 'visitante'); // O 'reportero' dependiendo del caso
