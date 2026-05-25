# OcelotGateway

A minimal demo of an Ocelot API Gateway routing to two ASP.NET Core microservices, with aggregated Swagger UI.

## Stack

- .NET 10 (Web)
- [Ocelot](https://github.com/ThreeMammals/Ocelot) 24.1.0 + `Ocelot.Provider.Polly`
- [MMLib.SwaggerForOcelot](https://github.com/Burgyn/MMLib.SwaggerForOcelot) 10.0.2

## Services

| Project       | Port | Upstream prefix | Sample route          |
| ------------- | ---- | --------------- | --------------------- |
| `Gateway.API` | 5000 | —               | —                     |
| `Blog.API`    | 5001 | `/b/{*}`        | `GET /b/api/blogs`    |
| `User.API`    | 5002 | `/u/{*}`        | `GET /u/api/users`    |

Gateway routes are defined in `src/Gateway/Gateway.API/Routes/`:
- `ocelot.blog.json` — proxy to Blog service
- `ocelot.user.json` — proxy to User service
- `ocelot.SwaggerEndPoints.json` — Swagger aggregation config

## Run

Open three terminals (or use VS multi-startup):

```bash
dotnet run --project src/User/User.API
dotnet run --project src/Blog/Blog.API
dotnet run --project src/Gateway/Gateway.API
```

Then open:
- Gateway Swagger UI: http://localhost:5000/swagger
- Blog via gateway:   http://localhost:5000/b/api/blogs
- User via gateway:   http://localhost:5000/u/api/users

## Structure

```
src/
├── OcelotGateway.slnx
├── Gateway/Gateway.API/   # Ocelot reverse proxy + Swagger aggregator
├── Blog/Blog.API/         # Sample blog microservice
└── User/User.API/         # Sample user microservice
```
