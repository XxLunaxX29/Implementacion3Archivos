using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

public class ArchivoDirectoService
{
    private const int TAMAÑO_REGISTRO = 100;
    private Dictionary<string, long> posicionesPorClave = new Dictionary<string, long>();
    private Dictionary<string, int> numeroRegistroPorClave = new Dictionary<string, int>();

    public void CrearArchivo(string ruta)
    {
        try
        {
            using (FileStream fs = new FileStream(ruta, FileMode.Create))
            {
                byte[] encabezado = Encoding.UTF8.GetBytes("Matricula|Nombre|Celular");
                byte[] buffer = new byte[TAMAÑO_REGISTRO];
                Array.Copy(encabezado, buffer, encabezado.Length);
                fs.Write(buffer, 0, TAMAÑO_REGISTRO);
            }
            posicionesPorClave.Clear();
            numeroRegistroPorClave.Clear();
        }
        catch (Exception ex)
        {
            throw new Exception($"Error al crear archivo directo: {ex.Message}");
        }
    }

    public void Agregar(string ruta, string matricula, string nombre, string celular)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(matricula) || string.IsNullOrWhiteSpace(nombre))
            {
                throw new Exception("La matrícula y nombre son obligatorios.");
            }

            if (Existe(ruta, matricula))
            {
                throw new Exception($"Ya existe un registro con matrícula {matricula}.");
            }

            using (FileStream fs = new FileStream(ruta, FileMode.Append))
            {
                string linea = $"{matricula}|{nombre}|{celular}";
                byte[] encabezado = Encoding.UTF8.GetBytes(linea);
                byte[] buffer = new byte[TAMAÑO_REGISTRO];
                Array.Copy(encabezado, buffer, encabezado.Length);
                fs.Write(buffer, 0, TAMAÑO_REGISTRO);
            }
        }
        catch (Exception ex)
        {
            throw new Exception($"Error al agregar: {ex.Message}");
        }
    }

    public string Buscar(string ruta, string matricula)
    {
        try
        {
            if (!File.Exists(ruta))
                return null;

            using (FileStream fs = new FileStream(ruta, FileMode.Open))
            {
                byte[] buffer = new byte[TAMAÑO_REGISTRO];
                fs.Seek(TAMAÑO_REGISTRO, SeekOrigin.Begin); // Saltar encabezado

                while (fs.Read(buffer, 0, TAMAÑO_REGISTRO) > 0)
                {
                    string linea = Encoding.UTF8.GetString(buffer).TrimEnd('\0');

                    if (!string.IsNullOrWhiteSpace(linea))
                    {
                        string[] partes = linea.Split('|');
                        if (partes.Length > 0 && partes[0] == matricula)
                            return linea;
                    }
                }
            }

            return null;
        }
        catch (Exception ex)
        {
            throw new Exception($"Error al buscar: {ex.Message}");
        }
    }

    public void Eliminar(string ruta, string matricula)
    {
        try
        {
            if (!File.Exists(ruta))
                throw new Exception("El archivo no existe.");

            var datos = LeerTodo(ruta);
            var datosFilter = datos.Where(d => d.Length > 0 && d[0] != matricula).ToList();

            if (datosFilter.Count == datos.Count)
            {
                throw new Exception($"No se encontró registro con matrícula {matricula}.");
            }

            CrearArchivo(ruta);

            foreach (var registro in datosFilter)
            {
                if (registro.Length >= 3)
                    Agregar(ruta, registro[0], registro[1], registro[2]);
            }
        }
        catch (Exception ex)
        {
            throw new Exception($"Error al eliminar: {ex.Message}");
        }
    }

    public List<string[]> LeerTodo(string ruta)
    {
        try
        {
            List<string[]> datos = new List<string[]>();
            posicionesPorClave.Clear();
            numeroRegistroPorClave.Clear();

            if (!File.Exists(ruta))
                return datos;

            using (FileStream fs = new FileStream(ruta, FileMode.Open))
            {
                byte[] buffer = new byte[TAMAÑO_REGISTRO];
                int numeroRegistro = 0;

                while (fs.Read(buffer, 0, TAMAÑO_REGISTRO) > 0)
                {
                    string linea = Encoding.UTF8.GetString(buffer).TrimEnd('\0');

                    if (numeroRegistro > 0 && !string.IsNullOrWhiteSpace(linea))
                    {
                        string[] partes = linea.Split('|');
                        datos.Add(partes);
                        
                        // Guardar la posición por clave (matrícula)
                        // numeroRegistro - 1 porque el registro 0 es el encabezado
                        if (partes.Length > 0)
                        {
                            long posicionBytes = fs.Position - TAMAÑO_REGISTRO;
                            int numeroReg = numeroRegistro - 1;
                            
                            posicionesPorClave[partes[0]] = posicionBytes;
                            numeroRegistroPorClave[partes[0]] = numeroReg;
                        }
                    }

                    numeroRegistro++;
                }
            }

            return datos;
        }
        catch (Exception ex)
        {
            throw new Exception($"Error al leer: {ex.Message}");
        }
    }

    private bool Existe(string ruta, string matricula)
    {
        return !string.IsNullOrEmpty(Buscar(ruta, matricula));
    }

    public int ObtenerRegistros(string ruta)
    {
        try
        {
            if (!File.Exists(ruta))
                return 0;

            FileInfo info = new FileInfo(ruta);
            return (int)(info.Length / TAMAÑO_REGISTRO) - 1;
        }
        catch
        {
            return 0;
        }
    }

    public Dictionary<int, long> ObtenerPosiciones(string ruta)
    {
        LeerTodo(ruta);
        
        // Convertir de Dictionary<string, long> a Dictionary<int, long>
        var resultado = new Dictionary<int, long>();
        int indice = 0;
        foreach (var item in posicionesPorClave)
        {
            resultado[indice] = item.Value;
            indice++;
        }
        return resultado;
    }

    // Obtener claves y posiciones (posiciones en bytes)
    public Dictionary<string, long> ObtenerClavesPosiciones(string ruta)
    {
        LeerTodo(ruta);
        return new Dictionary<string, long>(posicionesPorClave);
    }

    // Obtener claves y número de registro (más legible)
    public Dictionary<string, int> ObtenerClaveNumeroRegistro(string ruta)
    {
        LeerTodo(ruta);
        return new Dictionary<string, int>(numeroRegistroPorClave);
    }
}