# Keyword Organizer

Angular frontend and ASP.NET Core host for the keyword organizer. Existing projects are stored in browser local storage under the same `keywords` key; keep the same browser origin to reuse that data.

## Build and run

Requires Node.js 24 LTS (or a supported Angular 22 Node.js version) and the .NET 10 SDK.

```sh
npm ci
npm test
npm run build
dotnet run --urls http://localhost:5000
```

Open http://localhost:5000/. The web host serves the Angular build from `wwwroot` and the existing endpoints `/api/hello` and `/api/values`. For frontend-only development, run `npm start` and open http://localhost:4200/.

## Publish or run in Docker

Run `npm run build` before `dotnet publish -c Release`. The Docker build compiles both parts from source:

```sh
docker build -t keyword-organizer .
docker run --rm -p 8080:8080 keyword-organizer
```

Generated web bundles and .NET build outputs are not checked in.
