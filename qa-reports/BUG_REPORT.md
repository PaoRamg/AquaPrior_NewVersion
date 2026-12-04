# Defectos confirmados

## QA-01 · Fichas de incidencia desordenadas

Módulo Zonas afectadas. Tipo visual y usabilidad. Severidad media. Prioridad P2.

- Given la lista tiene las dos incidencias disponibles.
- When se abre el destino de cada enlace «Consultar detalles».
- Then cada ficha debería mostrar primero el distrito, el tipo y el estado, seguidos de métricas agrupadas y etiquetadas en español.

Actual. Ambas fichas muestran etiquetas técnicas en inglés y campos sin agrupar. En la captura de la zona 1, solo el primer par etiqueta-valor se alinea en la misma fila y la duración se muestra como una fracción larga.

Causa probable. La vista usa nombres crudos del modelo y cierra la lista de descripción tras el primer dato.

Solución propuesta. Usar una sola estructura válida por grupo, etiquetas en español y unidades legibles.

Evidencia. [Zona 1](evidence/zona-1.png) y [Zona 2](evidence/zona-2.png).

## QA-02 · El enlace Edit devuelve 404

Módulo Zonas afectadas. Tipo funcional. Severidad baja. Prioridad P3.

- Given la ficha pública de la zona 1 contiene el enlace Edit.
- When se abre su destino /Zonas/Edit/1.
- Then la página debería ocultar esa acción si el flujo público no permite editar.

Actual. El destino devuelve HTTP 404. El controlador de zonas solo implementa el listado y el detalle.

Solución propuesta. Retirar el enlace de la ficha pública. Evidencia complementaria en [casos ejecutados](TEST_CASES.md).

## QA-03 · La página de acceso denegado devuelve 500

Módulo Cuenta. Tipo funcional. Severidad media. Prioridad P2.

- Given la aplicación está iniciada.
- When se abre /Account/AccessDenied.
- Then se debería mostrar un mensaje claro y una salida hacia una página disponible.

Actual. HTTP 500. El diagnóstico menciona una vista AccessDenied ausente.

Solución propuesta. Crear la vista de acceso denegado y verificar el flujo con una cuenta sin el rol requerido.

Evidencia. [Pantalla de error](evidence/acceso-denegado-500.png).
