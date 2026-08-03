/* CREAR BASE DE DATOS */

CREATE DATABASE EmpresaUNI;
GO

USE EmpresaUNI;
GO

/* TABLA PUESTOS */

CREATE TABLE Puestos
(
    noPuesto INT IDENTITY(1,1) PRIMARY KEY,
    puesto VARCHAR(50) NOT NULL,
    descripcion VARCHAR(150) NOT NULL
);
GO

/* TABLA CENTRO */

CREATE TABLE CentroTrabajo
(
    noCentro INT IDENTITY(1,1) PRIMARY KEY,
    nombreCentro VARCHAR(60) NOT NULL,
    ciudad VARCHAR(50) NOT NULL
);
GO

/* TABLA EMPLEADO */

CREATE TABLE Empleado
(
    noEmpleado INT IDENTITY(1,1) PRIMARY KEY,
    nombre VARCHAR(50) NOT NULL,
    apellidoP VARCHAR(50) NOT NULL,
    apellidoM VARCHAR(50) NOT NULL,
    fechaNacimiento DATE NOT NULL,
    RFC VARCHAR(13) NOT NULL,
    noCentro INT NOT NULL,
    noPuesto INT NOT NULL,
    directivo BIT NOT NULL,

    FOREIGN KEY (noCentro) REFERENCES CentroTrabajo(noCentro),
    FOREIGN KEY (noPuesto) REFERENCES Puestos(noPuesto)
);
GO

/* TABLA DIRECTIVOS */

CREATE TABLE Directivos
(
    noEmpleado INT PRIMARY KEY,
    numeroCentroSupervisa INT NOT NULL,
    prestacionCombustible BIT NOT NULL,

    FOREIGN KEY (noEmpleado) REFERENCES Empleado(noEmpleado)
);
GO

/* DATOS PUESTOS */

INSERT INTO Puestos (puesto,descripcion)
VALUES
('Programador','Desarrolla aplicaciones de software'),
('Analista','Analiza requerimientos'),
('Administrador BD','Administra la base de datos'),
('Gerente','Coordina al personal'),
('Director','Dirige la empresa');
GO

/* DATOS CENTROS */

INSERT INTO CentroTrabajo(nombreCentro,ciudad)
VALUES
('Centro Norte','Monterrey'),
('Centro Sur','Guadalajara'),
('Centro Central','Ciudad de México');
GO

/* DATOS EMPLEADOS */

INSERT INTO Empleado
(nombre,apellidoP,apellidoM,fechaNacimiento,RFC,noCentro,noPuesto,directivo)
VALUES
('Carlos','Ramirez','Lopez','1992-03-15','RALC920315ABC',1,1,0),
('Maria','Gomez','Perez','1995-08-11','GOPM950811DEF',1,2,0),
('Jorge','Hernandez','Santos','1988-05-24','HESJ880524GHI',2,3,0),
('Ana','Martinez','Ruiz','1984-12-30','MARA841230JKL',3,4,1),
('Luis','Fernandez','Diaz','1980-06-18','FEDL800618MNO',3,5,1);
GO

/* DATOS DIRECTIVOS */

INSERT INTO Directivos
(noEmpleado,numeroCentroSupervisa,prestacionCombustible)
VALUES
(4,101,1),
(5,102,1);
GO

/* CONSULTA */

SELECT
E.noEmpleado,
E.nombre,
E.apellidoP,
E.apellidoM,
E.fechaNacimiento,
E.RFC,
C.nombreCentro,
C.ciudad,
P.puesto,
P.descripcion,
E.directivo,
D.numeroCentroSupervisa,
D.prestacionCombustible

FROM Empleado E
INNER JOIN Puestos P
ON E.noPuesto = P.noPuesto
INNER JOIN CentroTrabajo C
ON E.noCentro = C.noCentro
LEFT JOIN Directivos D
ON E.noEmpleado = D.noEmpleado;
GO

/* VER TABLAS */

SELECT * FROM Puestos;
SELECT * FROM CentroTrabajo;
SELECT * FROM Empleado;
SELECT * FROM Directivos;
GO