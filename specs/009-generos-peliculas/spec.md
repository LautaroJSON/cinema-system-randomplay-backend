# Feature Specification: Géneros de las Películas

**Feature Branch**: `009-generos-peliculas`

**Created**: 2026-12-28

**Status**: Draft

**Input**: "Agregar géneros a las películas para que un asistente pueda recomendar por género."

## User Scenario

Un Cliente (o un asistente que consume la API en su nombre) consulta la cartelera y ve los géneros
de cada película, para elegir por ejemplo una de acción.

### Acceptance Scenarios

1. **Given** una película activa con géneros, **When** se consulta el listado o el detalle, **Then** la respuesta incluye `generos`.
2. **Given** una película sin géneros, **When** se la consulta, **Then** `generos` es una lista vacía.
3. **Given** una base ya sembrada sin géneros, **When** se ejecuta el sembrado de datos demo, **Then** esas películas quedan con sus géneros.

## Requirements

- **FR-001**: Los géneros son un conjunto cerrado: Accion, Animacion, Aventura, Belico, CienciaFiccion, Comedia, Crimen, Drama, Familiar, Fantasia, Romance, Suspenso.
- **FR-002**: Una película admite varios géneros, sin repetidos.
- **FR-003**: El cambio de contrato solo agrega el campo `generos`.

**Fuera de alcance**: filtrar la cartelera por género y administrar géneros por API.

## Decisiones

- Lista vacía permitida: las películas existentes no tienen género hasta que el sembrado las completa.
- Columna `text[]` en PostgreSQL, sin tabla aparte: el conjunto es cerrado y no se consulta por género.
- Se testean la invariante del dominio y la persistencia; los DTOs son mapeos 1 a 1 (Principio V).
