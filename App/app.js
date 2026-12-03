const STORAGE_KEY = "equipos_inventario";
const SESSION_KEY = "usuario_sesion";

const DATOS_INICIALES = [
  { id: 1, nombre: "Router Cisco 2900", categoria: "Red", serial: "SN-1001", cantidad: 4 },
  { id: 2, nombre: "Laptop Dell Latitude", categoria: "Computo", serial: "SN-2040", cantidad: 12 }
];

let idPendienteEliminar = null;

function cargarEquipos() {
  const guardado = localStorage.getItem(STORAGE_KEY);
  if (!guardado) {
    localStorage.setItem(STORAGE_KEY, JSON.stringify(DATOS_INICIALES));
    return [...DATOS_INICIALES];
  }
  return JSON.parse(guardado);
}

function guardarEquipos(lista) {
  localStorage.setItem(STORAGE_KEY, JSON.stringify(lista));
}

function mostrarMensaje(id, texto) {
  const el = document.getElementById(id);
  el.textContent = texto;
  el.classList.remove("oculto");
}

function ocultarMensajesForm() {
  document.getElementById("form-error").classList.add("oculto");
  document.getElementById("form-exito").classList.add("oculto");
}

function renderizarTabla() {
  const equipos = cargarEquipos();
  const filtro = document.getElementById("input-buscar").value.trim().toLowerCase();
  const filtrados = equipos.filter(e =>
    e.nombre.toLowerCase().includes(filtro) ||
    e.serial.toLowerCase().includes(filtro) ||
    e.categoria.toLowerCase().includes(filtro)
  );

  const tbody = document.getElementById("tabla-body");
  const msgVacio = document.getElementById("mensaje-vacio");
  document.getElementById("contador-equipos").textContent = filtrados.length;
  tbody.innerHTML = "";

  if (equipos.length === 0) {
    msgVacio.textContent = "No hay equipos registrados.";
    msgVacio.classList.remove("oculto");
    return;
  }

  if (filtrados.length === 0) {
    msgVacio.textContent = "No se encontraron equipos.";
    msgVacio.classList.remove("oculto");
    return;
  }

  msgVacio.classList.add("oculto");

  filtrados.forEach(equipo => {
    const tr = document.createElement("tr");
    tr.className = "fila-equipo";
    tr.dataset.id = equipo.id;
    tr.innerHTML = `
      <td class="col-nombre">${equipo.nombre}</td>
      <td class="col-categoria">${equipo.categoria}</td>
      <td class="col-serial">${equipo.serial}</td>
      <td class="col-cantidad">${equipo.cantidad}</td>
      <td>
        <button type="button" class="btn-tabla btn-editar" data-id="${equipo.id}">Editar</button>
        <button type="button" class="btn-tabla btn-peligro btn-eliminar" data-id="${equipo.id}">Eliminar</button>
      </td>
    `;
    tbody.appendChild(tr);
  });

  document.querySelectorAll(".btn-editar").forEach(btn => {
    btn.addEventListener("click", () => cargarParaEditar(Number(btn.dataset.id)));
  });

  document.querySelectorAll(".btn-eliminar").forEach(btn => {
    btn.addEventListener("click", () => abrirModalEliminar(Number(btn.dataset.id)));
  });
}

function cargarParaEditar(id) {
  const equipo = cargarEquipos().find(e => e.id === id);
  if (!equipo) return;

  ocultarMensajesForm();
  document.getElementById("equipo-id").value = equipo.id;
  document.getElementById("equipo-nombre").value = equipo.nombre;
  document.getElementById("equipo-categoria").value = equipo.categoria;
  document.getElementById("equipo-serial").value = equipo.serial;
  document.getElementById("equipo-cantidad").value = equipo.cantidad;
  document.getElementById("titulo-formulario").textContent = "Editar equipo";
  document.getElementById("btn-guardar").textContent = "Actualizar equipo";
  document.getElementById("btn-cancelar-edicion").classList.remove("oculto");
}

function limpiarFormulario() {
  document.getElementById("form-equipo").reset();
  document.getElementById("equipo-id").value = "";
  document.getElementById("titulo-formulario").textContent = "Registrar equipo";
  document.getElementById("btn-guardar").textContent = "Guardar equipo";
  document.getElementById("btn-cancelar-edicion").classList.add("oculto");
}

