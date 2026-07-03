/*
#Universidad Nacional de la Matanza
#Materia: 3641 - Bases de Datos Aplicada 
#Fecha: 09/06/2026
#Integrantes: Barreto Lautaro, Losada Agustina, Miranda Guillermo, Villar Facundo
#Descripción: Este script se encarga de crear el Stored Procedure utilizado para generar seed data del área de negocios.
*/

USE SGParquesNacionales
GO

CREATE OR ALTER PROCEDURE Area_Negocios.Sp_AreaNegociosSeed
    @Empresas BIT = 1,
    @Concesiones BIT = 1,
    @CanonesYPagos BIT = 1
AS
BEGIN
    BEGIN TRY
        SET NOCOUNT ON;
        BEGIN TRANSACTION;

        IF NOT EXISTS (SELECT 1 FROM Area_Negocios.Estado_Canon where Descripcion like 'Vigente')
        BEGIN
            EXEC Area_Negocios.SP_CrearEstadoCanon 'Vigente'
        END
        IF NOT EXISTS (SELECT 1 FROM Area_Negocios.Estado_Canon where Descripcion like 'Adeudado')
        BEGIN
            EXEC Area_Negocios.SP_CrearEstadoCanon 'Adeudado'
        END
        IF NOT EXISTS (SELECT 1 FROM Area_Negocios.Estado_Canon where Descripcion like 'Saldado en Término')
        BEGIN
            EXEC Area_Negocios.SP_CrearEstadoCanon 'Saldado en Término'
        END
        IF NOT EXISTS (SELECT 1 FROM Area_Negocios.Estado_Canon where Descripcion like 'Saldado con Atraso')
        BEGIN
            EXEC Area_Negocios.SP_CrearEstadoCanon 'Saldado con Atraso'
        END
        IF NOT EXISTS (SELECT 1 FROM Area_Negocios.Estado_Canon where Descripcion like 'Exento')
        BEGIN
            EXEC Area_Negocios.SP_CrearEstadoCanon 'Exento'
        END
        IF NOT EXISTS (SELECT 1 FROM Area_Negocios.Estado_Canon where Descripcion like 'Extinguido')
        BEGIN
            EXEC Area_Negocios.SP_CrearEstadoCanon 'Extinguido'
        END

        -- 1. Crear al menos 5 empresas concesionarias
        IF @Empresas = 1
        BEGIN
            IF NOT EXISTS (SELECT 1 FROM Area_Negocios.Empresa_Concesionaria where Nombre like 'Agus Inc.')
            begin
                EXEC Area_Negocios.SP_CrearEmpresaConcesionaria 'Agus Inc.';
            end
            if NOT EXISTS (SELECT 1 FROM Area_Negocios.Empresa_Concesionaria where Nombre like 'Umbrella Corp')
            begin
                EXEC Area_Negocios.Sp_CrearEmpresaConcesionaria 'Umbrella Corp';
            end
            if NOT EXISTS (SELECT 1 FROM Area_Negocios.Empresa_Concesionaria where Nombre like 'YPF')
            begin
                EXEC Area_Negocios.Sp_CrearEmpresaConcesionaria 'YPF';
            end
            if NOT EXISTS (SELECT 1 FROM Area_Negocios.Empresa_Concesionaria where Nombre like 'Freddy Fazbears Pizza')
            begin
                EXEC Area_Negocios.Sp_CrearEmpresaConcesionaria 'Freddy Fazbears Pizza';
            end
            if NOT EXISTS (SELECT 1 FROM Area_Negocios.Empresa_Concesionaria where Nombre like 'Claure y Co.')
            begin
                EXEC Area_Negocios.SP_CrearEmpresaConcesionaria 'Claure y Co.';
            end
        END

        IF NOT EXISTS (SELECT 1 FROM Area_Negocios.Tipo_Actividad_Concesion where Descripcion like 'Regadero')
        BEGIN
            EXEC Area_Negocios.SP_CrearTipoActividadConcesion @Descripcion = 'Regadero';
        END
        IF NOT EXISTS (SELECT 1 FROM Area_Negocios.Tipo_Actividad_Concesion where Descripcion like 'Restaurante')
        BEGIN
            EXEC Area_Negocios.SP_CrearTipoActividadConcesion @Descripcion = 'Restaurante';
        END

        -- 2. Crear al menos 10 Concesiones
        IF @Concesiones = 1
        BEGIN
            DECLARE @TotalConcesiones INT = (SELECT COUNT(*) FROM Area_Negocios.Concesion);
            IF @TotalConcesiones < 10
            BEGIN
                DECLARE @ConNo INT = 1;
                WHILE @ConNo <= 10
                BEGIN
                    DECLARE @RandParqueCon INT = (SELECT TOP 1 IdParque FROM Area_Infraestructura.Parque ORDER BY NEWID());
                    DECLARE @RandEmpId INT = (SELECT TOP 1 IdEmpresa FROM Area_Negocios.Empresa_Concesionaria ORDER BY NEWID());
                    DECLARE @RandTipoConId INT = (SELECT TOP 1 IdTipoActividadConcesion FROM Area_Negocios.Tipo_Actividad_Concesion ORDER BY NEWID());
                    DECLARE @FInicio DATE = DATEADD(MONTH, -CAST((RAND() * 12) + 3 AS INT), GETDATE());
                    DECLARE @FFin DATE = DATEADD(YEAR, 5, @FInicio);
                    DECLARE @ImporteRand DECIMAL = ABS(CHECKSUM(NEWID())) % 360000
                    EXEC Area_Negocios.SP_CrearConcesion @RandTipoConId, @RandEmpId, @RandParqueCon, @FInicio, @FFin, @ImporteRand
                    
                    SET @ConNo = @ConNo + 1;
                END
            END
        END

        -- 3. [NUEVO BLOQUE SET-BASED] Crear Cánones y Pagos con VARIABILIDAD REAL
        IF @CanonesYPagos = 1
        BEGIN
            DECLARE @IdEstadoVigente INT = (SELECT IdEstadoCanon FROM Area_Negocios.Estado_Canon WHERE Descripcion = 'Vigente');
            DECLARE @IdEstadoSaldado INT = (SELECT IdEstadoCanon FROM Area_Negocios.Estado_Canon WHERE Descripcion = 'Saldado en Término');

            -- Modificamos la variable tabla para atrapar también el monto generado
            DECLARE @CanonesPagados TABLE (
                IdCanon INT,
                Fecha_Vencimiento DATE,
                Monto DECIMAL(10,2)
            );

            -- ESCENARIO A: Canon pagado al día (Venció hace 2 meses y se pagó) -> APLICAMOS A TODAS
            INSERT INTO Area_Negocios.Canon (IdConcesion, Monto_Mensual, Fecha_Vencimiento, IdEstado)
            OUTPUT inserted.IdCanon, inserted.Fecha_Vencimiento, inserted.Monto_Mensual INTO @CanonesPagados (IdCanon, Fecha_Vencimiento, Monto)
            SELECT 
                IdConcesion, 
                -- Magia SQL: Genera un monto aleatorio entre $20.000 y $120.000 por fila
                (ABS(CHECKSUM(NEWID())) % 100000) + 20000.00, 
                DATEADD(MONTH, -2, GETDATE()), 
                @IdEstadoSaldado
            FROM Area_Negocios.Concesion;

            -- Insertamos los recibos exactos usando los valores que atrapamos
            INSERT INTO Area_Negocios.Pago_Canon (IdCanon, Fecha_Pago, Monto_Abonado)
            SELECT IdCanon, DATEADD(DAY, -3, Fecha_Vencimiento), Monto
            FROM @CanonesPagados;

            -- ESCENARIO B: Canon Atrasado / Adeudado (Venció hace 1 mes y NO se pagó)
            -- SOLO SE LO APLICAMOS A ALGUNAS EMPRESAS
            INSERT INTO Area_Negocios.Canon (IdConcesion, Monto_Mensual, Fecha_Vencimiento, IdEstado)
            SELECT 
                IdConcesion, 
                (ABS(CHECKSUM(NEWID())) % 100000) + 20000.00, 
                DATEADD(MONTH, -1, GETDATE()), 
                @IdEstadoVigente
            FROM Area_Negocios.Concesion
            -- Este WHERE hace que solo 1 de cada 3 concesiones sufra atrasos en los pagos
            WHERE IdConcesion % 3 = 0; 

            -- ESCENARIO C: Canon Vigente (Vence el mes que viene) -> APLICAMOS A TODAS
            INSERT INTO Area_Negocios.Canon (IdConcesion, Monto_Mensual, Fecha_Vencimiento, IdEstado)
            SELECT 
                IdConcesion, 
                (ABS(CHECKSUM(NEWID())) % 100000) + 20000.00, 
                DATEADD(MONTH, 1, GETDATE()), 
                @IdEstadoVigente
            FROM Area_Negocios.Concesion;

        END

        COMMIT TRANSACTION;
        
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        DECLARE @ErrorMessage VARCHAR(255) = ERROR_MESSAGE();
        RAISERROR('Error al generar seed data del área de negocios: %s', 16, 1, @ErrorMessage);
    END CATCH
END