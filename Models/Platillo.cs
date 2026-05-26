namespace RestauranteWebTH.Models
{
    public class Platillo
    {
        public int Id { get; set; }

        public string Nombre { get; set; }

        public string Descripcion { get; set; }

        public decimal Precio { get; set; }

        public int CategoriaId { get; set; }

        public bool Disponible { get; set; }
    }
}