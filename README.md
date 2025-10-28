# 📊 POSBUS Suray - Visualizador de Cierres de Caja

Aplicación de escritorio para Windows que permite visualizar y analizar los cierres de caja sincronizados desde la aplicación móvil POSBUS.

![Versión](https://img.shields.io/badge/version-1.0.0-blue.svg)
![.NET](https://img.shields.io/badge/.NET-8.0-purple.svg)
![License](https://img.shields.io/badge/license-Internal-green.svg)

## 🚀 Características

- ✅ **Visualización en tiempo real** de cierres de caja sincronizados
- 📊 **Dashboard interactivo** con estadísticas y gráficos
- 🔍 **Filtros avanzados** por fecha, dispositivo e ID
- 📑 **Exportación** a Excel y PDF
- 🎨 **Interfaz moderna** con Material Design
- 🔄 **Sincronización automática** con servidor PostgreSQL remoto
- 🌓 **Soporte para temas** claro y oscuro
- 📈 **Gráficos dinámicos** con LiveCharts
- 🔐 **Contraseñas encriptadas** con AES
- 📝 **Sistema de logging** completo con Serilog

## 📋 Requisitos Previos

### Sistema Operativo
- Windows 10 (versión 1809 o superior)
- Windows 11

### Software Necesario
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) o superior
- Visual Studio 2022 (recomendado) o Visual Studio Code
- Conexión a internet para acceder al servidor PostgreSQL

### Dependencias del Proyecto
Todas las dependencias se instalan automáticamente mediante NuGet:
- Npgsql 8.0
- MaterialDesignThemes 5.0
- LiveCharts.Wpf 0.9
- ClosedXML 0.102
- QuestPDF 2024
- CommunityToolkit.Mvvm 8.2
- Serilog 3.1

## 🛠️ Instalación

### Opción 1: Compilar desde código fuente

1. **Clonar el repositorio**
```bash
git clone https://github.com/Roadixito23/posbus_windows_server.git
cd posbus_windows_server
```

2. **Abrir la solución**
```bash
# Con Visual Studio
start POSBusSuray.Visualizador.sln

# O con dotnet CLI
dotnet restore
```

3. **Configurar credenciales**

Editar el archivo `src/POSBusSuray.Visualizador/appsettings.json`:

```json
{
  "DatabaseConnection": {
    "Host": "api.danteaguerorodriguez.work",
    "Port": 5432,
    "Database": "posbus_suray",
    "Username": "posbus_user",
    "Password": "TU_CONTRASEÑA_AQUI"
  }
}
```

4. **Compilar y ejecutar**
```bash
# Modo Debug
dotnet run --project src/POSBusSuray.Visualizador/POSBusSuray.Visualizador.csproj

# Modo Release
dotnet build -c Release
```

### Opción 2: Ejecutar desde binarios compilados

1. Descargar la última versión desde [Releases](#)
2. Descomprimir el archivo
3. Ejecutar `POSBusSuray.Visualizador.exe`
4. Configurar la conexión desde el menú **Configuración**

## ⚙️ Configuración

### Primera Vez

Al iniciar la aplicación por primera vez:

1. Ir a la sección **Configuración** (icono de engranaje en el menú lateral)
2. Completar los datos de conexión:
   - **Host**: api.danteaguerorodriguez.work
   - **Puerto**: 5432
   - **Base de Datos**: posbus_suray
   - **Usuario**: posbus_user
   - **Contraseña**: (proporcionada por el administrador)
3. Hacer clic en **Probar Conexión** para verificar
4. Si la conexión es exitosa, hacer clic en **Guardar**

### Parámetros de Configuración

#### Conexión a Base de Datos
- **Host**: Dirección del servidor PostgreSQL
- **Port**: Puerto de conexión (default: 5432)
- **Database**: Nombre de la base de datos
- **Username**: Usuario de base de datos
- **Password**: Contraseña (se guarda encriptada)
- **SSL Mode**: Modo de conexión SSL (Prefer, Require, Disable)
- **Timeout**: Tiempo máximo de espera en segundos

#### Aplicación
- **Auto Refresh Interval**: Intervalo de actualización automática (60-600 segundos)
- **Theme**: Tema de la aplicación (Light, Dark)
- **Cache Size**: Tamaño del caché de registros
- **Date Format**: Formato de fecha (dd/MM/yyyy)
- **Currency Format**: Formato de moneda (CLP)

#### Exportación
- **Excel Template**: Ruta de plantilla de Excel
- **PDF Logo Path**: Ruta del logo para PDFs
- **Default Export Path**: Ruta por defecto para exportaciones

## 📖 Uso

### Dashboard

El Dashboard muestra un resumen del día actual:

- **Total Ingresos Hoy**: Suma de todos los ingresos del día
- **Cierres del Día**: Cantidad de cierres registrados
- **Transacciones**: Número total de ventas
- **Promedio por Transacción**: Valor promedio de cada venta

**Gráficos:**
- Ingresos de los últimos 7 días
- Distribución de ventas por tipo de pasaje

**Acciones:**
- Botón **Actualizar**: Refresca los datos desde el servidor
- Indicador de **Conexión**: Muestra el estado de conexión (Online/Offline)
- **Última Sincronización**: Timestamp del último cierre recibido

### Cierres de Caja

Lista completa de cierres con opciones de filtrado:

**Filtros disponibles:**
- **Rango de fechas**: Seleccionar fecha inicio y fin
- **Buscar por ID**: Ingresar ID específico del cierre
- **Filtrar por dispositivo**: Seleccionar dispositivo origen

**Columnas del DataGrid:**
- ID del cierre
- Fecha y hora de cierre
- Total de ingresos (formato $3.600)
- Cantidad de transacciones
- Promedio por transacción
- Dispositivo origen
- Fecha de sincronización

**Acciones:**
- **Actualizar**: Refresca la lista desde la base de datos
- **Exportar a Excel**: Exporta los cierres visibles a Excel
- **Ver Detalle**: Doble clic en una fila o botón "Ver" para ver detalles completos
- **Limpiar Filtros**: Restaura los filtros por defecto

**Barra de Estado:**
Muestra el total de registros, ingresos y transacciones de los cierres filtrados.

### Estadísticas

Análisis detallado de períodos personalizados:

**Períodos predefinidos:**
- **Hoy**: Estadísticas del día actual
- **Esta Semana**: Desde lunes hasta domingo
- **Este Mes**: Mes calendario actual
- **Personalizado**: Seleccionar fechas manualmente

**Métricas mostradas:**
- Total de ingresos del período
- Total de transacciones
- Promedio de ingresos por día
- Comparativa con período anterior

**Gráficos:**
- Evolución de ingresos (gráfico de línea)
- Ventas por tipo de pasaje (gráfico de barras)
- Distribución por hora del día

### Configuración

Panel de configuración completo:

**Configuración de Base de Datos:**
- Editar parámetros de conexión
- Probar conexión antes de guardar
- Indicador visual de estado de conexión

**Configuración de Aplicación:**
- Ajustar intervalo de actualización automática (slider 60-600 segundos)
- Cambiar tema (Claro/Oscuro)
- Guardar preferencias

**Información del Sistema:**
- Versión de la aplicación
- Base de datos conectada
- Fecha y hora actual
- Estado del sistema
- Mensajes de error (si los hay)

## 📁 Estructura del Proyecto

```
POSBusSuray.Visualizador/
├── POSBusSuray.Visualizador.sln          # Solución de Visual Studio
├── README.md                              # Este archivo
├── .gitignore                             # Archivos ignorados por Git
├── exports/                               # Archivos exportados (Excel, PDF)
├── logs/                                  # Logs de la aplicación
├── templates/                             # Plantillas de exportación
└── src/
    └── POSBusSuray.Visualizador/
        ├── POSBusSuray.Visualizador.csproj  # Archivo del proyecto
        ├── App.xaml / App.xaml.cs           # Aplicación principal
        ├── MainWindow.xaml / .cs            # Ventana principal
        ├── appsettings.json                 # Configuración
        ├── Models/                          # Modelos de datos
        │   ├── CierreCaja.cs
        │   ├── Transaccion.cs
        │   ├── Tarifa.cs
        │   └── Configuracion.cs
        ├── ViewModels/                      # Lógica de presentación
        │   ├── BaseViewModel.cs
        │   ├── MainViewModel.cs
        │   ├── DashboardViewModel.cs
        │   ├── CierresViewModel.cs
        │   ├── EstadisticasViewModel.cs
        │   └── ConfiguracionViewModel.cs
        ├── Views/                           # Interfaces de usuario
        │   ├── DashboardView.xaml
        │   ├── CierresListView.xaml
        │   ├── EstadisticasView.xaml
        │   └── ConfiguracionView.xaml
        ├── Services/                        # Servicios de negocio
        │   ├── IDataService.cs
        │   ├── DatabaseService.cs
        │   └── ExportService.cs
        ├── Helpers/                         # Utilidades
        │   ├── RelayCommand.cs
        │   ├── DateTimeHelper.cs
        │   └── CurrencyHelper.cs
        ├── Config/                          # Configuración
        │   └── AppConfig.cs
        └── Resources/                       # Recursos
            ├── Styles/                      # Estilos XAML
            └── Images/                      # Imágenes y logos
```

## 🏗️ Arquitectura

El proyecto utiliza el patrón **MVVM (Model-View-ViewModel)**:

### Capas de la Aplicación

1. **Models**: Clases de datos que representan las entidades del sistema
   - `CierreCaja`: Representa un cierre de caja
   - `Transaccion`: Representa una venta individual
   - `Tarifa`: Representa un tipo de pasaje con su precio
   - `Configuracion`: Modelos de configuración de la app

2. **Views**: Interfaces de usuario en XAML
   - `DashboardView`: Vista del dashboard principal
   - `CierresListView`: Lista de cierres con filtros
   - `EstadisticasView`: Análisis y gráficos
   - `ConfiguracionView`: Configuración de la aplicación

3. **ViewModels**: Lógica de presentación y binding
   - `MainViewModel`: Navegación entre vistas
   - `DashboardViewModel`: Lógica del dashboard
   - `CierresViewModel`: Lógica de lista y filtros
   - `EstadisticasViewModel`: Lógica de estadísticas
   - `ConfiguracionViewModel`: Lógica de configuración

4. **Services**: Servicios de negocio
   - `DatabaseService`: Acceso a PostgreSQL con Npgsql
   - `ExportService`: Exportación a Excel y PDF

5. **Helpers**: Utilidades reutilizables
   - `RelayCommand`: Implementación de ICommand para MVVM
   - `DateTimeHelper`: Funciones de formateo de fechas
   - `CurrencyHelper`: Formateo de moneda chilena (CLP)

### Flujo de Datos

```
PostgreSQL (Remoto)
    ↓
DatabaseService (Npgsql)
    ↓
ViewModel (Lógica de negocio)
    ↓
View (XAML + Material Design)
    ↓
Usuario
```

## 🔍 Base de Datos

### Esquema PostgreSQL

#### Tabla: `cierres_caja`
```sql
CREATE TABLE cierres_caja (
    id SERIAL PRIMARY KEY,
    fecha_cierre TEXT,
    total_ingresos REAL,
    total_transacciones INTEGER,
    pdf_path TEXT,
    dispositivo_origen TEXT,
    sincronizado_en TIMESTAMP
);
```

#### Tabla: `transacciones`
```sql
CREATE TABLE transacciones (
    id SERIAL PRIMARY KEY,
    fecha TEXT,
    hora TEXT,
    nombre_pasaje TEXT,
    valor REAL,
    comprobante TEXT,
    cierre_id INTEGER REFERENCES cierres_caja(id),
    dispositivo_origen TEXT,
    sincronizado_en TIMESTAMP
);
```

#### Tabla: `tarifas`
```sql
CREATE TABLE tarifas (
    id SERIAL PRIMARY KEY,
    nombre TEXT UNIQUE,
    precio REAL,
    orden INTEGER,
    activo INTEGER,
    actualizado_en TIMESTAMP
);
```

#### Tabla: `tarifas_domingo`
```sql
CREATE TABLE tarifas_domingo (
    id SERIAL PRIMARY KEY,
    nombre TEXT UNIQUE,
    precio REAL,
    orden INTEGER,
    activo INTEGER,
    actualizado_en TIMESTAMP
);
```

### Conexión

La aplicación se conecta a un servidor PostgreSQL remoto:

- **Host**: api.danteaguerorodriguez.work
- **Puerto**: 5432
- **Base de datos**: posbus_suray
- **Conexión**: SSL/TLS Prefer

## 🎨 Diseño de Interfaz

### Paleta de Colores

- **Primary** (#0D47A1): Azul oscuro - confianza, profesional
- **Secondary** (#FF6F00): Naranja - energía, llamadas a acción
- **Success** (#4CAF50): Verde - éxito, confirmaciones
- **Warning** (#FFC107): Amarillo - advertencias
- **Error** (#F44336): Rojo - errores críticos
- **Background Light** (#FAFAFA): Fondo principal

### Tipografía

- **Títulos**: Roboto Bold 24px
- **Subtítulos**: Roboto SemiBold 16px
- **Cuerpo**: Segoe UI Regular 14px
- **Números grandes**: Roboto Medium 36px

### Componentes Material Design

- **Cards**: Contenedores con elevación y sombras
- **Buttons**: Botones Raised con ripple effect
- **DataGrid**: Tabla con estilos Material Design
- **DatePicker**: Selector de fechas estilizado
- **ProgressBar**: Indicadores de carga circulares

## 📦 Exportación

### Excel (ClosedXML)

**Formato de exportación de cierres:**

Hoja 1: **Resumen**
- Título y fecha de generación
- Estadísticas generales (total cierres, ingresos, transacciones)
- Tabla resumida de todos los cierres

Hoja 2: **Detalle**
- Lista completa con todas las columnas
- Formato con colores y bordes
- Totales al final

**Formato de exportación de cierre individual:**

Hoja 1: **Información del Cierre**
- Datos generales del cierre
- Total destacado en grande
- Desglose por tipo de pasaje con porcentajes

Hoja 2: **Transacciones**
- Lista completa de ventas
- Total al final

Hoja 3: **Desglose por Pasaje**
- Resumen por tipo de pasaje
- Cantidades, subtotales y porcentajes

### PDF (QuestPDF)

**Formato de exportación:**

- **Header**: Logo POSBUS Suray + Título del cierre
- **Sección 1**: Información general del cierre
- **Sección 2**: Desglose por tipo de pasaje (tabla)
- **Sección 3**: Transacciones (limitado a 50 para que quepa)
- **Footer**: Fecha de generación y número de página

## 🔐 Seguridad

### Encriptación de Contraseñas

Las contraseñas de base de datos se encriptan usando **AES-256**:

```csharp
// La contraseña se encripta antes de guardar en appsettings.json
// Se desencripta al cargar la configuración
// Clave de encriptación: almacenada en el código (32 bytes)
```

### Manejo de Errores

- Todas las operaciones de base de datos tienen try-catch
- Los errores se registran en logs detallados
- Mensajes amigables se muestran al usuario
- La aplicación no expone información sensible en errores

### Logging

Sistema de logging completo con **Serilog**:

```
logs/
├── app-20250428.log
├── app-20250427.log
└── ...
```

Formato de log:
```
2025-04-28 14:32:15.123 [INF] Conexión a base de datos establecida correctamente
2025-04-28 14:32:16.456 [DBG] Cargando cierres desde 21/04/2025 hasta 28/04/2025
2025-04-28 14:32:17.789 [ERR] Error al obtener cierres: Connection timeout
```

Niveles de log:
- **Debug**: Información detallada de desarrollo
- **Information**: Eventos importantes de la aplicación
- **Warning**: Situaciones anormales pero recuperables
- **Error**: Errores que no detienen la aplicación
- **Fatal**: Errores críticos que detienen la aplicación

## 🐛 Solución de Problemas

### No se puede conectar a la base de datos

**Problema**: Error de conexión al iniciar o en la sección de configuración.

**Soluciones:**
1. Verificar que la contraseña en `appsettings.json` sea correcta
2. Comprobar conectividad a internet
3. Verificar que el servidor PostgreSQL esté activo
4. Revisar los logs en `logs/app-YYYYMMDD.log` para más detalles
5. Probar la conexión desde la sección **Configuración**

### La aplicación no inicia

**Problema**: Ventana no aparece o se cierra inmediatamente.

**Soluciones:**
1. Verificar que .NET 8 Runtime esté instalado
2. Revisar el log más reciente en `logs/`
3. Ejecutar desde terminal para ver errores: `dotnet run`
4. Eliminar `appsettings.json` para regenerarlo con valores por defecto
5. Verificar permisos de escritura en la carpeta de la aplicación

### Los datos no se actualizan

**Problema**: Dashboard o lista de cierres muestran datos antiguos.

**Soluciones:**
1. Hacer clic en el botón **Actualizar**
2. Verificar que la conexión esté activa (indicador verde)
3. Comprobar la última sincronización en el Dashboard
4. Verificar que hay nuevos datos en la base de datos
5. Revisar logs para errores de consulta

### Error al exportar a Excel o PDF

**Problema**: Falla la exportación de datos.

**Soluciones:**
1. Verificar que la carpeta `exports/` exista y tenga permisos de escritura
2. Cerrar archivos Excel abiertos con el mismo nombre
3. Revisar logs para el error específico
4. Verificar espacio en disco disponible
5. Asegurar que no haya caracteres especiales en nombres de archivo

### Rendimiento lento

**Problema**: La aplicación responde lentamente.

**Soluciones:**
1. Reducir el rango de fechas en filtros
2. Limpiar la carpeta `exports/` de archivos antiguos
3. Reducir el intervalo de actualización automática
4. Verificar conexión a internet
5. Cerrar otras aplicaciones que consuman recursos

## 🔄 Actualización

Para actualizar a una nueva versión:

1. Hacer backup del archivo `appsettings.json`
2. Descargar la nueva versión
3. Extraer y reemplazar los archivos
4. Restaurar `appsettings.json` con la configuración guardada
5. Ejecutar la aplicación

Alternativamente, desde Git:

```bash
git pull origin main
dotnet restore
dotnet build -c Release
```

## 🤝 Contribución

Este es un proyecto interno de POSBUS Suray. Para reportar bugs o sugerir mejoras:

1. Crear un issue en el repositorio
2. Describir el problema o sugerencia detalladamente
3. Incluir screenshots si es aplicable
4. Especificar versión de la aplicación y Windows

## 📄 Licencia

Uso interno - POSBUS Suray © 2025

Este software es propiedad de POSBUS Suray y está destinado exclusivamente para uso interno. Prohibida su distribución, modificación o uso fuera de la organización sin autorización expresa.

## 📞 Contacto y Soporte

**Desarrollador**: Dante Agüero Rodríguez

**Soporte Técnico**:
- Email: soporte@posbus-suray.cl
- Teléfono: +56 9 XXXX XXXX

**Documentación Adicional**:
- [Manual de Usuario Completo](docs/manual-usuario.pdf)
- [Guía de Instalación](docs/guia-instalacion.pdf)
- [API PostgreSQL](docs/api-database.md)

---

**Versión**: 1.0.0
**Fecha de Lanzamiento**: Abril 2025
**Última Actualización**: 28/04/2025

---

## 🎯 Roadmap

### Versión 1.1 (Próximamente)
- [ ] Soporte para múltiples idiomas (español/inglés)
- [ ] Notificaciones push cuando hay nuevos cierres
- [ ] Comparativas de períodos con gráficos
- [ ] Exportación a CSV
- [ ] Filtros guardados (favoritos)

### Versión 1.2 (Futuro)
- [ ] Dashboard personalizable (widgets drag & drop)
- [ ] Reportes programados automáticos
- [ ] Integración con impresoras térmicas
- [ ] App móvil complementaria
- [ ] Sincronización offline

### Versión 2.0 (Futuro)
- [ ] Análisis predictivo con IA
- [ ] Alertas inteligentes
- [ ] Integración con sistemas de contabilidad
- [ ] API REST para integraciones
- [ ] Multi-tenant para múltiples empresas

---

Desarrollado con ❤️ para POSBUS Suray
