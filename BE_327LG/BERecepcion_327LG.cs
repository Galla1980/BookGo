namespace BE_327LG;

public sealed record BERecepcion_327LG(string NumeroOrden, IReadOnlyList<BERecepcionDetalle_327LG> Detalles);
