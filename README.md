# AppGestorTecnologia (.NET 10 MAUI)

Aplicacion movil para gestion de inventario de productos de tecnologia.

- App de ventas (web): https://gestorventas-is6a.onrender.com
- API: https://apiventas-zq0n.onrender.com/dashboard
- Base API usada por la app: `https://apiventas-zq0n.onrender.com/`

## Reglas de acceso por rol

- **App movil (este proyecto MAUI):** solo permite iniciar sesion al rol **Vendedor**.
- **Web:** pensada para **Administrador**.

Si intentas entrar en movil con un usuario Administrador, la app bloquea el acceso.

## Requisitos

- macOS
- `.NET SDK 10` (ejemplo: `10.0.103`)
- Workload MAUI instalado (`dotnet workload install maui`)
- Java 17
- Android SDK (platform-tools + cmdline-tools)
- ADB disponible en terminal

### Variables de entorno recomendadas (zsh)

```bash
export JAVA_HOME=$(/usr/libexec/java_home -v 17)
export PATH="$JAVA_HOME/bin:$PATH"

export ANDROID_HOME="$HOME/Library/Android/sdk"
export ANDROID_SDK_ROOT="$ANDROID_HOME"
export PATH="$ANDROID_HOME/platform-tools:$PATH"
export PATH="$ANDROID_HOME/cmdline-tools/latest/bin:$PATH"
```

Aplica cambios:

```bash
source ~/.zprofile
```

## Ejecutar en Android (paso a paso)

### Opcion A: Emulador Android

1. Abre Android Studio y crea/inicia un emulador desde **Device Manager**.
2. Verifica dispositivo:

```bash
adb devices
```

3. En la carpeta del proyecto, restaura y compila:

```bash
dotnet restore
dotnet build -f net10.0-android
```

4. Instala APK de debug en el emulador:

```bash
adb install -r bin/Debug/net10.0-android/com.companyname.appgestortecnologia-Signed.apk
```

5. Abre la app en el emulador.
6. Inicia sesion con un vendedor activo (ejemplo actual en la API: `Vendedor Demo`).

### Opcion B: Telefono Android fisico

1. Activa **Opciones de desarrollador** y **Depuracion USB** en tu telefono.
2. Conecta por USB y acepta la huella RSA.
3. Verifica conexion:

```bash
adb devices
```

4. Compila e instala:

```bash
dotnet build -f net10.0-android
adb install -r bin/Debug/net10.0-android/com.companyname.appgestortecnologia-Signed.apk
```

## Generar APK/AAB Release

```bash
dotnet publish -f net10.0-android -c Release
```

Artefactos generados (actualmente):

- `bin/Release/net10.0-android/com.companyname.appgestortecnologia-Signed.apk`
- `bin/Release/net10.0-android/com.companyname.appgestortecnologia-Signed.aab`
- `bin/Release/net10.0-android/publish/com.companyname.appgestortecnologia-Signed.apk`
- `bin/Release/net10.0-android/publish/com.companyname.appgestortecnologia-Signed.aab`

## Configuracion de API

La URL base esta en:

- `MauiProgram.cs`

Si cambias de servidor, actualiza esta parte:

```csharp
builder.Services.AddSingleton(new HttpClient
{
    BaseAddress = new Uri("https://apiventas-zq0n.onrender.com/")
});
```

## Flujo funcional actual

1. Pantalla de login solicita solo nombre de usuario.
2. Se hace `POST /api/auth/login`.
3. Si el rol no es `Vendedor`, se bloquea acceso.
4. Si es `Vendedor`, se carga inventario con `GET /api/productos` usando Bearer token.
5. El vendedor selecciona producto + cantidad y ejecuta venta desde el panel movil.
6. Se descuenta stock en API y se genera ticket en pantalla.
7. El ticket se puede guardar como PDF en `Descargas/GestorTecnologia`.

## Funcionalidades nuevas (vendedor)

- UI renovada con estilo visual similar al dashboard web (gradientes, tarjetas y animaciones).
- Venta rapida desde movil con calculo de total en tiempo real.
- Actualizacion de inventario al vender (descuento de stock).
- Ticket de venta con folio, fecha, vendedor, producto, total y stock antes/despues.
- Exportacion de ticket a PDF en Android (carpeta de descargas).
- Icono de aplicacion personalizado.

## Nota tecnica de API (importante)

Actualmente la API no expone un endpoint de venta para rol vendedor.
Por eso la app aplica un fallback temporal para descontar stock:

- Si el token de vendedor no puede hacer `PATCH /api/productos/:id/stock`, la app obtiene token de un usuario admin de servicio y aplica el patch.

Recomendacion backend:

- Crear `POST /api/ventas` autorizado para vendedor que registre venta y descuente stock en una sola operacion atomica.

## Estructura principal

- `Pages/LoginPage.xaml` / `Pages/LoginPage.xaml.cs`
- `Pages/ProductosPage.xaml` / `Pages/ProductosPage.xaml.cs`
- `Services/ApiService.cs`
- `Services/SessionState.cs`
- `Models/`

## Problemas comunes

- `adb: command not found`
  - Revisa `ANDROID_HOME` y `PATH`.
- Error de login
  - Verifica que el usuario exista y tenga status activo en la API.
- Acceso denegado en movil
  - El usuario no es `Vendedor`.
- Falla de conexion a API
  - Verifica internet y que `https://apiventas-zq0n.onrender.com/` este disponible.

## Subir a GitHub

Si todavia no es repositorio Git:

```bash
git init
git add .
git commit -m "feat: app MAUI conectada a API con acceso solo vendedor"
git branch -M main
git remote add origin https://github.com/TU_USUARIO/TU_REPO.git
git push -u origin main
```

Si ya tienes repo inicializado:

```bash
git add .
git commit -m "docs: agrega README y guia de instalacion Android"
git push
```

## Nota

Este proyecto compila en:

- `net10.0-android`
- `net10.0-ios`
- `net10.0-maccatalyst`

Para el objetivo de este README, se documenta el flujo Android completo.
