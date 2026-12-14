using System;

namespace AgendaTelefonicaUEA
{
    public struct Contacto
    {
        public string Nombre;
        public string Telefono;
        public string Correo;
        public char Categoria;
        public int Edad;
        public bool EsFavorito;

        public Contacto(string nombre, string telefono, string correo, char categoria, int edad, bool esFavorito)
        {
            Nombre = nombre;
            Telefono = telefono;
            Correo = correo;
            Categoria = categoria;
            Edad = edad;
            EsFavorito = esFavorito;
        }

        public string ObtenerNombreCategoria()
        {
            return Categoria switch
            {
                'F' => "Familia",
                'T' => "Trabajo",
                'O' => "Otro",
                _ => "Desconocida"
            };
        }
    }

    public class AgendaManager
    {
        private readonly Contacto[] contactos;
        private readonly int[,] resumenMatriz;
        private int totalRegistrados;
        private readonly int capacidadMaxima;

        public int TotalRegistrados => totalRegistrados;
        public int CapacidadMaxima => capacidadMaxima;

        public AgendaManager(int capacidad)
        {
            capacidadMaxima = capacidad;
            contactos = new Contacto[capacidadMaxima];
            resumenMatriz = new int[3, 2];
            totalRegistrados = 0;
        }

        public bool RegistrarContacto(Contacto nuevoContacto)
        {
            if (totalRegistrados >= capacidadMaxima)
            {
                return false;
            }

            contactos[totalRegistrados] = nuevoContacto;
            totalRegistrados++;
            ActualizarMatriz(nuevoContacto);
            return true;
        }

        private void ActualizarMatriz(Contacto contacto)
        {
            int fila = contacto.Categoria switch
            {
                'F' => 0,
                'T' => 1,
                _ => 2
            };

            int columna = contacto.EsFavorito ? 0 : 1;
            resumenMatriz[fila, columna]++;
        }

        public Contacto[] ObtenerContactos()
        {
            Contacto[] resultado = new Contacto[totalRegistrados];
            for (int i = 0; i < totalRegistrados; i++)
            {
                resultado[i] = contactos[i];
            }
            return resultado;
        }

        public Contacto[] ConsultarPorCategoria(char categoria)
        {
            int coincidencias = 0;
            for (int i = 0; i < totalRegistrados; i++)
            {
                if (contactos[i].Categoria == categoria)
                {
                    coincidencias++;
                }
            }

            Contacto[] resultado = new Contacto[coincidencias];
            int indice = 0;
            for (int i = 0; i < totalRegistrados; i++)
            {
                if (contactos[i].Categoria == categoria)
                {
                    resultado[indice] = contactos[i];
                    indice++;
                }
            }
            return resultado;
        }

        public int[,] ObtenerMatrizResumen()
        {
            return resumenMatriz;
        }

        public double CalcularPorcentajeFavoritos()
        {
            if (totalRegistrados == 0)
            {
                return 0.0;
            }

            int totalFavoritos = resumenMatriz[0, 0] + resumenMatriz[1, 0] + resumenMatriz[2, 0];
            return ((double)totalFavoritos / totalRegistrados) * 100.0;
        }
    }