function abrirModalEliminar(id) {
  const equipo = cargarEquipos().find(e => e.id === id);
  if (!equipo) return;

  idPendienteEliminar = id;
  document.getElementById("texto-modal-eliminar").textContent =
    `¿Seguro que deseas eliminar "${equipo.nombre}"?`;
  document.getElementById("modal-eliminar").classList.remove("oculto");
}

function cerrarModalEliminar() {
  idPendienteEliminar = null;
  document.getElementById("modal-eliminar").classList.add("oculto");
}

function mostrarVistaApp(usuario) {
  document.getElementById("vista-login").classList.add("oculto");
  document.getElementById("vista-app").classList.remove("oculto");
  document.getElementById("usuario-activo").textContent = `Sesión iniciada como: ${usuario}`;
  renderizarTabla();
}

document.getElementById("form-login").addEventListener("submit", e => {
  e.preventDefault();
  const usuario = document.getElementById("login-usuario").value.trim();
  const clave = document.getElementById("login-clave").value.trim();
  const errorEl = document.getElementById("login-error");
  errorEl.classList.add("oculto");

  if (usuario.length < 4 || usuario.length > 20 || clave.length < 4 || clave.length > 20) {
    mostrarMensaje("login-error", "El usuario y la clave deben tener entre 4 y 20 caracteres.");
    return;
  }

  if (usuario !== "admin" || clave !== "1234") {
    mostrarMensaje("login-error", "Usuario o clave incorrectos.");
    return;
  }

  localStorage.setItem(SESSION_KEY, usuario);
  mostrarVistaApp(usuario);
});

document.getElementById("btn-logout").addEventListener("click", () => {
  localStorage.removeItem(SESSION_KEY);
  document.getElementById("vista-app").classList.add("oculto");
  document.getElementById("vista-login").classList.remove("oculto");
  document.getElementById("form-login").reset();
});

document.getElementById("form-equipo").addEventListener("submit", e => {
  e.preventDefault();
  ocultarMensajesForm();

  const idTexto = document.getElementById("equipo-id").value;
  const nombre = document.getElementById("equipo-nombre").value.trim();
  const categoria = document.getElementById("equipo-categoria").value;
  const serial = document.getElementById("equipo-serial").value.trim();
  const cantidadTexto = document.getElementById("equipo-cantidad").value.trim();

  if (!nombre || !serial || cantidadTexto === "") {
    mostrarMensaje("form-error", "Completa todos los campos obligatorios.");
    return;
  }

  if (nombre.length < 3 || nombre.length > 40) {
    mostrarMensaje("form-error", "El nombre debe tener entre 3 y 40 caracteres.");
    return;
  }

  const cantidad = Number(cantidadTexto);
  if (!Number.isInteger(cantidad) || cantidad < 1 || cantidad > 999) {
    mostrarMensaje("form-error", "La cantidad debe estar entre 1 y 999.");
    return;
  }

  const equipos = cargarEquipos();

  if (idTexto) {
    const idx = equipos.findIndex(item => item.id === Number(idTexto));
    if (idx !== -1) {
      equipos[idx] = { id: Number(idTexto), nombre, categoria, serial, cantidad };
      guardarEquipos(equipos);
      mostrarMensaje("form-exito", "Equipo actualizado correctamente.");
    }
  } else {
    const nuevoId = equipos.length > 0 ? Math.max(...equipos.map(item => item.id)) + 1 : 1;
    equipos.push({ id: nuevoId, nombre, categoria, serial, cantidad });
    guardarEquipos(equipos);
    mostrarMensaje("form-exito", "Equipo registrado correctamente.");
  }

  limpiarFormulario();
  renderizarTabla();
});

document.getElementById("btn-cancelar-edicion").addEventListener("click", () => {
  ocultarMensajesForm();
  limpiarFormulario();
});

document.getElementById("input-buscar").addEventListener("input", renderizarTabla);

document.getElementById("btn-confirmar-eliminar").addEventListener("click", () => {
  if (idPendienteEliminar === null) return;
  const restantes = cargarEquipos().filter(e => e.id !== idPendienteEliminar);
  guardarEquipos(restantes);
  cerrarModalEliminar();
  renderizarTabla();
});

document.getElementById("btn-cancelar-eliminar").addEventListener("click", cerrarModalEliminar);

const sesionActiva = localStorage.getItem(SESSION_KEY);
if (sesionActiva) {
  mostrarVistaApp(sesionActiva);
}