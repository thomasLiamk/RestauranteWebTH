using System.ComponentModel.DataAnnotations;

namespace RestauranteWebTH.Models
{
    public class Cliente
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Nombre obligatorio")]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "Teléfono obligatorio")]
        public string Telefono { get; set; }

        [Required(ErrorMessage = "Email obligatorio")]
        public string Email { get; set; }

        public DateTime FechaRegistro { get; set; }
            = DateTime.Now;
    }
}