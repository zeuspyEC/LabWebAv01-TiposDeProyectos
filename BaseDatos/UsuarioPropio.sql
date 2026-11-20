USE [BDD_PoliMusic];
GO
-- Usuario propio (Nombre.Apellido) con rol administrador (USER_TYPE = 1).
-- La fecha va como 'aaaammdd', formato que SQL Server interpreta igual en cualquier idioma.
IF NOT EXISTS (SELECT 1 FROM TBL_USER WHERE USERNAME = 'Erick.Costa')
    INSERT INTO TBL_USER (USERNAME, PASSWORD, EMAIL, BIRTHDAY, USER_PHOTO, USER_TYPE)
    VALUES ('Erick.Costa', '12345678', 'erick.costa@epn.edu.ec', '20030520', '~/userImages/default.jpg', 1);
GO
SELECT ID_USER, USERNAME, EMAIL, USER_TYPE FROM TBL_USER;
GO
