# Campeonato de fútbol

La solución contiene `ApiCampeonato` (REST, SQL Server, EF Core, JWT y Swagger) y `MvcCampeonato` (cliente MVC mediante `HttpClient`). La API concentra la persistencia y reglas: fixture de ida/vuelta, resultado único, y posiciones calculadas desde partidos finalizados.

## Ejecución

1. Ejecute `database/BDCampeonato.sql` en SQL Server y configure `ConnectionStrings:Campeonato` y `Jwt` en `ApiCampeonato/appsettings.json`.
2. Publique la API con `dotnet publish ApiCampeonato -c Release` y establezca las mismas variables en el hosting.
3. Configure `Api:BaseUrl` en `MvcCampeonato/appsettings.json` con la URL pública y ejecute el MVC.

La especificación OpenAPI queda disponible en `/openapi/v1.json`. Los endpoints administrativos requieren un JWT con rol `Administrador`; los de lectura permiten la consulta pública.

## Despliegue en Render

El repositorio incluye `render.yaml` y Dockerfiles separados. En Render elija **New > Blueprint**, conecte este repositorio y complete los secretos solicitados:

- `ConnectionStrings__Campeonato`: cadena de conexión de Azure SQL Server.
- `Jwt__Key`: clave larga y secreta (Render puede generarla para la API).
- `Api__BaseUrl`: URL pública de la API terminada en `/`, por ejemplo `https://api-campeonato.onrender.com/`.

Antes del primer despliegue, ejecute `database/BDCampeonato.sql` en la base Azure SQL. Luego registre los usuarios de prueba en esa base; el rol debe ser `Administrador` o `Usuario`.

## Ejecución local

Ejecute `database/BDCampeonato.sql` desde SSMS en la instancia SQL Server local. En dos terminales distintas ejecute `dotnet run --project ApiCampeonato` y `dotnet run --project MvcCampeonato`. La API queda en `http://localhost:5071/openapi/v1.json` y el MVC en `http://localhost:5076`. El usuario de prueba es `admin@campeonato.local` con contraseña `Admin123*`.
