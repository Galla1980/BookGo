-- Todos los valores son sintéticos. El iniciador inyecta los hashes y los correos cifrados.
INSERT dbo.Perfil_327LG VALUES (N'Administrador demo'),(N'Biblioteca demo');
INSERT dbo.Permiso_327LG VALUES
 (1,N'Usuario'),(2,N'Admin'),(3,N'Maestro'),(4,N'Prestamos'),(5,N'Reporte'),(6,N'Reposición'),(7,N'Encargado');
INSERT dbo.PermisoPerfil_327LG SELECT CodigoPermiso_327LG, 1 FROM dbo.Permiso_327LG;
INSERT dbo.PermisoPerfil_327LG VALUES (1,2),(4,2),(5,2);
INSERT dbo.Usuario_327LG VALUES
 (N'00000001',N'Demo',N'Administración',N'demo',@hash,1,N'demo@example.invalid',0,1,0,N'spanish'),
 (N'00000002',N'Demo',N'Biblioteca',N'consulta',@hash2,2,N'consulta@example.invalid',0,1,0,N'spanish');
INSERT dbo.Cliente_327LG VALUES
 (N'00000011',N'Alba',N'Ejemplo',@mail1,N'Calle de Papel 1',N'0000000001',1),
 (N'00000012',N'Bruno',N'Muestra',@mail2,N'Pasaje Nube 2',N'0000000002',1),
 (N'00000013',N'Cora',N'Prueba',@mail3,N'Plaza Ficticia 3',N'0000000003',1);
INSERT dbo.Libro_327LG VALUES
 (N'0000000000001',N'La biblioteca de las mareas',N'A. Ficción',N'Papel de prueba',1,0),
 (N'0000000000002',N'El último mapa de cristal',N'B. Ficción',N'Tinta de muestra',2,0),
 (N'0000000000003',N'Notas de una ciudad de papel',N'C. Ficción',N'Papel de prueba',1,0),
 (N'0000000000004',N'La casa de los algoritmos',N'D. Ficción',N'Editorial Demo',1,0);
INSERT dbo.Ejemplar_327LG VALUES
 (N'Prestado',N'0000000000001'), (N'Disponible',N'0000000000001'),
 (N'Disponible',N'0000000000002'), (N'Disponible',N'0000000000003'),
 (N'Disponible',N'0000000000004'), (N'Disponible',N'0000000000004');
INSERT dbo.Prestamo_327LG (FechaPrestamo_327LG,FechaADevolver_327LG,FechaDevolucion_327LG,nroEjemplar_327LG,Activo_327LG,DNI_327LG) VALUES
 (DATEADD(day,-15,GETDATE()),DATEADD(day,15,GETDATE()),NULL,1,1,N'00000011'),
 (DATEADD(day,-40,GETDATE()),DATEADD(day,-10,GETDATE()),DATEADD(day,-8,GETDATE()),3,0,N'00000012');
INSERT dbo.Sancion_327LG VALUES (N'Devolución fuera de plazo',N'Demora',N'00000012',2);
INSERT dbo.Factura_327LG VALUES (DATEADD(day,-15,GETDATE()), N'00000011', 1500, N'0000000000001');
INSERT dbo.Distribuidor_327LG VALUES
 (N'00000000001',N'Distribuidora de Prueba',N'0000000010',N'Pasaje Inventado 1',N'libros@example.invalid',1);
INSERT dbo.DigitoVerificador_327LG VALUES
 (N'Cliente_327LG',N'',N''),
 (N'Libro_327LG',N'',N''),
 (N'Ejemplar_327LG',N'',N''),
 (N'Prestamo_327LG',N'',N''),
 (N'Sancion_327LG',N'',N''),
 (N'Factura_327LG',N'',N''),
 (N'Distribuidor_327LG',N'',N''),
 (N'SolicitudCotizacion_327LG',N'',N''),
 (N'SolicitudLibro_327LG',N'',N''),
 (N'OrdenCompra_327LG',N'',N''),
 (N'OrdenCompraDetalle_327LG',N'',N''),
 (N'Recepcion_327LG',N'',N''),
 (N'RecepcionDetalle_327LG',N'',N'');
