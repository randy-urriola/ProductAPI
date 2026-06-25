# Proyecto ProductAPI: Backend + Frontend + Docker

Este proyecto incluye un **backend en ASP.NET Core**, un **frontend en Next.js/React** y un archivo `docker-compose.yml` para levantar todo el entorno fácilmente.

---

## 🚀 Requisitos previos

- [Docker Desktop](https://www.docker.com/products/docker-desktop) instalado y corriendo.
- [Git](https://git-scm.com/) para clonar el repositorio.

---

## 📦 Instalación

1. Clonar el repositorio:

   ```bash
   git clone https://github.com/randy-urriola/ProductAPI.git
   cd ProductAPI
   ```

2. Levantar los servicios con Docker y construir las imágenes:
   ```bash
     docker compose up -d --build
   ```
   Esto construirá las imágenes del backend y frontend, y levantará también la base de datos SQL Server.

## 🌐 Servicios disponibles

- **Frontend (Next.js/React)**  
  URL: http://localhost:3001  
  Interfaz gráfica que consume la API.

- **Backend (API ASP.NET Core)**  
  URL: http://localhost:5119/swagger  
  Aquí puedes probar los endpoints (GET, POST, etc.).

- **Base de datos (SQL Server)**  
  Host: localhost,1444  
  Usuario: sa  
  Password: YourPassword123!  
  Base: ProductDb

## 📊 Datos iniciales

Cuenta con datos iniciales tanto de productos como usuarios, si quiere probar los usuarios aquí están las credenciales:
| Usuarios | Contraseña |
|---|---|
| admin | admin123 |
| tester | test123 |

Nota: No es necesario usarlos ya que puedes crear usuarios y entrar con esas nuevas credenciales.

## 🛠️ Comandos útiles

- Levantar servicios

```bash
     docker compose up -d
```

- Reconstruir imágenes con cambios

```bash
     docker compose up -d --build
```

- Detener contenedores sin borrarlos

```bash
     docker compose stop
```

- Eliminar contenedores (manteniendo datos)

```bash
    docker compose down
```

- Eliminar todo (incluyendo datos)

```bash
     docker compose down -v
```
