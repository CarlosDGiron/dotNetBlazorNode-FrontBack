using System.ComponentModel.DataAnnotations;
namespace ApiEstudiantes.Controllers;

public class Tipos_sangre
{
   [Key]
   public Int32 id_tipo_sangre
    { get; set; }
    required
    public string sangre
    { get; set; }
}   