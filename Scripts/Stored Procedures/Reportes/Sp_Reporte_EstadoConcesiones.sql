/*
#Universidad Nacional de la Matanza
#Materia: 3641 - Bases de Datos Aplicada 
#Integrantes: Barreto Lautaro, Losada Agustina, Miranda Guillermo, Villar Facundo
#Descripción: Este script consulta el estado de las concesiones de un parque, 
#             identificando aquellas próximas a vencer y las que registran atrasos 
#             evaluando fechas de vencimiento y ausencia de pagos.
*/
USE SGParquesNacionales
GO

CREATE OR ALTER PROCEDURE Area_Comercial.Sp_ReporteEstadoConcesiones
@NombreParque VARCHAR(80)
AS
BEGIN 
    SET NOCOUNT ON;

    -- 1. Declaración y búsqueda del IdParque
    DECLARE @IdParque INT;
    
    SELECT @IdParque = IdParque 
    FROM Area_Infraestructura.Parque 
    WHERE Nombre = @NombreParque AND Activo = 1;

    -- 2. Verificación de existencia del parque
    IF @IdParque IS NULL
    BEGIN
        ;THROW 50000, 'Error: El nombre del parque ingresado no existe en la base de datos o no se encuentra activo.', 1;
        RETURN;
    END;

    -- 3. CTE basada en Fechas: Buscamos cuotas vencidas que NO tengan un pago asociado
    WITH CTE_Deudas AS (
        SELECT 
            cn.IdConcesion,
            SUM(cn.Monto_Mensual) AS MontoTotalAdeudado,
            COUNT(cn.IdCanon) AS MesesAtrasados
        FROM Area_Negocios.Canon cn
        WHERE cn.Fecha_Vencimiento < GETDATE() 
        AND NOT EXISTS (
            -- Verificamos que no exista el pago para ese IdCanon específico
            SELECT 1 
            FROM Area_Negocios.Pago_Canon pc 
            WHERE pc.IdCanon = cn.IdCanon
        )
        GROUP BY cn.IdConcesion
    )

    -- 4. Consulta final: Cruzamos las concesiones con la CTE de deudas
    SELECT 
        p.Nombre AS [Parque],
        emp.Nombre AS [Empresa Concesionaria],
        tac.Descripcion AS [Servicio / Actividad],
        c.Fecha_Inicio AS [Fecha de Inicio Contrato],
        c.Fecha_Fin AS [Fecha de Fin Contrato],
        
        -- Lógica: "Próximas a vencer" (90 días de margen)
        CASE 
            WHEN c.Fecha_Fin < GETDATE() THEN 'Contrato Vencido'
            WHEN DATEDIFF(DAY, GETDATE(), c.Fecha_Fin) <= 90 THEN 'Próxima a Vencer'
            ELSE 'Contrato Vigente'
        END AS [Estado del Contrato],
        
        -- Lógica: "Atrasadas con los pagos" calculada desde la CTE
        CASE 
            WHEN d.MesesAtrasados > 0 THEN 'Atrasada (' + CAST(d.MesesAtrasados AS VARCHAR) + ' meses)'
            ELSE 'Al Día'
        END AS [Estado de Pagos],
        
        ISNULL(d.MontoTotalAdeudado, 0) AS [Deuda Acumulada ($)]

    FROM Area_Negocios.Concesion c
    INNER JOIN Area_Negocios.Empresa_Concesionaria emp ON c.IdEmpresa = emp.IdEmpresa
    INNER JOIN Area_Negocios.Tipo_Actividad_Concesion tac ON c.IdTipoActividadConcesion = tac.IdTipoActividadConcesion
    LEFT JOIN CTE_Deudas d ON c.IdConcesion = d.IdConcesion
    JOIN Area_Infraestructura.Parque p ON c.IdParque = p.IdParque
    WHERE c.IdParque = @IdParque
    ORDER BY 
        c.Fecha_Fin ASC;

END