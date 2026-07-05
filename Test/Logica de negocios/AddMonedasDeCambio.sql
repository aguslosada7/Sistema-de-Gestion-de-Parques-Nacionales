/*
#Universidad Nacional de la Matanza
#Materia: 3641 - Bases de Datos Aplicada 
#Fecha: 02/07/2026
#Integrantes: Barreto Lautaro, Losada Agustina, Miranda Guillermo, Villar Facundo
#Descripción: Este script se encarga añadir algunas monedas extranjeras para la prueba
del cambio de tipo de divisas y criptomonedas, para que el sistema pueda realizar conversiones de precios de entradas y actividades a otras monedas.
*/ 
    USE SGParquesNacionales
    GO

    EXEC Area_Reglas_Negocio.SP_ActualizarCotizacion_Binance @Simbolo = 'BTCUSDT';
  GO
    EXEC Area_Reglas_Negocio.SP_ActualizarCotizacion_Binance @Simbolo = 'ETHUSDT';
    GO
    EXEC Area_Reglas_Negocio.SP_ActualizarCotizacion_Binance @Simbolo = 'DOGEUSDT';
    GO
    EXEC Area_Reglas_Negocio.SP_ActualizarCotizacion_Divisa @Moneda = 'USD';
    GO
    EXEC Area_Reglas_Negocio.SP_ActualizarCotizacion_Divisa @Moneda = 'EUR';
    GO
    EXEC Area_Reglas_Negocio.SP_ActualizarCotizacion_Divisa @Moneda = 'MXN';
    GO
    EXEC Area_Reglas_Negocio.SP_ActualizarCotizacion_Divisa @Moneda = 'BRL';
GO
