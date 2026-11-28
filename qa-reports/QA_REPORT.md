# Auditoría funcional de AquaPrior

Se revisó AquaPrior_NewVersion en http://localhost:5297 con Edge automatizado y verificación HTTP. La instancia usó la base LocalDB existente. Las pruebas de esta pasada consultaron páginas y registros existentes.

Se ejecutaron 12 casos. Aprobaron 8 y fallaron 4. Quedaron 2 bloqueados y 2 sin ejecutar. Se confirmaron 3 defectos, 2 de severidad media y 1 baja.

Los dos enlaces de detalles apuntan a incidencias distintas y devuelven HTTP 200. El problema común está en la presentación de la ficha. También se confirmó que el enlace Edit devuelve 404 y que la página de acceso denegado devuelve 500.

El conector del navegador no estuvo disponible. Edge permitió cargar páginas y tomar capturas. Las acciones de formulario, uso del teclado e interacciones del mapa quedan fuera de la cobertura verificada en esta pasada.
