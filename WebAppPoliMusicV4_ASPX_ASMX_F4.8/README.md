# PoliMusic · WebService SOAP + XML (V4)

**Laboratorio WebAv-IIB-01 — Aplicaciones Web Avanzadas**

Descomposición de la aplicación monolítica PoliMusic en dos proyectos sobre **.NET Framework 4.8**:

| Proyecto | Rol |
|---|---|
| `WebServicePoliMusicV4` | Proveedor: WebService ASMX (SOAP + XML) |
| `WebAppPoliMusicV4` | Consumidor: aplicación Web ASP.NET WebForms |

El WebService expone las operaciones CRUD de la tabla `TBL_SONG` y la aplicación Web las consume mediante la referencia de servicio `ServiceReferenceSong`.

---

## 1. Estructura

```
WebAppPoliMusicV4_ASPX_ASMX_F4.8/
├─ WebServicePoliMusicV4/               (proveedor)
│  ├─ Entities/Song.cs                   Id, Name, Path, Plays
│  ├─ WebServiceSong.asmx                Servicio Web
│  ├─ WebServiceSong.asmx.cs             ReadDataSet, Read, Create, Update, Delete
│  ├─ Default.aspx                       Redirige a WebServiceSong.asmx
│  ├─ Web.config                         Cadena de conexión BDD_PoliMusic
│  └─ WebServicePoliMusicV4.csproj
└─ WebAppPoliMusicV4/                    (consumidor)
   ├─ Site.Master                        Barra: PoliMusic · KevinLlugcha + opción Song
   ├─ Default.aspx                       Inicio
   ├─ Song.aspx                          GridView simple + GridView con reproductor
   ├─ Song.aspx.cs                       Invoca WebServiceSongSoapClient
   ├─ Service References/
   │  └─ ServiceReferenceSong/Reference.cs   Proxy SOAP generado
   ├─ Content/                           Bootstrap, Site.css, Song.css
   ├─ Scripts/                           bootstrap.bundle.min.js
   ├─ SongFiles/                         MP3 de las canciones
   ├─ PlaylistImages/ UserImages/ AlbumImages/ ArtistImages/
   ├─ Web.config                         Endpoint SOAP
   └─ WebAppPoliMusicV4.csproj
```

---

## 2. Backend — WebServicePoliMusicV4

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

## 3. Frontend — WebAppPoliMusicV4

`Song.aspx` contiene los dos GridView del taller:

1. `gridViewSong`: `AutoGenerateColumns="True"`, alimentado con `Read()`.
2. `gridViewSong1`: columnas `Id`, `Song Name` y `Song File` con reproductor `<audio>` HTML5, alimentado con `ReadDataSet()`.

Código de consumo (igual al laboratorio):

```csharp
ServiceReferenceSong.Song[] songs = new ServiceReferenceSong.WebServiceSongSoapClient().Read();
DataTable dtSong = new ServiceReferenceSong.WebServiceSongSoapClient().ReadDataSet().Tables[0];
```

> El `src` del `<audio>` usa `ResolveUrl(...)` para que las rutas `~/songFiles/...` guardadas en la base de datos se resuelvan correctamente en el navegador. Sin esto, el reproductor recibiría la ruta literal con `~/`.

`Site.Master` muestra el nombre de la aplicación **PoliMusic · KevinLlugcha** y agregó la opción **Song** al menú.

---

## 4. Cómo ejecutar en Visual Studio

1. Abrir `SlnAppPoliMusic.slnx`.
2. Clic derecho en **`WebServicePoliMusicV4`** → *Establecer como proyecto de inicio*.
3. Ejecutar **sin depuración** (Ctrl + F5). Se abre `http://localhost:52320/WebServiceSong.asmx`.
4. Clic derecho en **`WebAppPoliMusicV4`** → *Establecer como proyecto de inicio*.
5. Ejecutar **con depuración** (F5). Se abre `http://localhost:52321/`.
6. Ir a la opción **Song** del menú.

> Los dos proyectos usan puertos fijos: **52320** (servicio) y **52321** (aplicación). El endpoint del `Web.config` del consumidor apunta a `http://localhost:52320/WebServiceSong.asmx`.

### Alternativa con IIS Express

```powershell
# Backend
& "C:\Program Files\IIS Express\iisexpress.exe" `
  /path:"$PWD\WebAppPoliMusicV4_ASPX_ASMX_F4.8\WebServicePoliMusicV4" /port:52320 /systray:false

# Frontend (en otra terminal)
& "C:\Program Files\IIS Express\iisexpress.exe" `
  /path:"$PWD\WebAppPoliMusicV4_ASPX_ASMX_F4.8\WebAppPoliMusicV4" /port:52321 /systray:false
```

---

## 5. Prueba con SoapUI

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

---

## 6. Entregable

- Comprimir el código fuente **eliminando** las carpetas `bin`, `obj`, `SongFiles`, `PlaylistImages`, `UserImages`.
- Adjuntar la captura PNG de la pantalla **Song** consumiendo el WebService, donde se visualice el nombre y apellido del estudiante.
- Subir los cambios a GitHub.

Las capturas de referencia se guardan en:

```
C:\Users\WebAvanzadas\Downloads\Capturas_LabWebAv-IIB-01-WebService-SOAP-XML\
```
