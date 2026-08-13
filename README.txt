Prueba Técnica - CRUD de Contactos (ManueloApp)

Aplicación web desarrollada en ASP.NET Core (Razor Pages) con Entity Framework Core y SQLite, que permite gestionar un catálogo de contactos (crear, listar, editar y eliminar), con cálculo automático de edad y sistema de autenticación mediante ASP.NET Identity.

Tecnologías utilizadas.

ASP.NET Core (Razor Pages)
Entity Framework Core
SQLite
ASP.NET Identity (autenticación)
Bootstrap (estilos)

Funcionalidades.
Login administrativo
Listado de contactos
Registro de nuevos contactos
Edición de contactos existentes
Eliminación de contactos
Cálculo automático de la edad a partir de la fecha de nacimiento (no se almacena en la base de datos, se calcula en tiempo real)

Cómo ejecutar el proyecto.
Clonar el repositorio
Restaurar los paquetes NuGet:
   dotnet restore
Aplicar las migraciones para crear la base de datos:
   dotnet ef database update
Ejecutar la aplicación:
   dotnet run
Abrir la URL que indique la terminal (por ejemplo, https://localhost:5132)

Credenciales de acceso (usuario administrador)

Correo: admin@manueloapp.com

Contraseña: Admin123!

Nota: estas credenciales están configuradas directamente en el código (Program.cs) únicamente con fines de esta prueba técnica. En un entorno de producción, este tipo de credenciales debe manejarse mediante variables de entorno o un gestor de secretos, nunca escritas directamente en el código fuente.

PD: Esta fue mi primera vez trabajando con C#, ASP.NET Core, Razor Pages, Entity Framework Core e Identity. Vengo de un stack principalmente basado en Node.js y Python/FastAPI, así que este proyecto representó un reto elevado: desde configurar el entorno de desarrollo, entender la sintaxis y las convenciones propias de C#, hasta comprender cómo se estructura una aplicación completa en ASP.NET Core.

Decisiones tomadas durante el desarrollo

Apoyo durante el desarrollo: al ser mi primera vez con C#, ASP.NET Core, Razor Pages, Entity Framework Core e Identity, utilicé asistencia de IA (Claude) como apoyo de aprendizaje, principalmente para entender la sintaxis y convenciones del lenguaje/framework, diagnosticar errores de compilación y de entorno (instalación del SDK, configuración de PATH, Git), y para tomar decisiones informadas sobre la estructura del proyecto. Cada línea de código fue escrita, revisada y entendida por mí antes de integrarla.

ContactoId (cédula) como clave primaria en formato texto: se optó por usar la cédula directamente como string, en vez de un Id numérico autoincremental separado, ya que es el identificador natural y único de cada contacto en el enunciado. Se usó string en vez de int para preservar ceros a la izquierda y evitar asumir un formato numérico fijo. El nombre ContactoId sigue la convención de Entity Framework Core (NombreClase + Id), permitiendo que la detecte automáticamente como clave primaria sin configuración adicional.

Edad como propiedad calculada, no almacenada: en vez de guardar la edad como un campo en la base de datos (que quedaría desactualizado con el tiempo), se implementó como una propiedad de solo lectura (=>) que se calcula a partir de FechaNacimiento en cada acceso, evitando datos duplicados o inconsistentes.

Propiedades required en el modelo Contacto: los campos de texto (Nombre, Apellido, ContactoId, Telefono, Direccion) se marcaron como required para que el compilador exija explícitamente que tengan un valor antes de crear una instancia, evitando registros con datos nulos por descuido.

Operación distinta por página del CRUD: Crear usa Add(), Editar usa Update() y Eliminar usa Remove() sobre el DbContext, reflejando la intención real de cada operación en vez de reutilizar una sola lógica genérica — esto evitó un bug real durante el desarrollo, donde Editar usaba Add() por error y hubiera intentado insertar un registro duplicado en vez de actualizar el existente.

Eliminar como confirmación + POST, no como link directo: la página de eliminar muestra primero los datos en modo solo lectura y solo borra al enviar un formulario por POST, en vez de un simple link GET. Esto evita que un clic accidental, un rastreador o un enlace precargado disparen un borrado sin confirmación explícita del usuario.

AddIdentity en vez de AddDefaultIdentity: inicialmente se usó AddDefaultIdentity, pero trae consigo páginas de UI propias de Identity que entraban en conflicto con las páginas de Login/Logout personalizadas del proyecto (error por falta de _LoginPartial). Se cambió a AddIdentity + ConfigureApplicationCookie para registrar el sistema de autenticación sin imponer su interfaz por defecto, y redirigir explícitamente a las páginas propias del proyecto.

Usuario administrador mediante seed en Program.cs: como no hay registro público de usuarios (es un panel administrativo, no una aplicación de acceso abierto), se optó por crear el usuario admin automáticamente al iniciar la aplicación (si no existe ya), en vez de requerir un paso manual de configuración adicional para poder probar el sistema.

Bootstrap para el diseño visual: se aprovechó que la plantilla base de ASP.NET Core ya incluye Bootstrap, aplicando sus clases a tablas, formularios y botones para lograr una interfaz limpia y usable sin necesidad de escribir CSS personalizado desde cero.

Limitaciones conocidas
No se implementó gestión de roles (solo existe el concepto de "usuario autenticado", no distintos niveles de permiso).
No hay validación de formato específico para cédula, teléfono, ni manejo de duplicados más allá de la restricción de clave primaria.
El diseño visual usa Bootstrap de forma directa, sin una identidad visual personalizada, priorizando funcionalidad sobre estética dado el tiempo disponible para la prueba.