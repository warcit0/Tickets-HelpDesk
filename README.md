<div align="center">
  <h1 align="center">Help Desk / Ticketing System</h1>
  <p align="center">
    Resolución de TI y enrutamiento inteligente de incidencias
  </p>
</div>

<div align="center">

![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?style=for-the-badge&logo=dotnet)
![Entity Framework](https://img.shields.io/badge/EF_Core-ORM-388E3C?style=for-the-badge)
![Architecture](https://img.shields.io/badge/Architecture-Clean-000000?style=for-the-badge)

</div>

## 📖 Acerca del Plataforma

La plataforma **Tickets** es una Mesa de Ayuda desarrollada para administrar y auditar peticiones de soporte técnico o inter-departamental. Permite mapear de forma íntegra todo el ciclo de vida de un reporte (Apertura -> Asignación -> En Proceso -> Resolución).

### 🎯 Enfoque de la Solución
- ✅ **Gestión de Roles (RBAC):** Privilegios diferenciados entre Solicitantes, Especialistas y Administradores.
- ✅ **Flujo de Estados Acoplado al Negocio:** Las transiciones de estados del ticket están avaladas por reglas de negocio en la capa Domain.
- ✅ **Seguridad Endpoint:** Uso riguroso de roles vía tokens JWT limitados en tiempo.

---

## 🏗️ Anatomía de la Arquitectura

Se ha implementado el estándar por excelencia de desarrollo moderno en .NET: **Clean Architecture**.

```text
📦 Tickets
 ┣ ⚙️ Tickets.API          
 ┣ 🧠 Tickets.Application  
 ┣ 🏛️ Tickets.Domain       
 ┣ 💾 Tickets.Infrastructure
 ┗ 💻 Tickets.Frontend     
```
*Aislamiento perfecto: La API y la Infraestructura dependen del Application, y Application depende únicamente del Domain.*

---

## 🚀 Guía de Pruebas

Para revisar el entorno en tu máquina local:

1. **Migrar la Capa de Infraestructura:**
   ```bash
   dotnet ef database update --project Tickets.Infrastructure --startup-project Tickets.API
   ```
2. **Correr el Host API:**
   ```bash
   cd Tickets.API && dotnet run
   ```
3. **Correr el Portar Frontend:**
   ```bash
   cd Tickets.Frontend && dotnet run
   ```
