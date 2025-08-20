# 📌 RegistroUsuarios

Aplicación de escritorio en **C# (.NET 9, Windows Forms)** para la **gestión de usuarios y sus pagos**, con soporte para importación de datos desde Excel y generación de informes en PDF.

---

## 🚀 Características principales
- Registro de usuarios con datos personales:
  - Nombre, Teléfono, Correo, DNI/NIE, Fecha de nacimiento y Edad.  
  - Asignación automática de **NúmeroRegistro** (único, como un DNI interno).  
- Validaciones:
  - Emails y DNI/NIE válidos.  
  - Control de duplicados.  
- Gestión de pagos:
  - Alta, edición y listado de abonos de cada usuario.  
  - Cálculo automático de totales y cuotas.  
- Importación desde **Excel**:
  - Permite cargar usuarios en lote.  
  - Genera un archivo automático con los registros rechazados (DNI/email inválidos o duplicados).  
- Exportación a **PDF**:
  - Listados de usuarios y reportes personalizados usando **QuestPDF**.  
- Interfaz simple e intuitiva con **Windows Forms**.

---

## 🏗️ Estructura del proyecto
- **FrmInicio**  
  Pantalla principal con acceso a los diferentes formularios.  

- **FrmRegistroUsuarios**  
  Alta y edición de usuarios, con validaciones.  

- **FrmListadoUsuarios**  
  Listado completo, búsqueda, edición, eliminación e importación desde Excel.  

- **FrmPagosUsuario**  
  Gestión de pagos individuales (abonos, cuotas).  

- **FrmAbonos**  
  Control de abonos con validación de importes y rangos.  

---

## 📦 Dependencias
El proyecto utiliza los siguientes paquetes NuGet:

- [Dapper](https://github.com/DapperLib/Dapper) → ORM ligero para acceso a datos.  
- [Microsoft.Data.Sqlite](https://learn.microsoft.com/en-us/dotnet/standard/data/sqlite/) → Base de datos SQLite integrada.  
- [QuestPDF](https://www.questpdf.com/) → Generación de reportes en PDF.  

---

## ⚙️ Requisitos
- **.NET 9 SDK**  
- Windows 10/11  
- Visual Studio 2022 o Rider  

---

## ▶️ Ejecución
1. Clonar el repositorio.  
2. Restaurar paquetes NuGet:  
   ```bash
   dotnet restore
   ```
3. Compilar y ejecutar:  
   ```bash
   dotnet run
   ```
4. La aplicación abrirá el formulario principal **FrmInicio**.

---

## 📊 Base de datos
- Motor: **SQLite** (archivo local `.db`).  
- Tablas principales:  
  - **Usuarios**  
  - **Pagos**  

---

## 📝 Pendientes / Mejoras
- Agregar autenticación de usuarios.  
- Implementar exportación a **Excel** de listados.  
- Configuración de copias de seguridad automáticas.  
- Mejora de validaciones (NIE).  
