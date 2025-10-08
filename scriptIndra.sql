USE [master]
GO
/****** Object:  Database [PruebaTecnica]    Script Date: 07/10/2025 07:22:53 p.m. ******/
CREATE DATABASE [PruebaTecnica]
 CONTAINMENT = NONE
 ON  PRIMARY 
( NAME = N'PruebaTecnica', FILENAME = N'C:\Program Files\Microsoft SQL Server\MSSQL14.MSSQLSERVER\MSSQL\DATA\PruebaTecnica.mdf' , SIZE = 8192KB , MAXSIZE = UNLIMITED, FILEGROWTH = 65536KB )
 LOG ON 
( NAME = N'PruebaTecnica_log', FILENAME = N'C:\Program Files\Microsoft SQL Server\MSSQL14.MSSQLSERVER\MSSQL\DATA\PruebaTecnica_log.ldf' , SIZE = 8192KB , MAXSIZE = 2048GB , FILEGROWTH = 65536KB )
GO
ALTER DATABASE [PruebaTecnica] SET COMPATIBILITY_LEVEL = 140
GO
IF (1 = FULLTEXTSERVICEPROPERTY('IsFullTextInstalled'))
begin
EXEC [PruebaTecnica].[dbo].[sp_fulltext_database] @action = 'enable'
end
GO
ALTER DATABASE [PruebaTecnica] SET ANSI_NULL_DEFAULT OFF 
GO
ALTER DATABASE [PruebaTecnica] SET ANSI_NULLS OFF 
GO
ALTER DATABASE [PruebaTecnica] SET ANSI_PADDING OFF 
GO
ALTER DATABASE [PruebaTecnica] SET ANSI_WARNINGS OFF 
GO
ALTER DATABASE [PruebaTecnica] SET ARITHABORT OFF 
GO
ALTER DATABASE [PruebaTecnica] SET AUTO_CLOSE OFF 
GO
ALTER DATABASE [PruebaTecnica] SET AUTO_SHRINK OFF 
GO
ALTER DATABASE [PruebaTecnica] SET AUTO_UPDATE_STATISTICS ON 
GO
ALTER DATABASE [PruebaTecnica] SET CURSOR_CLOSE_ON_COMMIT OFF 
GO
ALTER DATABASE [PruebaTecnica] SET CURSOR_DEFAULT  GLOBAL 
GO
ALTER DATABASE [PruebaTecnica] SET CONCAT_NULL_YIELDS_NULL OFF 
GO
ALTER DATABASE [PruebaTecnica] SET NUMERIC_ROUNDABORT OFF 
GO
ALTER DATABASE [PruebaTecnica] SET QUOTED_IDENTIFIER OFF 
GO
ALTER DATABASE [PruebaTecnica] SET RECURSIVE_TRIGGERS OFF 
GO
ALTER DATABASE [PruebaTecnica] SET  DISABLE_BROKER 
GO
ALTER DATABASE [PruebaTecnica] SET AUTO_UPDATE_STATISTICS_ASYNC OFF 
GO
ALTER DATABASE [PruebaTecnica] SET DATE_CORRELATION_OPTIMIZATION OFF 
GO
ALTER DATABASE [PruebaTecnica] SET TRUSTWORTHY OFF 
GO
ALTER DATABASE [PruebaTecnica] SET ALLOW_SNAPSHOT_ISOLATION OFF 
GO
ALTER DATABASE [PruebaTecnica] SET PARAMETERIZATION SIMPLE 
GO
ALTER DATABASE [PruebaTecnica] SET READ_COMMITTED_SNAPSHOT OFF 
GO
ALTER DATABASE [PruebaTecnica] SET HONOR_BROKER_PRIORITY OFF 
GO
ALTER DATABASE [PruebaTecnica] SET RECOVERY FULL 
GO
ALTER DATABASE [PruebaTecnica] SET  MULTI_USER 
GO
ALTER DATABASE [PruebaTecnica] SET PAGE_VERIFY CHECKSUM  
GO
ALTER DATABASE [PruebaTecnica] SET DB_CHAINING OFF 
GO
ALTER DATABASE [PruebaTecnica] SET FILESTREAM( NON_TRANSACTED_ACCESS = OFF ) 
GO
ALTER DATABASE [PruebaTecnica] SET TARGET_RECOVERY_TIME = 60 SECONDS 
GO
ALTER DATABASE [PruebaTecnica] SET DELAYED_DURABILITY = DISABLED 
GO
EXEC sys.sp_db_vardecimal_storage_format N'PruebaTecnica', N'ON'
GO
ALTER DATABASE [PruebaTecnica] SET QUERY_STORE = OFF
GO
USE [PruebaTecnica]
GO
/****** Object:  Table [dbo].[Calificaciones]    Script Date: 07/10/2025 07:22:54 p.m. ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Calificaciones](
	[CalificacionId] [int] IDENTITY(1,1) NOT NULL,
	[EstudianteId] [int] NOT NULL,
	[Materia] [nvarchar](100) NOT NULL,
	[Periodo] [int] NOT NULL,
	[Nota] [decimal](4, 2) NOT NULL,
 CONSTRAINT [PK_Calificaciones] PRIMARY KEY CLUSTERED 
(
	[EstudianteId] ASC,
	[Materia] ASC,
	[Periodo] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Estudiante]    Script Date: 07/10/2025 07:22:54 p.m. ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Estudiante](
	[EstudianteId] [int] IDENTITY(1,1) NOT NULL,
	[Nombres] [nvarchar](100) NOT NULL,
	[Apellidos] [nvarchar](100) NOT NULL,
	[Edad] [int] NULL,
	[Sexo] [char](1) NULL,
	[Curso] [nvarchar](50) NULL,
PRIMARY KEY CLUSTERED 
(
	[EstudianteId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
SET IDENTITY_INSERT [dbo].[Calificaciones] ON 
GO
INSERT [dbo].[Calificaciones] ([CalificacionId], [EstudianteId], [Materia], [Periodo], [Nota]) VALUES (8, 4, N'Matemáticas', 1, CAST(9.80 AS Decimal(4, 2)))
GO
INSERT [dbo].[Calificaciones] ([CalificacionId], [EstudianteId], [Materia], [Periodo], [Nota]) VALUES (12, 4, N'Matemáticas', 2, CAST(10.00 AS Decimal(4, 2)))
GO
INSERT [dbo].[Calificaciones] ([CalificacionId], [EstudianteId], [Materia], [Periodo], [Nota]) VALUES (13, 4, N'Matemáticas', 3, CAST(10.00 AS Decimal(4, 2)))
GO
INSERT [dbo].[Calificaciones] ([CalificacionId], [EstudianteId], [Materia], [Periodo], [Nota]) VALUES (14, 4, N'Matemáticas', 4, CAST(10.00 AS Decimal(4, 2)))
GO
INSERT [dbo].[Calificaciones] ([CalificacionId], [EstudianteId], [Materia], [Periodo], [Nota]) VALUES (15, 4, N'Quimica', 1, CAST(10.00 AS Decimal(4, 2)))
GO
SET IDENTITY_INSERT [dbo].[Calificaciones] OFF
GO
SET IDENTITY_INSERT [dbo].[Estudiante] ON 
GO
INSERT [dbo].[Estudiante] ([EstudianteId], [Nombres], [Apellidos], [Edad], [Sexo], [Curso]) VALUES (4, N'Andres Eduardo', N'Chavez Guardo', 25, N'M', N'11B')
GO
INSERT [dbo].[Estudiante] ([EstudianteId], [Nombres], [Apellidos], [Edad], [Sexo], [Curso]) VALUES (5, N'Prueba', N'Prueba', 20, N'M', N'11B')
GO
INSERT [dbo].[Estudiante] ([EstudianteId], [Nombres], [Apellidos], [Edad], [Sexo], [Curso]) VALUES (6, N'Prueba 2', N'Prueba 2', 22, N'M', N'11B')
GO
INSERT [dbo].[Estudiante] ([EstudianteId], [Nombres], [Apellidos], [Edad], [Sexo], [Curso]) VALUES (7, N'Prueba 3', N'Prueba 3', 24, N'M', N'11B')
GO
INSERT [dbo].[Estudiante] ([EstudianteId], [Nombres], [Apellidos], [Edad], [Sexo], [Curso]) VALUES (8, N'Prueba 4', N'Prueba 4', 26, N'M', N'11B')
GO
SET IDENTITY_INSERT [dbo].[Estudiante] OFF
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [UQ_Estudiante]    Script Date: 07/10/2025 07:22:54 p.m. ******/
ALTER TABLE [dbo].[Estudiante] ADD  CONSTRAINT [UQ_Estudiante] UNIQUE NONCLUSTERED 
(
	[Nombres] ASC,
	[Apellidos] ASC,
	[Curso] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
ALTER TABLE [dbo].[Calificaciones]  WITH CHECK ADD  CONSTRAINT [FK_Calificaciones_Estudiante] FOREIGN KEY([EstudianteId])
REFERENCES [dbo].[Estudiante] ([EstudianteId])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[Calificaciones] CHECK CONSTRAINT [FK_Calificaciones_Estudiante]
GO
/****** Object:  StoredProcedure [dbo].[sp_DeleteCalificacion]    Script Date: 07/10/2025 07:22:54 p.m. ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[sp_DeleteCalificacion]
    @CalificacionId INT
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        DELETE FROM Calificaciones WHERE CalificacionId = @CalificacionId;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO
/****** Object:  StoredProcedure [dbo].[sp_DeleteEstudiante]    Script Date: 07/10/2025 07:22:54 p.m. ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[sp_DeleteEstudiante]
    @EstudianteId INT
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        DELETE FROM Estudiante WHERE EstudianteId = @EstudianteId;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO
/****** Object:  StoredProcedure [dbo].[sp_InsertCalificacion]    Script Date: 07/10/2025 07:22:54 p.m. ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[sp_InsertCalificacion]
    @EstudianteId INT,
    @Materia NVARCHAR(100),
    @Periodo NVARCHAR(50),
    @Nota DECIMAL(4,2)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        INSERT INTO Calificaciones (EstudianteId, Materia, Periodo, Nota)
        VALUES (@EstudianteId, @Materia, @Periodo, @Nota);
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO
/****** Object:  StoredProcedure [dbo].[sp_InsertEstudiante]    Script Date: 07/10/2025 07:22:54 p.m. ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[sp_InsertEstudiante]
    @Nombres NVARCHAR(100),
    @Apellidos NVARCHAR(100),
    @Edad INT = NULL,
    @Sexo CHAR(1) = NULL,
    @Curso NVARCHAR(50) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        INSERT INTO Estudiante (Nombres, Apellidos, Edad, Sexo, Curso)
        VALUES (@Nombres, @Apellidos, @Edad, @Sexo, @Curso);
    END TRY
    BEGIN CATCH
        -- Manejo de errores: lanzar el error
        THROW;
    END CATCH
END
GO
/****** Object:  StoredProcedure [dbo].[sp_SelectCalificaciones]    Script Date: 07/10/2025 07:22:54 p.m. ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[sp_SelectCalificaciones]
AS
BEGIN
    SET NOCOUNT ON;
    SELECT * FROM Calificaciones;
END
GO
/****** Object:  StoredProcedure [dbo].[sp_SelectEstudiantes]    Script Date: 07/10/2025 07:22:54 p.m. ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[sp_SelectEstudiantes]
AS
BEGIN
    SET NOCOUNT ON;
    SELECT * FROM Estudiante;
END
GO
/****** Object:  StoredProcedure [dbo].[sp_SelectEstudiantesConNotaMayorIgual5]    Script Date: 07/10/2025 07:22:54 p.m. ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[sp_SelectEstudiantesConNotaMayorIgual5]
AS
BEGIN
    SET NOCOUNT ON;
    SELECT E.*, C.Materia, C.Periodo, C.Nota
    FROM Estudiante E
    INNER JOIN Calificaciones C ON E.EstudianteId = C.EstudianteId
    WHERE C.Nota >= 5;
END
GO
/****** Object:  StoredProcedure [dbo].[sp_UpdateCalificacion]    Script Date: 07/10/2025 07:22:54 p.m. ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[sp_UpdateCalificacion]
    @CalificacionId INT,
    @EstudianteId INT,
    @Materia NVARCHAR(100),
    @Periodo NVARCHAR(50),
    @Nota DECIMAL(4,2)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        UPDATE Calificaciones
        SET EstudianteId = @EstudianteId,
            Materia = @Materia,
            Periodo = @Periodo,
            Nota = @Nota
        WHERE CalificacionId = @CalificacionId;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO
/****** Object:  StoredProcedure [dbo].[sp_UpdateEstudiante]    Script Date: 07/10/2025 07:22:54 p.m. ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[sp_UpdateEstudiante]
    @EstudianteId INT,
    @Nombres NVARCHAR(100),
    @Apellidos NVARCHAR(100),
    @Edad INT = NULL,
    @Sexo CHAR(1) = NULL,
    @Curso NVARCHAR(50) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        UPDATE Estudiante
        SET Nombres = @Nombres,
            Apellidos = @Apellidos,
            Edad = @Edad,
            Sexo = @Sexo,
            Curso = @Curso
        WHERE EstudianteId = @EstudianteId;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO
USE [master]
GO
ALTER DATABASE [PruebaTecnica] SET  READ_WRITE 
GO
