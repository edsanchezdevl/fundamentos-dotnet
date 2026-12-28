// Cambia entre opciones y muestra qué pasa con cada una.
// window.OPCIONES = { pregunta, fijo?, opciones: [{ nombre, codigo, filas: [[expresion, resultado, clase]], nota }] }
(function () {
  const X = window.OPCIONES, app = document.getElementById('app');
  function el(t, clase, texto) { const e = document.createElement(t); if (clase) e.className = clase; if (texto !== undefined) e.textContent = texto; return e; }
  const tabs = el('div', 'fila'), codigo = el('pre'), filas = el('div'), nota = el('p', 'nota');
  nota.setAttribute('aria-live', 'polite');
  app.append(el('h2', '', X.pregunta), tabs, codigo);
  if (X.fijo) app.append(el('h2', '', 'El mismo código en todos los casos'), el('pre', '', X.fijo));
  app.append(filas, nota);
  X.opciones.forEach((o, n) => { const b = el('button', '', o.nombre); b.onclick = () => pintar(n); tabs.append(b); });
  function pintar(n) {
    const o = X.opciones[n];
    [...tabs.children].forEach((b, k) => b.setAttribute('aria-pressed', k === n));
    codigo.textContent = o.codigo;
    filas.replaceChildren(...o.filas.map(([e, r, c]) => { const g = el('div', 'grupo'); g.append(el('div', 'nombre', e), el('div', c || '', r)); return g; }));
    nota.textContent = o.nota;
  }
  pintar(0);
})();
