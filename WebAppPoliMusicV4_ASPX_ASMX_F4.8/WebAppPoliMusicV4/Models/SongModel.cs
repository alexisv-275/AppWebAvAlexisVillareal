using System.Collections.Generic;
using System.Xml.Serialization;

namespace WebAppPoliMusicV4.Models
{
    [XmlType("Song")]
    public class SongModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Path { get; set; }
        public int? Plays { get; set; }
    }
    [XmlRoot("ArrayOfSong")]
    public class SongCollection : List<SongModel> { }}