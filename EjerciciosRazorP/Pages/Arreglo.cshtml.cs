using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EjerciciosRazorP.Pages
{
    public class ArregloModel : PageModel
    {
        public int[] ArregloOriginal { get; set; } = Array.Empty<int>();
        public int[] ArregloOrdenado { get; set; } = Array.Empty<int>();
        public int Suma { get; set; }
        public double Promedio { get; set; }
        public List<int> Moda { get; set; } = new List<int>();
        public double Mediana { get; set; }
        public int Mediana1 { get; set; }
        public int Mediana2 { get; set; }
        public bool MedianaDosValores { get; set; } = false;
        public bool Generado { get; set; } = false;

        public void OnGet()
        {
        }

        public void OnPost()
        {
            Random rnd = new Random();
            ArregloOriginal = new int[20];

            for (int i = 0; i < 20; i++)
            {
                ArregloOriginal[i] = rnd.Next(0, 101);
            }

            Suma = 0;
            for (int i = 0; i < ArregloOriginal.Length; i++)
            {
                Suma += ArregloOriginal[i];
            }

            Promedio = (double)Suma / ArregloOriginal.Length;

            ArregloOrdenado = new int[ArregloOriginal.Length];
            ArregloOriginal.CopyTo(ArregloOrdenado, 0);
            OrdenarArreglo(ArregloOrdenado);

            Moda = CalcularModa(ArregloOrdenado);

            int len = ArregloOrdenado.Length;
            if (len % 2 == 0)
            {
                Mediana1 = ArregloOrdenado[len / 2 - 1];
                Mediana2 = ArregloOrdenado[len / 2];
                Mediana = (Mediana1 + Mediana2) / 2.0;
                MedianaDosValores = true;
            }
            else
            {
                Mediana = ArregloOrdenado[len / 2];
                MedianaDosValores = false;
            }

            Generado = true;
        }

        private void OrdenarArreglo(int[] arr)
        {
            for (int i = 0; i < arr.Length - 1; i++)
            {
                for (int j = 0; j < arr.Length - 1 - i; j++)
                {
                    if (arr[j] > arr[j + 1])
                    {
                        int temp = arr[j];
                        arr[j] = arr[j + 1];
                        arr[j + 1] = temp;
                    }
                }
            }
        }

        private List<int> CalcularModa(int[] arr)
        {
            int maxFrecuencia = 0;

            int i = 0;
            while (i < arr.Length)
            {
                int conteo = 1;
                while (i + conteo < arr.Length && arr[i + conteo] == arr[i])
                {
                    conteo++;
                }
                if (conteo > maxFrecuencia)
                    maxFrecuencia = conteo;
                i += conteo;
            }

            List<int> modas = new List<int>();

            if (maxFrecuencia == 1)
                return modas;

            i = 0;
            while (i < arr.Length)
            {
                int conteo = 1;
                while (i + conteo < arr.Length && arr[i + conteo] == arr[i])
                {
                    conteo++;
                }
                if (conteo == maxFrecuencia)
                    modas.Add(arr[i]);
                i += conteo;
            }

            return modas;
        }
    }
}
