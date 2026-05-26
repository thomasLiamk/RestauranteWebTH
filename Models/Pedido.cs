namespace RestauranteWebTH.Models
{
    public class Pedido
    {
        public int Id { get; set; }

        public int ClienteId { get; set; }

        public int ProductoApiId { get; set; }

        public string NombrePlatillo { get; set; }

        public int Cantidad { get; set; }

        public decimal Precio { get; set; }

        public decimal Total { get; set; }

        public DateTime Fecha { get; set; }
            = DateTime.Now;
    }
}