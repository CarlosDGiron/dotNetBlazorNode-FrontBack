using System.ComponentModel.DataAnnotations;
namespace ApiEstudiantes.Models;

public class Estudiantes
{
    [Key]
    public Int32 id_estudiante
    { get; set; }
    required
    public string carnet
    { get; set; }
    required
    public string nombres
    { get; set; }
    required
    public string apellidos
    { get; set; }
    required
    public string direccion
    { get; set; }
    required
    public Int32 telefono
    { get; set; }
    required
    public string correo_electronico
    { get; set; }
    required
    public Int32 id_tipo_sangre
    { get; set; }
    required
    public DateTime fecha_nacimiento
    { get; set; }
}