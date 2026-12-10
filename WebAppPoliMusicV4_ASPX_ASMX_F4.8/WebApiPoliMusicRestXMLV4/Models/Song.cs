using System;

namespace WebApiPoliMusicRestXMLV4.Models
{
    /// <summary>
    /// Modelo que representa una canción de la tabla TBL_SONG.
    /// </summary>
    public class Song
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Path { get; set; }
        public int? Plays { get; set; }
    }
}
