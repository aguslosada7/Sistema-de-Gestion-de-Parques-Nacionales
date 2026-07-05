/*
#Universidad Nacional de la Matanza
#Materia: 3641 - Bases de Datos Aplicada 
#Fecha: 09/06/2026
#Integrantes: Barreto Lautaro, Losada Agustina, Miranda Guillermo, Villar Facundo
#Descripción: Este script se encarga de generar el reporte de visitas por semana, mes y año, por parque
*/
USE SGParquesNacionales
--Reporte venta Entradas
EXEC Area_Comercial.Sp_HistorialVentasParque @NombreParque = 'Parque Interjurisdiccional Marino Makenke'

--Reporte Deudores
EXEC Area_Negocios.Sp_ReporteDeudores
