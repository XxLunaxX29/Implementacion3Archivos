using System.Collections.Generic;
using System.IO;
using System.Linq;

public class ArchivoSecuencialService
{
    public void CrearArchivo(string ruta)
    {
        try
        {
            File.WriteAllText(ruta, "Matricula|Nombre|Celular\n");
        }
        catch (Exception ex)
        {
            throw new Exception($"Error al crear archivo: {ex.Message}");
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

            // Verificar que no exista la matrícula
            if (Existe(ruta, matricula))
            {
                throw new Exception($"Ya existe un registro con matrícula {matricula}.");
            }

            File.AppendAllText(ruta, $"{matricula}|{nombre}|{celular}\n");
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

            foreach (string linea in File.ReadAllLines(ruta).Skip(1))
            {
                if (string.IsNullOrWhiteSpace(linea)) continue;

                string[] partes = linea.Split('|');
                if (partes.Length > 0 && partes[0] == matricula)
                    return linea;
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

            var lineas = File.ReadAllLines(ruta).ToList();
            string encabezado = lineas.FirstOrDefault() ?? "Matricula|Nombre|Celular";

            var lineasFiltradas = lineas.Where((l, i) => i == 0 || !l.StartsWith(matricula + "|")).ToList();

            if (lineasFiltradas.Count == lineas.Count)
            {
                throw new Exception($"No se encontró registro con matrícula {matricula}.");
            }

            File.WriteAllLines(ruta, lineasFiltradas);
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

            return File.ReadAllLines(ruta).Length - 1;
        }
        catch
        {
            return 0;
        }
    }
}

