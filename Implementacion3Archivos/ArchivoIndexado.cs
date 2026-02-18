using System.Collections.Generic;
using System.IO;
using System.Linq;

public class ArchivoIndexadoService
{
    private Dictionary<string, int> indice = new Dictionary<string, int>();
    private const string EXTENSION_INDICE = ".idx";

    public void CrearArchivo(string ruta)
    {
        try
        {
            string rutaDatos = ruta;
            string rutaIndice = ruta + EXTENSION_INDICE;

            File.WriteAllText(rutaDatos, "Matricula|Nombre|Celular\n");
            File.WriteAllText(rutaIndice, "");
            indice.Clear();
        }
        catch (Exception ex)
        {
            throw new Exception($"Error al crear archivo indexado: {ex.Message}");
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

            ReconstruirIndice(ruta);

            if (indice.ContainsKey(matricula))
            {
                throw new Exception($"Ya existe un registro con matrícula {matricula}.");
            }

            int posicion = File.ReadAllLines(ruta).Length;
            File.AppendAllText(ruta, $"{matricula}|{nombre}|{celular}\n");

            indice[matricula] = posicion;
            GuardarIndice(ruta);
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
            ReconstruirIndice(ruta);

            if (!indice.ContainsKey(matricula))
                return null;

            int pos = indice[matricula];
            string[] lineas = File.ReadAllLines(ruta);

            if (pos < lineas.Length)
                return lineas[pos];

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
            ReconstruirIndice(ruta);

            if (!indice.ContainsKey(matricula))
            {
                throw new Exception($"No se encontró registro con matrícula {matricula}.");
            }

            var lineas = File.ReadAllLines(ruta).ToList();
            lineas = lineas.Where((l, i) => i == 0 || !l.StartsWith(matricula + "|")).ToList();

            File.WriteAllLines(ruta, lineas);
            ReconstruirIndice(ruta);
            GuardarIndice(ruta);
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

            if (!File.Exists(ruta))
                return datos;

            foreach (string linea in File.ReadAllLines(ruta).Skip(1))
            {
                if (string.IsNullOrWhiteSpace(linea)) continue;

                string[] partes = linea.Split('|');
                datos.Add(partes);
            }

            ReconstruirIndice(ruta);
            return datos;
        }
        catch (Exception ex)
        {
            throw new Exception($"Error al leer: {ex.Message}");
        }
    }

    public Dictionary<string, int> ObtenerIndice(string ruta)
    {
        ReconstruirIndice(ruta);
        return new Dictionary<string, int>(indice);
    }

    private void ReconstruirIndice(string ruta)
    {
        try
        {
            indice.Clear();

            if (!File.Exists(ruta))
                return;

            string[] lineas = File.ReadAllLines(ruta);

            for (int i = 0; i < lineas.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(lineas[i])) continue;

                string[] partes = lineas[i].Split('|');
                if (partes.Length > 0 && !string.IsNullOrEmpty(partes[0]))
                {
                    indice[partes[0]] = i;
                }
            }
        }
        catch (Exception ex)
        {
            throw new Exception($"Error al reconstruir índice: {ex.Message}");
        }
    }

    private void GuardarIndice(string ruta)
    {
        try
        {
            string rutaIndice = ruta + EXTENSION_INDICE;
            var lineas = indice.Select(x => $"{x.Key}|{x.Value}").ToList();
            File.WriteAllLines(rutaIndice, lineas);
        }
        catch (Exception ex)
        {
            throw new Exception($"Error al guardar índice: {ex.Message}");
        }
    }

    public int ObtenerRegistros(string ruta)
    {
        try
        {
            if (!File.Exists(ruta))
                return 0;

            return File.ReadAllLines(ruta).Length - 1;
        }
        catch
        {
            return 0;
        }
    }
}