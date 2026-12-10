# PoliMusic · WebService SOAP + XML y Web API REST + XML (V4)

**Laboratorios WebAv-IIB-01 (SOAP + XML) y WebAv-IIB-02 (REST + XML) — Aplicaciones Web Avanzadas**

Descomposición de la aplicación monolítica PoliMusic en tres proyectos sobre **.NET Framework 4.8**:

| Proyecto | Rol |
|---|---|
| `WebServicePoliMusicV4` | Proveedor: WebService ASMX (SOAP + XML) |
| `WebApiPoliMusicRestXMLV4` | Proveedor: Web API REST + XML |
| `WebAppPoliMusicV4` | Consumidor: aplicación Web ASP.NET WebForms |

Ambos backends exponen las operaciones CRUD de la tabla `TBL_SONG`; la aplicación Web consume el WebService mediante la referencia `ServiceReferenceSong` y la Web API mediante `HttpClient`.

---

## 1. Estructura

```
WebAppPoliMusicV4_ASPX_ASMX_F4.8/
├─ WebServicePoliMusicV4/              (proveedor SOAP)
│  ├─ Entities/Song.cs                  Id, Name, Path, Plays
│  ├─ WebServiceSong.asmx               Servicio Web
│  ├─ WebServiceSong.asmx.cs            ReadDataSet, Read, Create, Update, Delete
│  ├─ Default.aspx                      Redirige a WebServiceSong.asmx
│  ├─ Web.config                        Cadena de conexión BDD_PoliMusic
│  └─ WebServicePoliMusicV4.csproj
├─ WebApiPoliMusicRestXMLV4/           (proveedor REST)
│  ├─ Models/Song.cs                    DTO de la canción
│  ├─ Repositories/SongRepository.cs    CRUD con ADO.NET (sin ORM)
│  ├─ Controllers/SongController.cs     GET / POST / PUT / DELETE
│  ├─ Areas/HelpPage/                   Documentación automática de la API
│  ├─ App_Start/WebApiConfig.cs         Ruta api/{controller}/{id}
│  ├─ Views/Home/Index.cshtml           Inicio de la API
│  ├─ Web.config                        Cadena de conexión BDD_PoliMusic
│  └─ WebApiPoliMusicRestXMLV4.csproj
└─ WebAppPoliMusicV4/                  (consumidor)
   ├─ Site.Master                       Barra: PoliMusic · KevinLlugcha + opción Song
   ├─ Default.aspx                      Inicio
   ├─ Models/SongModel.cs               DTO para deserializar el JSON de la API
   ├─ Song.aspx                         3 GridView: REST, SOAP simple y SOAP con reproductor
   ├─ Song.aspx.cs                      Invoca la Web API (HttpClient) y el WebService (SOAP)
   ├─ Service References/
   │  └─ ServiceReferenceSong/Reference.cs   Proxy SOAP generado
   ├─ Content/                          Bootstrap, Site.css, Song.css
   ├─ Scripts/                          bootstrap.bundle.min.js
   ├─ SongFiles/                        MP3 de las canciones
   ├─ PlaylistImages/ UserImages/ AlbumImages/ ArtistImages/
   ├─ Web.config                        Endpoint SOAP + appSetting ApiSongUrl
   └─ WebAppPoliMusicV4.csproj
```

---

## 2. Backend SOAP — WebServicePoliMusicV4

Clase `WebServiceSong` (`WebServiceSong.asmx`), namespace `http://tempuri.org/`:

| Método | Descripción |
|---|---|
| `DataSet ReadDataSet()` | Devuelve toda la tabla `TBL_SONG` como `DataSet` |
| `List<Song> Read()` | Devuelve la lista tipada de canciones |
| `int Create(string name, string path)` | Inserta una canción |
| `int Update(int idSong, string name, string path)` | Actualiza una canción |
| `int Delete(int idSong)` | Elimina una canción |

Cadena de conexión (`Web.config`):

```xml
<add name="BDD_PoliMusicConnectionString"
     connectionString="Data Source=localhost;Initial Catalog=BDD_PoliMusic;User ID=usr_polimusic;Password=Politecnica1"
     providerName="System.Data.SqlClient"/>
```

