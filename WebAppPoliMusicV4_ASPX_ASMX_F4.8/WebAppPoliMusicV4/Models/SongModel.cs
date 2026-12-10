namespace WebAppPoliMusicV4.Models
{
    /// <summary>
    /// Modelo que representa una canción recibida desde la Web API REST + XML.
    /// Debe tener la misma definición que la clase Song del proyecto WebApiPoliMusicRestXMLV4.
    /// </summary>
    public class SongModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Path { get; set; }
        public int? Plays { get; set; }
    }
}
