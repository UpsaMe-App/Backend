# ADR-0001: Decisiones iniciales de arquitectura — Proyecto UpsaMe

**Fecha:** 2025-11-03  
**Estado:** Aprobado  
**Autor:** UpsaMe  
**Versión:** 1.0

---

## Contexto

UpsaMe es una plataforma web y aplicación móvil para estudiantes de la Universidad Privada de Santa Cruz de la Sierra (UPSA), cuyo objetivo es conectar a estudiantes para intercambio de conocimientos (“trueque académico”).

La aplicación debe permitir:
- Iniciar sesión mediante cuentas institucionales (`@estudiantes.upsa.edu.bo`) validadas por Google OAuth.
- Publicar “notitas” o posts donde los usuarios soliciten ayuda en una materia.
- Contactar, chatear y cerrar acuerdos entre estudiantes.
- Calificar a otros usuarios tras una clase.

Se decidió diseñar el sistema bajo una **arquitectura limpia (Clean Architecture)**, separando responsabilidades por capas.

---

## Decisiones

1. **Arquitectura general:**
    - Patrón Clean Architecture / DDD (Domain-Driven Design).
    - Capas: `Api` → `Application` → `Infrastructure` → `Domain`.

2. **Lenguaje y framework:**
    - Backend: `.NET 9` con C# y ASP.NET Core Web API.
    - Frontend: Flutter (Visual Studio Code) desplegado en Netlify.
    - Base de datos: Azure SQL Database.
    - Hosting backend: Azure Web App Service.

3. **Autenticación:**
    - Integración con Google OAuth restringida al dominio institucional UPSA.
    - Emisión de tokens JWT internos para mantener sesión en la app.

4. **Comunicación en tiempo real:**
    - Chat implementado con **SignalR** (WebSockets).

5. **Almacenamiento de archivos:**
    - Azure Blob Storage (para fotos de perfil y adjuntos).

6. **Moderación automática:**
    - Filtro de malas palabras (`Resources/profanity-*.txt`).
    - Logs de moderación (`PostModerationLog`).

7. **Infraestructura de CI/CD:**
    - Carpeta `build/pipelines/` reservada para pipelines YAML de Azure DevOps o GitHub Actions.

---

## Consecuencias

- El dominio (`UpsaMe.Domain`) se mantiene puro y sin dependencias externas.
- Cambiar de proveedor (Azure → AWS) será posible sin modificar reglas de negocio.
- Se garantiza que cada capa puede probarse y desplegarse de forma independiente.

---

## Próximos pasos

- Definir políticas de autorización granular (Roles: SuperAdmin, Moderator, Support).
- Configurar pipelines CI/CD en Azure DevOps.
- Implementar test de integración (`UpsaMe.ApiTests`) y monitoreo (HealthCheck + App Insights).