Al ejecutar el proyecto se abre la ayuda del servicio y se puede consultar el WSDL:

```
http://localhost:52320/WebServiceSong.asmx
http://localhost:52320/WebServiceSong.asmx?WSDL
```

---

## 3. Backend REST — WebApiPoliMusicRestXMLV4

Web API 2.2 (`Microsoft.AspNet.WebApi` 5.2.9) con documentación **HelpPage** y acceso a datos con `SqlConnection` / `SqlCommand` (sin Entity Framework).

### Endpoints

| Verbo | Ruta | Descripción |
|---|---|---|
| `GET` | `/api/song` | Devuelve todas las canciones |
| `GET` | `/api/song/{id}` | Devuelve una canción o `404` |
| `POST` | `/api/song` | Inserta una canción (`201 Created`) |
| `PUT` | `/api/song/{id}` | Actualiza una canción (`204 No Content`) |
| `DELETE` | `/api/song/{id}` | Elimina una canción (`200 OK` o `404`) |

### Formatos

La API negocia el contenido automáticamente:

- **JSON** por defecto (lo usa la aplicación Web).
- **XML** cuando se envía `Accept: application/xml`.

```powershell
# JSON
curl.exe http://localhost:52322/api/song

# XML
curl.exe -H "Accept: application/xml" http://localhost:52322/api/song
```

### Documentación "API"

```
http://localhost:52322/                 Inicio de la API
http://localhost:52322/Help             Documentación de los endpoints
```

La página muestra el nombre **PoliMusic · Kevin Llugcha** y los recursos `GET/POST/PUT/DELETE api/Song`.

### Ejemplo de creación con Postman

```http
POST http://localhost:52322/api/song
Content-Type: application/json

{
  "Name": "Nueva canción",
  "Path": "~/songFiles/nueva-cancion.mp3",
  "Plays": 0
}
```

---

## 4. Frontend — WebAppPoliMusicV4

`Song.aspx` contiene ahora los **tres GridView** del laboratorio, en este orden:

1. `gridViewSongRestXml`: consume la Web API REST (`GET /api/song`) de forma asíncrona.
2. `gridViewSong`: `AutoGenerateColumns="True"`, alimentado con `Read()` (SOAP).
3. `gridViewSong1`: columnas `Id`, `Song Name` y `Song File` con reproductor `<audio>` HTML5, alimentado con `ReadDataSet()` (SOAP).

La página declara `Async="true"` y el código de consumo REST es:

```csharp
private async Task LoadSongsRestXml()
{
    string apiSongUrl = ConfigurationManager.AppSettings["ApiSongUrl"].ToString();
    using (HttpClient client = new HttpClient())
    {
        HttpResponseMessage response = await client.GetAsync(apiSongUrl);
        response.EnsureSuccessStatusCode();
        string json = await response.Content.ReadAsStringAsync();
        var songs = JsonConvert.DeserializeObject<List<SongModel>>(json);
        gridViewSongRestXml.DataSource = songs;
        gridViewSongRestXml.DataBind();
    }
}
```

Configuración en `Web.config` del consumidor:

```xml
<appSettings>
  <add key="ApiSongUrl" value="http://localhost:52322/api/song"/>
</appSettings>
```

> El `src` del `<audio>` usa `ResolveUrl(...)` para que las rutas `~/songFiles/...` guardadas en la base de datos se resuelvan correctamente en el navegador. Sin esto, el reproductor recibiría la ruta literal con `~/`.

`Site.Master` muestra el nombre de la aplicación **PoliMusic · KevinLlugcha** y la opción **Song** del menú.

---

## 5. Cómo ejecutar en Visual Studio

Los tres proyectos deben estar en ejecución al mismo tiempo. La forma más cómoda es configurar **varios proyectos de inicio**:

