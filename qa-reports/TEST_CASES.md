# Casos de prueba

| Caso | Comprobación | Resultado | Evidencia |
| --- | --- | --- | --- |
| QA-T01 | Portada | PASSED | HTTP 200 y título Inicio |
| QA-T02 | Carga de la página del mapa | PASSED | HTTP 200 y título Mapa de reportes |
| QA-T03 | Listado de zonas y destinos distintos | PASSED | HTTP 200 y enlaces a /Zonas/Details/1 y /Zonas/Details/2 |
| QA-T04 | Carga de inicio de sesión y registro | PASSED | Ambas páginas HTTP 200 |
| QA-T05 | Abrir creación de reportes sin sesión | PASSED | HTTP 302 y formulario de inicio de sesión |
| QA-T06 | Abrir administración sin sesión | PASSED | HTTP 302 y formulario de inicio de sesión |
| QA-T07 | Abrir panel funcionario sin sesión | PASSED | HTTP 302 y formulario de inicio de sesión |
| QA-T08 | Carga de los dos detalles públicos | PASSED | HTTP 200 en cada destino |
| QA-T09 | Agrupación y presentación de zona 1 | FAILED | [Captura](evidence/zona-1.png) |
| QA-T10 | Agrupación y presentación de zona 2 | FAILED | [Captura](evidence/zona-2.png) |
| QA-T11 | Destino del enlace Edit | FAILED | /Zonas/Edit/1 devuelve HTTP 404 |
| QA-T12 | Página de acceso denegado | FAILED | [HTTP 500](evidence/acceso-denegado-500.png) |
| QA-T13 | Pruebas con teclado, clics y secuencias del navegador | BLOCKED | Conector del navegador indisponible. Edge se usó por URL |
| QA-T14 | Validación visual interactiva de marcadores y ventanas emergentes | BLOCKED | Mismo bloqueo de automatización interactiva |
| QA-T15 | Registro, duplicados, envío de evidencia y persistencia | NOT EXECUTED | Requiere preparar cuentas y reportes de prueba a través de la aplicación |
| QA-T16 | Cambios de estado, autorización y auditoría | NOT EXECUTED | Requiere un flujo con usuarios e incidencias de prueba |
