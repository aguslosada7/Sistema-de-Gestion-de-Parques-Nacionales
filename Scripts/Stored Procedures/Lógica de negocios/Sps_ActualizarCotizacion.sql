/*
#Universidad Nacional de la Matanza
#Materia: 3641 - Bases de Datos Aplicada 
#Fecha: 09/06/2026
#Integrantes: Barreto Lautaro, Losada Agustina, Miranda Guillermo, Villar Facundo
#Descripción: Este script se encarga de crear sps para consultar a APIs externas
para obtener información de cotizaciones de criptomonedas y actualizar la tabla Cotizaciones en la base de datos.
*/


USE SGParquesNacionales
go

CREATE OR ALTER PROCEDURE Area_Reglas_Negocio.SP_ActualizarCotizacion_Binance
    @Simbolo VARCHAR(10) -- Ejemplo: 'BTCUSDT'
AS
BEGIN
    DECLARE @Object AS INT;
    DECLARE @Response AS VARCHAR(8000);
    DECLARE @Url VARCHAR(200) = 'https://api.binance.com/api/v3/ticker/price?symbol=' + @Simbolo;
    --usamos binance porque es buenisima
    DECLARE @DolarARS DECIMAL(18,8);
    SELECT TOP 1 @DolarARS = Precio 
    FROM Area_Reglas_Negocio.Cotizaciones 
    WHERE Moneda = 'USD' ORDER BY Fecha_Captura DESC;

    -- Si no tenemos el dólar, no podemos triangular. Lanzamos error.
    IF @DolarARS IS NULL
    BEGIN
        RAISERROR('Error: No se encontró cotización de USD/ARS para triangular.', 16, 1);
        RETURN;
    END
    EXEC sp_OACreate 'MSXML2.XMLHTTP', @Object OUT;
    EXEC sp_OAMethod @Object, 'open', NULL, 'GET', @Url, 'false';
    EXEC sp_OAMethod @Object, 'send';
    EXEC sp_OAGetProperty @Object, 'responseText', @Response OUT;

    -- 3. Calculamos: Precio Cripto en Pesos
    -- BTC/USD * USD/ARS = BTC/ARS
    DECLARE @PrecioBTCenARS DECIMAL(18,8);
    SET @PrecioBTCenARS = CAST(JSON_VALUE(@Response, '$.price') AS DECIMAL(18,8)) * @DolarARS;
    -- Extraemos el precio del JSON de Binance
    DECLARE @Precio DECIMAL(18, 8) = CAST(JSON_VALUE(@Response, '$.price') AS DECIMAL(18,8));
    MERGE Area_Reglas_Negocio.Cotizaciones AS target
    USING (SELECT @Simbolo AS Moneda) AS source
    ON (target.Moneda = source.Moneda)
    WHEN MATCHED THEN
        UPDATE SET Precio = CAST(@PrecioBTCenARS AS DECIMAL(18,8)), Fecha_Captura = GETDATE()
    WHEN NOT MATCHED THEN
        INSERT (Moneda, Precio, Fecha_Captura)
        VALUES (@Simbolo, CAST(@PrecioBTCenARS AS DECIMAL(18,8)), GETDATE());
        
    EXEC sp_OADestroy @Object;
END
GO

CREATE OR ALTER PROCEDURE Area_Reglas_Negocio.SP_ActualizarCotizacion_Divisa
    @Moneda VARCHAR(3) -- Ejemplo: 'USD'
AS
BEGIN
    DECLARE @Object AS INT;
    DECLARE @Response AS VARCHAR(8000);
    -- Usamos la API de ExchangeRate que es muy simple y gratuita para obtener la cotización de la moneda en ARS
    DECLARE @Url VARCHAR(200) = 'https://api.exchangerate-api.com/v4/latest/' + @Moneda;

    EXEC sp_OACreate 'MSXML2.XMLHTTP', @Object OUT;
    EXEC sp_OAMethod @Object, 'open', NULL, 'GET', @Url, 'false';
    EXEC sp_OAMethod @Object, 'send';
    EXEC sp_OAGetProperty @Object, 'responseText', @Response OUT;

    -- Aquí el JSON trae un objeto que contiene el valor para 'ARS'
    DECLARE @Precio DECIMAL(18, 8) = CAST(JSON_VALUE(@Response, '$.rates.ARS') AS DECIMAL(18,8));
    MERGE Area_Reglas_Negocio.Cotizaciones AS target
    USING (SELECT @Moneda AS Moneda) AS source
    ON (target.Moneda = source.Moneda)
    WHEN MATCHED THEN
        UPDATE SET Precio = CAST(@Precio AS DECIMAL(18,8)), Fecha_Captura = GETDATE()
    WHEN NOT MATCHED THEN
        INSERT (Moneda, Precio, Fecha_Captura)
        VALUES (@Moneda, CAST(@Precio AS DECIMAL(18,8)), GETDATE());

    EXEC sp_OADestroy @Object;
END
GO