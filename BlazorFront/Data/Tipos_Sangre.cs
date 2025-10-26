using System.Text.Json.Serialization;

public class TipoSangre
    {
        [JsonPropertyName("id_tipo_sangre")]
        public int? id_tipo_sangre { get; set; }

        [JsonPropertyName("sangre")]
        public string? sangre { get; set; }
    }