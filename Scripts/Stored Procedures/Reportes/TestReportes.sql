/*
#Universidad Nacional de la Matanza
#Materia: 3641 - Bases de Datos Aplicada 
#Fecha: 09/06/2026
#Integrantes: Barreto Lautaro, Losada Agustina, Miranda Guillermo, Villar Facundo
#Descripción: Este script se encarga de generar el reporte de visitas por semana, mes y año, por parque
*/
USE SGParquesNacionales
PRINT 'Reporte de visitas'
EXEC Area_Infraestructura.Sp_ReporteVisitas @Parque = 'Parque Nacional De Los Payasos'

PRINT 'Reporte de Ingresos'
EXEC Area_Comercial.Sp_ReporteIngresos @Parque = 'Parque Nacional De Los Payasos'

EXEC Area_Negocios.Sp_ReporteDeudores

EXEC Area_Infraestructura.Sp_Reporte_VisitasAnuales  @Año = 2026 -- Le agregué el año para evitar que se junte con otros años

EXEC Area_Infraestructura.Sp_ReporteParquesYConcesionesXML

EXEC Area_Excursiones.Sp_ReporteRankingActividades @NombreParque = 'Parque Nacional De Los Payasos'

EXEC Area_Infraestructura.Sp_ReporteOperativoParque @NombreParque = 'Parque Nacional De Los Payasos'

EXEC Area_Comercial.Sp_HistorialVentasParque @NombreParque = 'Parque Nacional De Los Payasos'

EXEC Area_Comercial.Sp_ReporteEstadoConcesiones @NombreParque = 'Monumento Natural Los Héroes de Malvinas'

EXEC Area_Comercial.Sp_HistorialVentasParque @NombreParque = 'Parque Nacional De Los Payasos', @Moneda = 'USD'
EXEC Area_Comercial.Sp_HistorialVentasParque @NombreParque = 'Parque Nacional De Los Payasos', @Moneda = 'ARS'
