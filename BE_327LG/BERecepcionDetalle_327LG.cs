namespace BE_327LG;

public sealed record BERecepcionDetalle_327LG(string Isbn, int Cantidad);

public sealed record SaldoRecepcion(string Isbn, string Titulo, int Pedida, int Recibida)
{
    public int Pendiente => Pedida - Recibida;
}
