# StockBreak

Guia simple para levantar el proyecto en local.

## Estructura

- `BackEnd/StockBreak`: API en .NET
- `FrontEnd/stockbreak-app`: aplicacion Angular

## Requisitos

Instala estas herramientas antes de empezar:

- .NET SDK 10 (o la version compatible con `net10.0`)
- Node.js LTS (recomendado 20.x o superior)
- npm (viene con Node.js)
- SQL Server LocalDB o SQL Server Express

## 1) Clonar el repositorio

```bash
git clone https://github.com/JDavidPC/StockBreak.git
cd StockBreak
```

## 2) Levantar el BackEnd

Abre una terminal en la carpeta del backend:

```bash
cd BackEnd/StockBreak
```

Restaura paquetes:

```bash
dotnet restore
```

Aplica migraciones (crea la base de datos):

```bash
dotnet ef database update
```

Si no tienes instalado Entity Framework CLI:

```bash
dotnet tool install --global dotnet-ef
```

Ejecuta la API:

```bash
dotnet run
```

La API queda disponible en una URL como:

- `https://localhost:xxxx`
- `http://localhost:xxxx`

Puedes revisar `Properties/launchSettings.json` para ver los puertos exactos.

## 3) Levantar el FrontEnd

Abre otra terminal en la carpeta del frontend:

```bash
cd FrontEnd/stockbreak-app
```

Instala dependencias:

```bash
npm install
```

Ejecuta Angular:

```bash
npm start
```

Normalmente abre en:

- `http://localhost:4200`

## 4) Orden recomendado de arranque

1. Inicia primero el BackEnd con `dotnet run`.
2. Luego inicia el FrontEnd con `npm start`.
3. Abre la app en el navegador y prueba el flujo de inventario/ordenes.

## Problemas comunes

### Error al aplicar migraciones

- Verifica que la cadena de conexion en `BackEnd/StockBreak/appsettings.json` sea valida.
- Asegura que SQL Server LocalDB/Express este instalado y corriendo.

### El FrontEnd no se conecta al BackEnd

- Verifica que el BackEnd este corriendo.
- Revisa `FrontEnd/stockbreak-app/proxy.conf.json` y confirma que apunte al puerto correcto del API.

### Puerto en uso

- Cambia el puerto en `BackEnd/StockBreak/Properties/launchSettings.json` o cierra el proceso que lo esta usando.

## Comandos utiles

BackEnd:

```bash
cd BackEnd/StockBreak
dotnet restore
dotnet ef database update
dotnet run
```

FrontEnd:

```bash
cd FrontEnd/stockbreak-app
npm install
npm start
```
