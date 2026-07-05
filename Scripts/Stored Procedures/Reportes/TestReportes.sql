/*
#Universidad Nacional de la Matanza
#Materia: 3641 - Bases de Datos Aplicada 
#Fecha: 09/06/2026
#Integrantes: Barreto Lautaro, Losada Agustina, Miranda Guillermo, Villar Facundo
#Descripción: Este script se encarga de generar el reporte de visitas por semana, mes y año, por parque
*/
USE SGParquesNacionales


--                                          PARA PRESENTAR REPORTES 
PRINT 'Reporte de visitas'
EXEC Area_Infraestructura.Sp_ReporteVisitas @Parque = 'Reserva Natural '

-- Reserva Natural Península del Libertador
PRINT 'Reporte de Ingresos'
EXEC Area_Comercial.Sp_ReporteIngresos @Parque = 'Parque Nacional De Los Payasos' --xml
EXEC Area_Negocios.Sp_ReporteDeudores
EXEC Area_Infraestructura.Sp_Reporte_VisitasAnuales  @Año = 2023 -- Le agregué el año para evitar que se junte con otros años
EXEC Area_Infraestructura.Sp_ReporteParquesYConcesionesXML
--Agregado 
EXEC Area_Excursiones.Sp_ReporteRankingActividades @NombreParque = 'Parque Nacional De Los Payasos'
--Agregado 
EXEC Area_Infraestructura.Sp_ReporteOperativoParque @NombreParque = 'Parque Nacional De Los Payasos'
--Agregado 
EXEC Area_Comercial.Sp_HistorialVentasParque @NombreParque = 'Parque Interjurisdiccional Marino Makenke'
--Agregado 
EXEC Area_Comercial.Sp_ReporteEstadoConcesiones @NombreParque = 'Monumento Natural Los Héroes de Malvinas'


--                                          PARA PRESENTAR APIS
--Agregado API DE CONVERSIÓN DE MONEDAS
EXEC Area_Comercial.Sp_HistorialVentasParque @NombreParque = 'Parque Nacional De Los Payasos', @Moneda = 'ARS'
EXEC Area_Comercial.Sp_HistorialVentasParque @NombreParque = 'Parque Nacional De Los Payasos', @Moneda = 'USD'
EXEC Area_Comercial.Sp_HistorialVentasParque @NombreParque = 'Parque Nacional De Los Payasos', @Moneda = 'BTCUSDT'

/*
tp5 mostrar 
aparte de la solucion el proyecto

carga de los datos 
logica de cargar actividaes, seleccion de guias, conseciones, historia de venta de entrada, 

apis ver apis, como se llaman, como las hicimos 

*/