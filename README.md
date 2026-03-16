ClinicEx 2024 🏥

ClinicEx es un sistema de escritorio diseñado para la gestión integral de consultorios médicos. Permite el control de expedientes de pacientes, registro de consultas detalladas con signos vitales y la generación automática de recetas e informes en formato PDF.
🚀 Características principales

    Gestión de Pacientes: Registro, búsqueda y actualización de datos demográficos.

    Control de Consultas: Registro de signos vitales (presión, temperatura, IMC automático) y nota médica.

    Manejo de Estudios: Módulo para cargar y visualizar imágenes de estudios médicos (rayos X, análisis).

    Exportación de Datos: Generación de reportes clínicos profesionales mediante la integración con Excel y PDF.

🛠️ Stack Tecnológico

    Lenguaje: C#.

    Entorno: .NET Framework con Windows Forms.

    Base de Datos: MySQL / MariaDB.

    Herramientas: Interoperabilidad con Microsoft Excel para reportes.

📂 Estructura del Proyecto

Organizado bajo una arquitectura limpia para facilitar el mantenimiento:

    /Database: Scripts SQL para la creación de la base de datos y tablas.

    /Forms: Interfaz de usuario (Formularios de registro, búsqueda y visualización).

    /Clases: Lógica de negocio y gestión de la conexión a datos.

    /Resources: Activos visuales y plantillas para reportes.

⚙️ Instalación y Configuración

    Base de Datos: Ejecuta el archivo ClinicEx_base.sql ubicado en la carpeta /Database para montar la estructura.

    Conexión: Configura las credenciales de tu servidor local en la clase Conexion.cs.

    Dependencias: Asegúrate de tener instalado el conector de MySQL para .NET y Microsoft Excel para la función de impresión.

🛡️ Notas de Seguridad

Como este proyecto maneja datos sensibles de salud (PHL), se implementaron las siguientes prácticas:

    Separación de responsabilidades: La lógica de acceso a datos está aislada de la interfaz.

    Validación de entradas: Los formularios cuentan con validación de tipos de datos para prevenir errores de desbordamiento o datos nulos.