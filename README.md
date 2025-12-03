# EmployeeApp

Resumen
-------
EmployeeApp es una aplicación web ASP.NET Web Forms para gestionar empleados.
Permite listar, editar y asignar departamentos a empleados. Cada empleado tiene:
- `Id` (int)
- `FirstName` (string)
- `LastName` (string)
- `Salary` (decimal)
- `DateOfJoining` (DateTime)
- `Department` (relación opcional)

Características principales
- CRUD básico para empleados (listado, edición, etc.).
- Selección de departamento desde un DropDownList.
- Formatos: salario y fecha mostrados con formato legible.
- Acceso a datos mediante Entity Framework 6 (SQL Server).

Tecnologías
- .NET Framework 4.8.1
- ASP.NET Web Forms
- Entity Framework 6
- SQL Server (o LocalDB)
- Visual Studio (recomendado)

Archivos importantes
- `EmployeeApp/EmployeeApp.csproj` — proyecto principal.
- `EmployeeApp/Web.config` — configuración de la aplicación (connectionStrings).
- `EmployeeApp/connectionStrings.config.example` — plantilla para la cadena de conexión (usar localmente y copiar a `connectionStrings.config`).
- `.gitignore` — ya configurado para ignorar `connectionStrings.config`.

Requisitos
- Windows con Visual Studio (2019/2022) y .NET Framework 4.8.1.
- SQL Server o SQL Server Express accesible.

Cómo ejecutar después de clonar o descargar
-----------------------------------------
1. Clonar el repositorio:

   git clone <URL_DEL_REPOSITORIO>
   cd EmployeeApp/EmployeeApp

2. Configurar la cadena de conexión (importante):

   Opción A (recomendada): usar archivo externo ignorado por Git
   - Copia `connectionStrings.config.example` a `connectionStrings.config`:
     - Windows: copia el archivo en el mismo directorio que `Web.config` (p.ej. `EmployeeApp/connectionStrings.config`).
   - Edita `EmployeeApp/connectionStrings.config` y actualiza `DefaultConnection` con tu servidor y credenciales.
   - `connectionStrings.config` ya está en `.gitignore` para evitar subir credenciales.

   Opción B (directo en Web.config)
   - Edita `EmployeeApp/Web.config` y actualiza la sección `<connectionStrings>`.

3. Abrir el proyecto en Visual Studio

   - Abre la solución o el archivo `EmployeeApp/EmployeeApp.csproj`.
   - Restaurar paquetes NuGet si es necesario (clic derecho en la solución -> "Restore NuGet Packages").

4. Preparar la base de datos

   - Verifica que la base de datos indicada en la cadena de conexión exista.
   - Si usas Migrations de EF (Entity Framework 6) en este proyecto, aplica las migraciones desde el Package Manager Console:

     - Tools -> NuGet Package Manager -> Package Manager Console
     - Selecciona el proyecto `EmployeeApp` como proyecto predeterminado
     - Ejecuta: `Update-Database`

   - Si no hay migraciones, crea las tablas manualmente o permite que EF las genere según la configuración del proyecto.

5. Construir y ejecutar

   - Build -> Build Solution (Ctrl+Shift+B).
   - Ejecutar con IIS Express (F5) o sin depuración (Ctrl+F5).
   - La URL local aparece en la salida de Visual Studio; entra y navega a las páginas de empleados.
