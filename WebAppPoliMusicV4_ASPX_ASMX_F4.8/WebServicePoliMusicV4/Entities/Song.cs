using System;

namespace WebServicePoliMusicV4.Entities
{
    /// <summary>
    /// Entidad que representa una canción de la tabla TBL_SONG.
    /// Se expone públicamente para que viaje dentro del mensaje SOAP.
    /// </summary>
    public class Song
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Path { get; set; }
        public int? Plays { get; set; }
    }
}