1. Abrir `SlnAppPoliMusic.slnx`.
2. Clic derecho en la solución → **Propiedades** → **Proyecto de inicio**.
3. Seleccionar **Varios proyectos de inicio** y poner en **Iniciar**:
   - `WebServicePoliMusicV4` (puerto 52320)
   - `WebApiPoliMusicRestXMLV4` (puerto 52322)
   - `WebAppPoliMusicV4` (puerto 52321)
4. Ejecutar con **F5** y abrir `http://localhost:52321/Song.aspx`.

> Los tres proyectos usan puertos fijos: **52320** (SOAP), **52322** (REST) y **52321** (aplicación). El `Web.config` del consumidor apunta al SOAP en `http://localhost:52320/WebServiceSong.asmx` y al REST en `http://localhost:52322/api/song`.

### Alternativa con IIS Express

```powershell
# Backend SOAP
& "C:\Program Files\IIS Express\iisexpress.exe" `
  /path:"$PWD\WebAppPoliMusicV4_ASPX_ASMX_F4.8\WebServicePoliMusicV4" /port:52320 /systray:false

# Backend REST (en otra terminal)
& "C:\Program Files\IIS Express\iisexpress.exe" `
  /path:"$PWD\WebAppPoliMusicV4_ASPX_ASMX_F4.8\WebApiPoliMusicRestXMLV4" /port:52322 /systray:false

# Frontend (en otra terminal)
& "C:\Program Files\IIS Express\iisexpress.exe" `
  /path:"$PWD\WebAppPoliMusicV4_ASPX_ASMX_F4.8\WebAppPoliMusicV4" /port:52321 /systray:false
```

---

## 6. Pruebas

### SOAP con SoapUI

1. Crear un proyecto SOAP con el WSDL `http://localhost:52320/WebServiceSong.asmx?WSDL`.
2. Invocar `ReadDataSet` o `Read`.
3. Verificar que la respuesta SOAP incluya las 5 canciones de `TBL_SONG`.

Consulta SOAP de ejemplo:

```http
POST /WebServiceSong.asmx HTTP/1.1
Host: localhost
Content-Type: text/xml; charset=utf-8
SOAPAction: "http://tempuri.org/ReadDataSet"

<?xml version="1.0" encoding="utf-8"?>
<soap:Envelope xmlns:xsi="http://www.w3.org/2001/XMLSchema-instance"
               xmlns:xsd="http://www.w3.org/2001/XMLSchema"
               xmlns:soap="http://schemas.xmlsoap.org/soap/envelope/">
  <soap:Body>
    <ReadDataSet xmlns="http://tempuri.org/" />
  </soap:Body>
</soap:Envelope>
```

### REST con Postman o curl

```powershell
# Listar
curl.exe http://localhost:52322/api/song

# Consultar una canción
curl.exe http://localhost:52322/api/song/1

# Crear
curl.exe -X POST http://localhost:52322/api/song `
  -H "Content-Type: application/json" `
  -d '{\"Name\":\"Prueba\",\"Path\":\"~/songFiles/prueba.mp3\",\"Plays\":0}'

# Actualizar
curl.exe -X PUT http://localhost:52322/api/song/6 `
  -H "Content-Type: application/json" `
  -d '{\"Id\":6,\"Name\":\"Prueba editada\",\"Path\":\"~/songFiles/prueba.mp3\",\"Plays\":7}'

# Eliminar
curl.exe -X DELETE http://localhost:52322/api/song/6
```

---

## 7. Entregable

- **Laboratorio 01 (SOAP):** captura de la pantalla **Song** consumiendo el WebService SOAP, con el nombre y apellido del estudiante.
- **Laboratorio 02 (REST):** captura de la página **Song** mostrando los tres GridView y captura de la página de documentación **API** (`http://localhost:52322/Help`), donde se visualice **PoliMusic · Kevin Llugcha**.
- Comprimir el código fuente eliminando las carpetas `bin`, `obj`, `SongFiles`, `PlaylistImages`, `UserImages` (según lo indicado en cada laboratorio).
- Subir los cambios a GitHub.

Las capturas de referencia del primer laboratorio se guardan en:

```
C:\Users\WebAvanzadas\Downloads\Capturas_LabWebAv-IIB-01-WebService-SOAP-XML\
```
