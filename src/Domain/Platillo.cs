namespace FOOD_CAMPUS.src.Domain;

public class Platillo
{
    public int IdPlatillo { get; set; }
    public int IdRestaurante { get; set; }
    public required string Nombre { get; set; }
    public decimal Precio { get; set; }
}
