USE ReservasFodunDb;
GO



IF NOT EXISTS (SELECT 1 FROM Remitentes WHERE Email = 'santiago.mogollonv2@gmail.com')
BEGIN
    INSERT INTO Remitentes
    (
        Nombre,
        Email,
        ServidorSmtp,
        Puerto,
        UsuarioSmtp,
        ClaveSmtp,
        UsarSsl,
        Activo,
        FechaCreacion
    )
    VALUES
    (
        'Fondo XYZ',
        'santiago.mogollonv2@gmail.com',
        'smtp.gmail.com',
        587,
        'santiago.mogollonv2@gmail.com',
        'xxxxxx',
        1,
        1,
        GETDATE()
    );
END;
GO
