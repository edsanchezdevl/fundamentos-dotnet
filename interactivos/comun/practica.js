// Preguntas de una en una, con respuesta inmediata.
// window.PRACTICA = [{ t: texto, c: codigo, o: [opciones], ok: indice, p: porque }]
(function () {
  const Q = window.PRACTICA, app = document.getElementById('app');
  let i = 0, bien = 0, hecha = false;
  function el(t, clase, texto) { const e = document.createElement(t); if (clase) e.className = clase; if (texto !== undefined) e.textContent = texto; return e; }
  const cuenta = el('p', 'suave'), texto = el('h2'), cod = el('pre'), ops = el('div', 'fila'), nota = el('p', 'nota'), sig = el('button', '', 'Siguiente');
  nota.setAttribute('aria-live', 'polite'); app.append(cuenta, texto, cod, ops, nota, sig);
  function marcador() { cuenta.textContent = 'Pregunta ' + (i + 1) + ' de ' + Q.length + '. Aciertos: ' + bien; }
  function pintar() {
    const q = Q[i]; hecha = false; marcador(); texto.textContent = q.t; cod.textContent = q.c || ''; cod.hidden = !q.c;
    nota.textContent = ''; nota.className = 'nota'; sig.textContent = i === Q.length - 1 ? 'Repetir' : 'Siguiente';
    ops.replaceChildren(...q.o.map((t, n) => { const b = el('button', '', t); b.onclick = () => {
      if (hecha) return; hecha = true; const ok = n === q.ok; if (ok) bien++;
      b.setAttribute('aria-pressed', 'true'); nota.className = 'nota ' + (ok ? 'bien' : 'mal');
      nota.textContent = (ok ? 'Correcto. ' : 'No, es: ' + q.o[q.ok] + '. ') + q.p; marcador();
      if (i === Q.length - 1) nota.textContent += ' Terminaste con ' + bien + ' de ' + Q.length + '.'; }; return b; }));
  }
  sig.onclick = () => { if (!hecha) { nota.textContent = 'Elige primero una respuesta.'; return; } if (i === Q.length - 1) { i = 0; bien = 0; } else i++; pintar(); };
  pintar();
})();
