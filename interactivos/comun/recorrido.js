// Muestra un recorrido línea por línea.
// window.RECORRIDO = [{ nombre, codigo: [], pasos: [[lineas, grupos, nota, pregunta?]] }]
(function () {
  const casos = window.RECORRIDO, app = document.getElementById('app');
  const vistas = new Set();
  let c = 0, i = 0, preguntando = false;
  function el(t, clase, texto) { const e = document.createElement(t); if (clase) e.className = clase; if (texto !== undefined) e.textContent = texto; return e; }
  const tabs = el('div', 'fila'), cols = el('div', 'cols'), codigo = el('div', 'codigo'), grupos = el('div');
  const nota = el('p', 'nota'), ops = el('div', 'fila'), nav = el('div', 'fila');
  const ant = el('button', '', 'Anterior'), sig = el('button', '', 'Siguiente'), cuenta = el('span', 'suave');
  nota.setAttribute('aria-live', 'polite');
  cols.append(codigo, grupos); nav.append(ant, sig, cuenta); app.append(tabs, cols, nota, ops, nav);
  if (casos.length > 1) casos.forEach((x, n) => { const b = el('button', '', x.nombre); b.onclick = () => { c = n; i = 0; pintar(); }; tabs.append(b); });
  function dato(n, v) {
    const d = el('div', 'dato'), m = /^(?:objeto|caja|string|arreglo) (\d)$/.exec(v);
    d.append(el('span', 'nombre', n)); if (m) d.append(el('span', '', '→'));
    d.append(el('span', 'ficha' + (m ? ' f' + m[1] : ''), v)); return d;
  }
  function pintar() {
    const x = casos[c], p = x.pasos[i]; preguntando = false; ops.replaceChildren();
    [...tabs.children].forEach((b, n) => b.setAttribute('aria-pressed', n === c));
    codigo.replaceChildren(...x.codigo.map((t, n) => el('div', p[0].includes(n) ? 'on' : '', t || ' ')));
    grupos.replaceChildren(...Object.entries(p[1]).map(([t, ds]) => { const g = el('div', 'grupo'); g.append(el('h2', '', t), ...Object.entries(ds).map(([n, v]) => dato(n, v))); return g; }));
    nota.textContent = p[2]; cuenta.textContent = 'Paso ' + (i + 1) + ' de ' + x.pasos.length;
  }
  ant.onclick = () => { if (preguntando) pintar(); else if (i > 0) { i--; pintar(); } };
  sig.onclick = () => {
    const ps = casos[c].pasos, q = ps[i + 1] && ps[i + 1][3], id = c + '-' + (i + 1);
    if (!ps[i + 1]) return;
    if (!q || vistas.has(id)) { i++; pintar(); return; }
    if (preguntando) { nota.textContent = 'Elige primero una respuesta. ' + q.t; return; }
    preguntando = true; nota.textContent = 'Predice antes de avanzar. ' + q.t;
    ops.replaceChildren(...q.o.map((t, n) => { const b = el('button', '', t); b.onclick = () => { if (n === q.c) { vistas.add(id); i++; pintar(); } else nota.textContent = 'No. ' + q.f + ' Intenta otra vez.'; }; return b; }));
  };
  pintar();
})();
