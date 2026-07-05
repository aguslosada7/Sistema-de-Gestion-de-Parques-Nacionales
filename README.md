# Sistema de Gestión de Parques Nacionales
**Bases de Datos Aplicadas — Trabajo Práctico | Grupo 1 | Comisión 02-5600**  
Universidad Nacional de la Matanza

> Base de datos para la gestión de parques nacionales argentinos desarrollada en SQL Server.

---

## Integrantes

| Nombre |
|---|
| Barreto, Lautaro Agustín |
| Losada Martínez, Agustina |
| Miranda, Guillermo Damian |
| Villar, Facundo Agustín |

**Docentes:** Jair Hnatiuk, Julio Bossero, Elías Mennella, Ariel de Brito

---

## Stack tecnológico

- **Lenguaje de la app:** C# (.NET 8)
- **Framework UI de la app:** Windows Presentation Foundation (WPF)
- **Base de datos:** SQL Server (instancia `MSSQLSERVER`)
- **Gestión de tareas:** [Trello](https://trello.com/b/iS7V4yyA/tareas-pendientes-sistema-de-gestion-de-parques-nacionales)

---

## Estructura del repositorio

```
/
├── App/        # Código fuente de la aplicación WPF (.NET 8)
├── Docs/       # Política de backup, DER versionado, roles, cifrado, reportes PowerBI
├── Scripts/    # Scripts SQL organizados por categoría:
│               #   Creación BD · Tablas · Importación · Seed · Seguridad · SPs · Vistas
├── Solución/   # Solución completa para despliegue de la base de datos
└── Test/       # Scripts de prueba por Stored Procedure
```

---

## Instalación y configuración

### Requisitos

- Windows 10 o superior (x64)
- SQL Server con instancia `MSSQLSERVER`
- .NET Framework 4.7.2 o superior
- .NET 8 SDK

### Configuración del motor SQL Server

| Parámetro | Valor |
|---|---|
| Collation | `Latin1_General_CI_AS` |
| Puerto | `1433` (TCP/IP) |
| Autenticación | Mixta (Windows + SQL Server) |
| MaxDOP | 8 |
| Memoria mínima / máxima | 4 GB / 12 GB |

### Directorios recomendados

| Recurso | Ruta |
|---|---|
| RDBMS | `C:\Program Files\Microsoft SQL Server\` |
| Datos | `E:\Microsoft SQL Server\Data` |
| Backups | `F:\Microsoft SQL Server\Backups` |
| TempDB | `E:\Microsoft SQL Server\TempDB\Data` |

---

## Base de datos

El modelo incluye entidades para **Parques**, **Provincias**, **Regiones**, **Guardaparques**, **Guías**, **Actividades**, **Concesiones**, **Ventas**, **Entradas**, **Cánones**, **Feriados Nacionales** y **Cotizaciones de moneda**, entre otras.

### Convenciones de nomenclatura

- Tablas y campos en **Snake_Case con palabras capitalizadas** (`Nombre_Del_Campo`)
- IDs en **PascalCase** (`IdParque`)
- Nombres de tablas en **singular**
- Stored Procedures con prefijo `Sp_` (`Sp_NombreStoredProcedure`)
- Variables en **PascalCase**

---

## APIs externas integradas

| API | Uso |
|---|---|
| [ArgentinaDatos](https://argentinadatos.com/docs/operations/get-feriados) | Feriados nacionales para aplicar descuentos en ventas |
| [ExchangeRate API](https://www.exchangerate-api.com/docs/overview) | Cotización de USD, EUR, MXN, BRL |
| [Binance API](https://developers.binance.com/legacy-docs/binance-spot-api-docs) | Cotización de criptomonedas (BTC, ETH, DOGE) |

Los feriados y cotizaciones se almacenan en la base de datos para minimizar llamadas externas.

---

## Seguridad

Se definieron **14 roles** con permisos granulares bajo el principio de mínimo privilegio, agrupados en:

- **Operativos:** Comprador, Sistema ETL, Boletería
- **Guardaparques:** Jefe Guardaparque, Guardaparque Base
- **Concesiones:** Jefe Concesión, Administrador de Concesiones, Concesionante
- **Alta Dirección:** Agente de Gobierno, Administrador, Administrador de Parque
- **Guías y Actividades:** Coordinador de Actividades, Jefe Guías, Guía Base

El DNI de Guardaparques y Guías está **cifrado con AES-256** mediante jerarquía Llave Maestra → Certificado → Llave Simétrica.

---

## Política de backup

| Tipo | Frecuencia | Retención |
|---|---|---|
| Full | Viernes 21:00 y Domingos 22:00 | 5 semanas |
| Diferencial | Lun–Jue 06:00 / Vie–Dom 03:00 | 8 días |
| Transaccional | Cada 40 minutos | 5 días |
| Mensual (Grandfather) | Último del mes | 2 meses |

**RPO:** 40 min · **RTO:** 40 min · **Regla 3-2-1:** disco rígido + SSD + Google Drive

---

## Funcionalidades de la aplicación

### Visor de reportes
Visualización en pantalla de reportes generados por stored procedures, como visitas por parque agrupadas por año, mes y semana.

### Gestión de parques
- **Lista de parques** con íconos diferenciados por tipo (Parque Nacional, Reserva, Monumento Natural)
- **Detalle por parque:** datos generales, guardaparques, guías, actividades, tarifas y concesiones
- **ABM completo** para cada entidad mediante formularios dedicados

---

## Fuentes de datos

- **SINTA:** organizaciones turísticas y visitas a parques nacionales por región y tipo de visitante
1. https://datos.yvera.gob.ar/dataset/organizaciones-distinguidas-sistema-argentino-calidad-turistica-sact/archivo/5c4c977c-d36c-4bda-b59f-448a17c9bc55
2. https://datos.yvera.gob.ar/dataset/458bcbe1-855c-4bc3-a1c9-cd4e84fedbbc/archivo/e8f7c0d7-02f9-4fdd-aa83-d61c13f565ae
- **SIB:** información de parques nacionales, ubicaciones y dimensiones
1. https://sib.gob.ar/areas-protegidas#buscador-general
