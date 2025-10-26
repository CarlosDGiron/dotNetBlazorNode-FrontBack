using System.Text.Json.Serialization;
public class Estudiante
{
    [JsonPropertyName("id_estudiante")]
    public Int32? id_estudiante { get; set; }

    [JsonPropertyName("carnet")]
    public string? carnet { get; set; }
    [JsonPropertyName("nombres")]
    public string? nombres
    { get; set; }
    [JsonPropertyName("apellidos")]
    public string? apellidos
    { get; set; }
    [JsonPropertyName("direccion")]
    public string? direccion
    { get; set; }
    [JsonPropertyName("telefono")]
    public Int32? telefono
    { get; set; }
    [JsonPropertyName("correo_electronico")]
    public string? correo_electronico
    { get; set; }
    [JsonPropertyName("id_tipo_sangre")]
    public Int32? id_tipo_sangre
    { get; set; }
    [JsonPropertyName("fecha_nacimiento")]
    public DateTime? fecha_nacimiento
    { get; set; }
}