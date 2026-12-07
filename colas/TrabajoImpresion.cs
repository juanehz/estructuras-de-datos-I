/// <summary>Datos de una solicitud de impresión.</summary>
public class TrabajoImpresion
{
    // Solo lectura: una vez creado el trabajo, sus datos no cambian.
    public int Codigo { get; }
    public string Usuario { get; }
    public string Documento { get; }
    public int Paginas { get; }

    // Constructor: inicializa los datos del trabajo.
    public TrabajoImpresion(int codigo, string usuario, string documento, int paginas)
    {
        Codigo = codigo;
        Usuario = usuario;
        Documento = documento;
        Paginas = paginas;
    }

    // Texto que se muestra al imprimir el trabajo en consola.
    public override string ToString()
    {
        return $"Trabajo {Codigo} | {Usuario} | {Documento} | {Paginas} páginas";
    }
}
