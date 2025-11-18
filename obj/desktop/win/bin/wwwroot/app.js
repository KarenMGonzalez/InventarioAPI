/********************************************
 * IPC TEST
 ********************************************/

if (window.electron?.ipcRenderer) {
    window.electron.ipcRenderer.send("ping");
    window.electron.ipcRenderer.on("pong", msg => {
        document.getElementById("ping-resultado").innerText = "Conexión IPC OK: " + msg;
    });
}

/********************************************
 * CANASTA
 ********************************************/
let canasta = [];

function renderCanasta() {
    let cont = document.getElementById("lista-canasta");
    cont.innerHTML = "";

    let total = 0;

    canasta.forEach(item => {
        total += item.cantidad * item.precio;
        cont.innerHTML += `
            <div class="item-canasta">
                <strong>${item.nombre}</strong><br>
                ${item.cantidad} × $${item.precio}
                <button class="btn btn-sm btn-danger mt-1" onclick="eliminarDeCanasta(${item.id})">X</button>
            </div>`;
    });

    document.getElementById("total-canasta").innerText = total.toFixed(2);
}

function agregarACanasta(prod) {
    const existente = canasta.find(x => x.id === prod.id);

    if (existente) {
        existente.cantidad += prod.cantidad;
    } else {
        canasta.push(prod);
    }

    renderCanasta();
}

function eliminarDeCanasta(id) {
    canasta = canasta.filter(p => p.id !== id);
    renderCanasta();
}

/********************************************
 * PRODUCTOS
 ********************************************/
async function cargarProductos() {
    const lista = await fetch("/productos").then(r => r.json());
    const tabla = document.getElementById("tabla-productos");
    tabla.innerHTML = "";

    lista.forEach(p => {
        tabla.innerHTML += `
            <tr>
                <td><input type="checkbox" class="chk" value="${p.id}"></td>
                <td>${p.nombre}</td>
                <td>${p.categoria}</td>
                <td>${p.tipoVenta}</td>
                <td>$${p.precio}</td>
                <td>
                    <input id="cant-${p.id}" class="form-control" type="number" min="0" step="0.1">
                </td>
                <td>
                    <button class="btn btn-primary btn-sm" onclick="agregarClick(${p.id}, '${p.nombre}', ${p.precio})">+</button>
                </td>
            </tr>`;
    });
}

cargarProductos();

function agregarClick(id, nombre, precio) {
    const cant = parseFloat(document.getElementById("cant-" + id).value) || 0;
    if (cant <= 0) return alert("Ingresá una cantidad válida.");

    agregarACanasta({ id, nombre, precio, cantidad: cant });
}

/********************************************
 * ELIMINAR PRODUCTOS
 ********************************************/
document.getElementById("btn-eliminar").onclick = async () => {
    const ids = [...document.querySelectorAll(".chk:checked")].map(c => parseInt(c.value));

    if (ids.length === 0) return alert("Seleccioná productos para eliminar.");

    await Promise.all(ids.map(id => fetch(`/productos/${id}`, { method: "DELETE" })));

    cargarProductos();
};

/********************************************
 * AGREGAR PRODUCTO NUEVO
 ********************************************/
document.getElementById("btn-agregar").onclick = async () => {
    const nuevo = {
        nombre: document.getElementById("nuevo-nombre").value,
        categoria: document.getElementById("nuevo-categoria").value,
        tipoVenta: document.getElementById("nuevo-tipoVenta").value,
        precio: parseFloat(document.getElementById("nuevo-precio").value)
    };

    if (!nuevo.nombre || isNaN(nuevo.precio)) return alert("Completá nombre y precio.");

    await fetch("/productos", {
        method: "POST",
        headers: {"Content-Type": "application/json"},
        body: JSON.stringify(nuevo)
    });

    cargarProductos();
};

/********************************************
 * CALCULAR VUELTO
 ********************************************/
document.getElementById("btn-calcular").onclick = () => {
    const pago = parseFloat(document.getElementById("pago").value) || 0;
    const total = canasta.reduce((acc, p) => acc + p.cantidad * p.precio, 0);

    const vuelto = pago - total;

    document.getElementById("resultado").innerText = `Vuelto: $${vuelto.toFixed(2)}`;
};
    
  // 🌙  MODO OSCURO
  document.addEventListener('DOMContentLoaded', () => {
      const btn = document.getElementById('toggle-theme');

      // Aplicar tema guardado en localStorage
      if (localStorage.getItem('theme') === 'dark') {
          document.body.classList.add('dark-mode');
      }

      if (!btn) return;

      btn.addEventListener('click', () => {
          document.body.classList.toggle('dark-mode');
          const isDark = document.body.classList.contains('dark-mode');
          localStorage.setItem('theme', isDark ? 'dark' : 'light');
      });

    });
