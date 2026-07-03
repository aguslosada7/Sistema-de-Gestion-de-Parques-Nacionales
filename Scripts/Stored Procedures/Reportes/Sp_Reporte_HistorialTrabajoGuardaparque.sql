/*
#Universidad Nacional de la Matanza
#Materia: 3641 - Bases de Datos Aplicada 
#FECHA: 02/07/2026
#Integrantes: Barreto Lautaro, Losada Agustina, Miranda Guillermo, Villar Facundo
#Descripción: Este script permite consultar el historial de trabajo de un 
guardaparque, incluyendo sus datos personales y el historial de asignaciones a parques, con la información de
 fechas de inicio y fin de cada asignación, así como el motivo de egreso si corresponde.
        mediante un reporte que se genera a partir de la información almacenada en las tablas correspondientes.
*/

USE SGParquesNacionales
GO
CREATE OR ALTER PROCEDURE Area_Excursiones.Sp_ReporteHistorialTrabajoGuardaparque
@IdGuardaparque int
AS
BEGIN 

    SET NOCOUNT ON;
    --El guardaparque no puede ser nulo
    BEGIN TRY
    IF @IdGuardaparque IS NULL
    BEGIN
        PRINT 'El guardaparque no puede ser nulo'
        RAISERROR(' Guardaparque Invalido',16,1)
    END

   --Ahora toca ver si está activo el guarda
   IF (SELECT 1 FROM Area_Infraestructura.Guardaparque WHERE IdGuardaparque = @IdGuardaparque AND Activo = 1) IS NULL
   BEGIN
        PRINT 'El guardaparque no puede estar inactivo'
        RAISERROR('Guardaparque Invalido',16,1)
   END
    
    OPEN SYMMETRIC KEY SymKey_DNI_SGPN DECRYPTION BY CERTIFICATE Cert_DNI_SGPN;

        SELECT 
            -- Datos personales desde la vista segura (para que el DNI salga en texto claro)
            g.IdGuardaparque,
            g.Nombre,
            g.Apellido,
            g.Dni_TextoClaro,
            g.Fecha_Ingreso,
            p.Nombre AS ParqueAsignado,
            
            -- Historial de trabajo (Ajustá estas columnas según tus tablas reales)
            h.Fecha_Inicio,
            h.Fecha_Fin,
            h.Motivo_Egreso
            
        FROM 
            Area_Infraestructura.Vista_Guardaparques_Seguros g
            INNER JOIN Area_Infraestructura.Parque p ON g.IdParque = p.IdParque
            --La estrategia: Join izquierdo
            LEFT JOIN Area_Infraestructura.Historial_Trabajo_Guardaparque h ON g.IdGuardaparque = h.IdGuardaparque
            
        WHERE 
            g.IdGuardaparque = @IdGuardaparque


        -- Cerramos la llave criptográfica al terminar
        CLOSE SYMMETRIC KEY SymKey_DNI_SGPN;
    END TRY
    BEGIN CATCH
        RAISERROR('Error al generar reporte: Historial de Trabajo de Guardaparque', 16,1)
        return
    END CATCH
END

GO
