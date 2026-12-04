# AquaPrior Trujillo — ASP.NET Core MVC

Aplicación académica funcional en un único proyecto ASP.NET Core MVC (.NET 8), organizada por Models, Data, Controllers, Views, Repositories, Services, interfaces y estrategias.

## Requisitos

* Windows 10/11
* Visual Studio 2022 actualizado con la carga de trabajo **ASP.NET y desarrollo web** y SDK .NET 8
* SQL Server LocalDB (incluido habitualmente con Visual Studio) o SQL Server
* Conexión a internet para Bootstrap, Leaflet y los mosaicos de OpenStreetMap

## Ejecutar

1. Extrae el ZIP.
2. Abre `AquaPrior.csproj` en Visual Studio 2022.
3. Revisa `appsettings.json` y ajusta `DefaultConnection` si tu SQL Server no usa LocalDB.
4. Ejecuta con HTTPS (`F5`). La aplicación aplica las migraciones pendientes y crea los roles, el administrador inicial y el catálogo de ubicaciones.
5. Abre la URL local. La landing pública no requiere iniciar sesión.

### Administrador inicial

* Correo: `admin@aquaprior.local`
* Contraseña: `AquaPrior2026!`





Libra\*123

**Cambia la contraseña y el secreto de administrador antes de desplegar o compartir la aplicación.** Se configura desde `AdminSeed` en `appsettings.json` para el entorno académico local. No publicar estas credenciales.

## Funcionalidades

* Landing pública y mapa de reportes.
* Registro e inicio de sesión con ASP.NET Core Identity.
* Roles: Ciudadano, Funcionario y Administrador.
* Ciudadano: registrar falta de agua, baja presión o posible fuga; seleccionar ubicación manualmente en mapa o usar geolocalización del navegador; subir evidencia JPG/PNG/WEBP (máximo 5 MB); consultar sus reportes.
* Agrupación automática inicial por tipo de incidencia, proximidad (500 m) y ventana temporal (48 h).
* Priorización mediante Strategy con pesos iniciales: viviendas 30%, duración 25%, servicios esenciales 20%, gravedad 15%, extensión geográfica 10%. La puntuación se normaliza con los datos disponibles y muestra cobertura; con cobertura menor al 50% se marca provisional.
* Funcionario autorizado: revisar incidencia, registrar observación y comunicar estado.
* Administrador: autorizar cuentas como funcionarios y consultar auditoría.
* Administrador: gestionar departamentos y ciudades desde **Ciudades y coordenadas**. Las ciudades son el detalle de cada departamento y guardan latitud, longitud y estado activo.
* Ciudadano: elegir una ciudad del catálogo al reportar. El mapa y las coordenadas iniciales se actualizan con el punto configurado; el marcador se puede mover para precisar el lugar.

## Patrones

* **Repository:** `IRepository<T>` / `Repository<T>` para acceso a datos.
* **Strategy:** `IPrioritizationStrategy` / `WeightedPriorityStrategy` para sustituir el algoritmo sin cambiar el servicio consumidor.
* **Dependency Injection:** registro de interfaces e implementaciones en `Program.cs`.

## Notas importantes del prototipo

* Los pesos y umbrales son parámetros académicos iniciales, no criterios oficiales de SEDALIB ni de una municipalidad.
* La agrupación geográfica no demuestra que exista una rotura física. Solo identifica reportes compatibles.
* La cantidad de reportes no equivale a la cantidad de viviendas afectadas. El formulario recoge una estimación voluntaria, no verificada.
* La revisión institucional es opcional. El flujo ciudadano y el ranking funcionan sin funcionarios.
* Las coordenadas públicas se redondean para reducir exposición de domicilios exactos. Las coordenadas originales quedan almacenadas para la gestión interna.
* La geolocalización del navegador requiere permiso del usuario y un contexto seguro (HTTPS o localhost). Si se deniega, se puede seleccionar el punto manualmente.
* Las imágenes se guardan en `wwwroot/uploads`; en un despliegue real, usar almacenamiento privado, validación de contenido y controles adicionales.
* La migración `202612010001_AddDepartmentCityCatalog` agrega el catálogo y relaciones opcionales en `Reports` e `Incidents`; los reportes históricos se conservan. También se incluye `Data/Migrations/ActualizarCatalogoUbicaciones.sql` para aplicar el mismo cambio desde SSMS si se prefiere.
* Las coordenadas incluidas son centros iniciales aproximados. Un administrador puede corregirlas en el catálogo antes de usarlas como referencia.
* Los recursos de Bootstrap, Leaflet y OpenStreetMap se cargan desde internet.

## Estructura

```
AquaPrior/
├── Controllers/
├── Data/
├── Models/
├── Repositories/
├── Services/
│   ├── Interfaces/
│   └── Strategies/
├── ViewModels/
├── Views/
└── wwwroot/
    ├── css/
    ├── js/
    └── uploads/
```

