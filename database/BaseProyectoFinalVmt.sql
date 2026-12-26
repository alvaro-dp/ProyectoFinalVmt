-- Nombre del script BaseProyectoFinalVmt.sql
-- Creamos la  base para el proyecto fabrica de Sofware
CREATE DATABASE BaseFabricaVmt;
GO
USE BaseFabricaVmt;
GO

--Roles del sistema (Administrador, TH, Evalualdor, Colaborador)
CREATE TABLE Roles(
	rol_id INT IDENTITY(1,1) PRIMARY KEY,
	nombre_rol VARCHAR(50) NOT NULL UNIQUE,
	descripcion VARCHAR(200) NULL,
	fecha_creacion DATETIME2 NOT NULL DEFAULT GETDATE()
);
GO

--Tabla deUsuarios y Autenticacion
CREATE TABLE Usuarios (
    usuario_id INT IDENTITY(1,1) PRIMARY KEY,
    email VARCHAR(150) NOT NULL UNIQUE,
    password_hash VARCHAR(255) NOT NULL, -- Almacena el hash seguro de la contraseña
    rol_id INT NOT NULL,
    estado BIT NOT NULL DEFAULT 1, -- 1: Activo, 0: Inactivo
    token_recuperacion VARCHAR(100) NULL,
    fecha_expiracion_token DATETIME2 NULL,
    fecha_creacion DATETIME2 NOT NULL DEFAULT GETDATE(),

    CONSTRAINT FK_Usuario_Rol FOREIGN KEY (rol_id)
        REFERENCES Roles(rol_id)
        ON UPDATE CASCADE
        ON DELETE NO ACTION
);
GO

-- tablas maestras
-- Áreas Organizacionales (Desarrollo, DevOps, Data, etc.)
CREATE TABLE AreasOrganizacionales (
    area_id INT IDENTITY(1,1) PRIMARY KEY,
    nombre_area VARCHAR(100) NOT NULL UNIQUE,
    descripcion VARCHAR(255) NULL
);

-- lientes Corporativos (Bancos, Telcos, Retail)
CREATE TABLE Clientes (
    cliente_id INT IDENTITY(1,1) PRIMARY KEY,
    nombre_empresa VARCHAR(150) NOT NULL,
    industria VARCHAR(100) NULL, -- Ej: Banca, Seguros, Telecomunicaciones
    ruc VARCHAR(20) NOT NULL UNIQUE,
    correo_contacto VARCHAR(150) NULL,
    tarifa_promedio_hora DECIMAL(10,2) NOT NULL DEFAULT 0.00,
    estado BIT NOT NULL DEFAULT 1,
    fecha_registro DATETIME2 NOT NULL DEFAULT GETDATE()
);

--Tabla colaboradores
CREATE TABLE Colaboradores (
    colaborador_id INT IDENTITY(1,1) PRIMARY KEY,
    usuario_id INT NULL, -- Opcional, vincula el acceso al sistema
    area_id INT NOT NULL,
    cedula VARCHAR(20) NOT NULL UNIQUE,
    nombres VARCHAR(100) NOT NULL,
    apellidos VARCHAR(100) NOT NULL,
    email VARCHAR(150) NOT NULL UNIQUE,
    telefono VARCHAR(20) NULL,
    cargo_actual VARCHAR(100) NULL, -- Ej: Senior .NET Developer
    nivel VARCHAR(50) NULL, -- Junior, Mid, Senior, Lead
    estado VARCHAR(50) NOT NULL DEFAULT 'En Banca', -- 'En Banca', 'Asignado'
    calificacion_promedio DECIMAL(5,2) NOT NULL DEFAULT 0.00,
    cv_url VARCHAR(500) NULL,
    cedula_url VARCHAR(500) NULL,
    tipo_contrato VARCHAR(50) NULL,
    fecha_ingreso DATE NOT NULL DEFAULT GETDATE(),

    CONSTRAINT FK_Colaborador_Usuario FOREIGN KEY (usuario_id)
        REFERENCES Usuarios(usuario_id) ON DELETE SET NULL,
    CONSTRAINT FK_Colaborador_Area FOREIGN KEY (area_id)
        REFERENCES AreasOrganizacionales(area_id)
);

--Tablas Transacionales
-- asignaciones de Colaboradores a clientes
CREATE TABLE Asignaciones (
    asignacion_id INT IDENTITY(1,1) PRIMARY KEY,
    colaborador_id INT NOT NULL,
    cliente_id INT NOT NULL,
    sow_codigo VARCHAR(50) NOT NULL, -- Código del contrato
    rol_en_proyecto VARCHAR(100) NOT NULL,
    tarifa_hora DECIMAL(10,2) NOT NULL,
    fecha_inicio DATE NOT NULL,
    fecha_fin DATE NOT NULL, -- calcular contratos próximos a vencer
    estado_asignacion VARCHAR(50) NOT NULL DEFAULT 'Activa',
    observaciones VARCHAR(MAX) NULL,

    CONSTRAINT FK_Asignacion_Colaborador FOREIGN KEY (colaborador_id)
        REFERENCES Colaboradores(colaborador_id),
    CONSTRAINT FK_Asignacion_Cliente FOREIGN KEY (cliente_id)
        REFERENCES Clientes(cliente_id)
);