    internal class Program
    {
        private static void Main()
        {
            AgendaManager agenda = new AgendaManager(50);
            bool salir = false;

            while (!salir)
            {
                MostrarMenu();
                Console.Write("Seleccione una opción: ");
                string? entrada = Console.ReadLine();

                try
                {
                    if (!int.TryParse(entrada, out int opcion))
                    {
                        throw new FormatException("Debe ingresar un número entero válido entre 1 y 5.");
                    }

                    switch (opcion)
                    {
                        case 1:
                            EjecutarRegistro(agenda);
                            break;
                        case 2:
                            EjecutarVisualizacion(agenda);
                            break;
                        case 3:
                            EjecutarConsulta(agenda);
                            break;
                        case 4:
                            EjecutarReporte(agenda);
                            break;
                        case 5:
                            salir = true;
                            Console.WriteLine("\nSaliendo del sistema. ¡Hasta pronto!");
                            break;
                        default:
                            Console.WriteLine("\n[Error] Opción fuera de rango. Intente con un número del 1 al 5.");
                            break;
                    }
                }
                catch (FormatException ex)
                {
                    Console.WriteLine($"\n[Error de formato] {ex.Message}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"\n[Error inesperado] {ex.Message}");
                }
            }
        }

        private static void MostrarMenu()
        {
            Console.WriteLine("\n==========================================");
            Console.WriteLine("       AGENDA TELEFÓNICA - UEA 2026       ");
            Console.WriteLine("==========================================");
            Console.WriteLine("1. Registrar contacto");
            Console.WriteLine("2. Visualizar todos los contactos");
            Console.WriteLine("3. Consultar contactos por categoría");
            Console.WriteLine("4. Mostrar reporte de resumen (Matriz)");
            Console.WriteLine("5. Salir");
            Console.WriteLine("==========================================");
        }

        private static void EjecutarRegistro(AgendaManager agenda)
        {
            Console.WriteLine("\n--- Registrar Nuevo Contacto ---");
            if (agenda.TotalRegistrados >= agenda.CapacidadMaxima)
            {
                Console.WriteLine("[Aviso] La agenda ha alcanzado su capacidad máxima.");
                return;
            }

            Console.Write("Nombre completo: ");
            string nombre = LeerTextoNoVacio();

            Console.Write("Número telefónico: ");
            string telefono = LeerTextoNoVacio();

            Console.Write("Correo electrónico: ");
            string correo = LeerCorreoValido();

            char categoria = LeerCategoria();
            int edad = LeerEdad();
            bool esFavorito = LeerFavorito();

            Contacto nuevo = new Contacto(nombre, telefono, correo, categoria, edad, esFavorito);
            if (agenda.RegistrarContacto(nuevo))
            {
                Console.WriteLine("\n[OK] Contacto registrado correctamente.");
            }
        }

        private static void EjecutarVisualizacion(AgendaManager agenda)
        {
            Console.WriteLine("\n--- Listado de Contactos ---");
            Contacto[] lista = agenda.ObtenerContactos();

            if (lista.Length == 0)
            {
                Console.WriteLine("No hay contactos registrados todavía.");
                return;
            }

            for (int i = 0; i < lista.Length; i++)
            {
                ImprimirContacto(i + 1, lista[i]);
            }
        }

        private static void EjecutarConsulta(AgendaManager agenda)
        {
            Console.WriteLine("\n--- Consultar por Categoría ---");
            char categoria = LeerCategoria();
            Contacto[] resultados = agenda.ConsultarPorCategoria(categoria);

            if (resultados.Length == 0)
            {
                Console.WriteLine("No se encontraron contactos en esta categoría.");
                return;
            }

            for (int i = 0; i < resultados.Length; i++)
            {
                ImprimirContacto(i + 1, resultados[i]);
            }
        }

        private static void EjecutarReporte(AgendaManager agenda)
        {
            Console.WriteLine("\n--- Reporte de Resumen (Matriz Categoría x Favorito) ---");
            int[,] matriz = agenda.ObtenerMatrizResumen();
            string[] filas = { "Familia", "Trabajo", "Otro   " };

            Console.WriteLine("Categoría\t| Favorito (Sí)\t| Favorito (No)\t| Total");
            Console.WriteLine("--------------------------------------------------------");

            for (int i = 0; i < 3; i++)
            {
                int si = matriz[i, 0];
                int no = matriz[i, 1];
                int totalFila = si + no;
                Console.WriteLine($"{filas[i]}\t\t| {si}\t\t| {no}\t\t| {totalFila}");
            }

            double porcentajeFav = agenda.CalcularPorcentajeFavoritos();
            Console.WriteLine("--------------------------------------------------------");
            Console.WriteLine($"Total de contactos: {agenda.TotalRegistrados}");
            Console.WriteLine($"Porcentaje de favoritos: {porcentajeFav:F2}%");
        }

        private static void ImprimirContacto(int numero, Contacto c)
        {
            string fav = c.EsFavorito ? "Sí" : "No";
            Console.WriteLine($"{numero}. {c.Nombre} | Tel: {c.Telefono} | Correo: {c.Correo} | Cat: {c.ObtenerNombreCategoria()} | Edad: {c.Edad} | Favorito: {fav}");
        }

        private static string LeerTextoNoVacio()
        {
            while (true)
            {
                string? texto = Console.ReadLine()?.Trim();
                if (!string.IsNullOrEmpty(texto))
                {
                    return texto;
                }
                Console.Write("[Error] Este campo no puede estar vacío. Intente de nuevo: ");
            }
        }

        private static string LeerCorreoValido()
        {
            while (true)
            {
                string? correo = Console.ReadLine()?.Trim();
                if (!string.IsNullOrEmpty(correo) && correo.Contains('@') && correo.Contains('.'))
                {
                    return correo;
                }
                Console.Write("[Error] Ingrese un correo válido (debe contener '@' y '.'): ");
            }
        }

        private static char LeerCategoria()
        {
            while (true)
            {
                Console.Write("Categoría (F = Familia, T = Trabajo, O = Otro): ");
                string? entrada = Console.ReadLine()?.Trim();
                if (!string.IsNullOrEmpty(entrada))
                {
                    char c = char.ToUpper(entrada[0]);
                    if (c == 'F' || c == 'T' || c == 'O')
                    {
                        return c;
                    }
                }
                Console.WriteLine("[Error] Ingrese únicamente F, T u O.");
            }
        }

        private static int LeerEdad()
        {
            while (true)
            {
                Console.Write("Edad (1 a 120): ");
                string? entrada = Console.ReadLine();
                if (int.TryParse(entrada, out int edad) && edad >= 1 && edad <= 120)
                {
                    return edad;
                }
                Console.WriteLine("[Error] Ingrese una edad válida entre 1 y 120.");
            }
        }

        private static bool LeerFavorito()
        {
            while (true)
            {
                Console.Write("¿Es contacto favorito? (S/N): ");
                string? entrada = Console.ReadLine()?.Trim();
                if (!string.IsNullOrEmpty(entrada))
                {
                    char c = char.ToUpper(entrada[0]);
                    if (c == 'S') return true;
                    if (c == 'N') return false;
                }
                Console.WriteLine("[Error] Ingrese únicamente S para Sí o N para No.");
            }
        }
    }
}