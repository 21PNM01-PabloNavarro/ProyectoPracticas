CREATE DATABaSE Certificado;
USE Certificado;

CREATE TABLE Bautismo (
id_bautismo INT PRIMARY KEY,
fecha_bautismos VARCHAR(100),
fecha_nacimiento VARCHAR(100),
nombre_padre VARCHAR(100),
nombre_madre VARCHAR(100),
nombre_padrino varchar(100),
observaciones VARCHAR(100)
);

CREATE TABLE Confirmacion (
id_confirmacion int not null identity,
folio varchar(100),
libro_confirmaciones VARCHAR(100),
nombre VARCHAR(100),
nombre_padre VARCHAR(100),
nombre_madre VARCHAR(100),
nombre_iglesia VARCHAR(100),
fecha_confirmacion VARCHAR(100),
obispo VARCHAR(100),
nombre_padrino1 VARCHAR(100),
nombre_padrino2 VARCHAR(100),
observaciones VARCHAR(100)
);

CREATE TABLE Matrimonio (
id_matrimonio INT PRIMARY KEY,
libro_matrimonio VARCHAR(100),
conyuge1 VARCHAR(100),
conyuge2 VARCHAR(100),
nombre_casados VARCHAR(100),
testigo1 VARCHAR(100),
testigo2 VARCHAR(100),
observaciones VARCHAR(100)
);

SELECT*FROM Bautismo;
SELECT*FROM Confirmacion;
SELECT*FROM Matrimonio;