-- Catalogo de tecnologias y skills.
--Tabla Tecnolgias maestra
CREATE TABLE Tecnologias (
    tecnologia_id INT IDENTITY(1,1) PRIMARY KEY,
    nombre_tecnologia VARCHAR(100) NOT NULL UNIQUE,
    categoria VARCHAR(50) NULL, -- Backend, Frontend, Cloud, Data
    descripcion VARCHAR(255) NULL
);

-- ColaboradorTecnologias conjunto de Habilidades
CREATE TABLE ColaboradorTecnologias (
    colaborador_id INT NOT NULL,
    tecnologia_id INT NOT NULL,
    nivel_dominio VARCHAR(50) NULL, -- Básico, Intermedio, Avanzado, Experto
    certificado BIT NOT NULL DEFAULT 0, -- Si posee certificación validada

    PRIMARY KEY (colaborador_id, tecnologia_id),

    CONSTRAINT FK_ColabTech_Colaborador FOREIGN KEY (colaborador_id)
        REFERENCES Colaboradores(colaborador_id) ON DELETE CASCADE,
    CONSTRAINT FK_ColabTech_Tecnologia FOREIGN KEY (tecnologia_id)
        REFERENCES Tecnologias(tecnologia_id) ON DELETE CASCADE
);
GO

--Evaluaciones y Cuestionarios
-- Tabla Evaluaciones Técnicas
CREATE TABLE Evaluaciones (
    evaluacion_id INT IDENTITY(1,1) PRIMARY KEY,
    colaborador_id INT NOT NULL,
    evaluador_nombre VARCHAR(150) NOT NULL,
    titulo_evaluacion VARCHAR(150) NOT NULL, -- Ej: Evaluación Técnica Tech Lead .NET
    puntuacion_total DECIMAL(5,2) NOT NULL, -- Sobre 100 puntos
    estado_evaluacion VARCHAR(50) NOT NULL DEFAULT 'Completada', -- 'Aprobada', 'Reprobada'
    fecha_evaluacion DATE NOT NULL DEFAULT GETDATE(),
    observaciones VARCHAR(MAX) NULL,

    CONSTRAINT FK_Evaluacion_Colaborador FOREIGN KEY (colaborador_id)
        REFERENCES Colaboradores(colaborador_id)
);
GO

-- 10. Tabla Preguntas y Opciones de la Evaluación
CREATE TABLE EvaluacionPreguntas (
    pregunta_id INT IDENTITY(1,1) PRIMARY KEY,
    evaluacion_id INT NOT NULL,
    enunciado_pregunta VARCHAR(MAX) NOT NULL,
    opcion_a VARCHAR(255) NOT NULL,
    opcion_b VARCHAR(255) NOT NULL,
    opcion_c VARCHAR(255) NOT NULL,
    opcion_d VARCHAR(255) NOT NULL,
    respuesta_correcta CHAR(1) NOT NULL, -- 'A', 'B', 'C' o 'D'
    puntaje_asignado INT NOT NULL DEFAULT 10,

    CONSTRAINT FK_Pregunta_Evaluacion FOREIGN KEY (evaluacion_id)
        REFERENCES Evaluaciones(evaluacion_id) ON DELETE CASCADE
);
GO

-- Tabla Transaccional: Planes de Carrera
CREATE TABLE PlanesCarrera (
    plan_id INT IDENTITY(1,1) PRIMARY KEY,
    colaborador_id INT NOT NULL,
    progreso_porcentaje INT NOT NULL DEFAULT 0, -- Porcentaje de avance (0 a 100%)
    proxima_certificacion VARCHAR(255) NULL,
    estado_plan VARCHAR(50) NOT NULL DEFAULT 'En Progreso',

    CONSTRAINT FK_Plan_Colaborador FOREIGN KEY (colaborador_id)
        REFERENCES Colaboradores(colaborador_id) ON DELETE CASCADE
);
GO

-- índices para mejorar el rendimiento de consultas
CREATE NONCLUSTERED INDEX IX_Colaboradores_Estado ON Colaboradores(estado);
CREATE NONCLUSTERED INDEX IX_Asignaciones_FechasFin ON Asignaciones(fecha_fin);
CREATE NONCLUSTERED INDEX IX_Usuarios_Email ON Usuarios(email);
GO