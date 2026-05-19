using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EjerciciosRazorP.Pages
{
    public class CifradoCesarModel : PageModel
    {
        [BindProperty]
        public string Mensaje { get; set; } = "";

        [BindProperty]
        public int N { get; set; }

        [BindProperty]
        public string Operacion { get; set; } = "cifrar";

        public string Resultado { get; set; } = "";
        public bool Procesado { get; set; } = false;

        private static readonly char[] Alfabeto =
        {
            'A','B','C','D','E','F','G','H','I','J','K','L','M',
            'N','O','P','Q','R','S','T','U','V','X','Y','Z'
        };

        public void OnGet()
        {
        }

        public void OnPost()
        {
            if (string.IsNullOrWhiteSpace(Mensaje) || N <= 0)
            {
                ModelState.AddModelError("", "Ingresa un mensaje y un valor de N mayor a cero.");
                return;
            }

            if (Operacion == "cifrar")
                Resultado = Cifrar(Mensaje.ToUpper(), N);
            else
                Resultado = Descifrar(Mensaje.ToUpper(), N);

            Procesado = true;
        }

        private string Cifrar(string texto, int n)
        {
            string resultado = "";
            int total = Alfabeto.Length;

            foreach (char c in texto)
            {
                if (c == ' ')
                {
                    resultado += ' ';
                }
                else
                {
                    int pos = BuscarPosicion(c);
                    if (pos == -1)
                    {
                        resultado += c;
                    }
                    else
                    {
                        int nuevaPos = (pos + n) % total;
                        resultado += Alfabeto[nuevaPos];
                    }
                }
            }

            return resultado;
        }

        private string Descifrar(string texto, int n)
        {
            string resultado = "";
            int total = Alfabeto.Length;

            foreach (char c in texto)
            {
                if (c == ' ')
                {
                    resultado += ' ';
                }
                else
                {
                    int pos = BuscarPosicion(c);
                    if (pos == -1)
                    {
                        resultado += c;
                    }
                    else
                    {
                        int nuevaPos = ((pos - n) % total + total) % total;
                        resultado += Alfabeto[nuevaPos];
                    }
                }
            }

            return resultado;
        }

        private int BuscarPosicion(char letra)
        {
            for (int i = 0; i < Alfabeto.Length; i++)
            {
                if (Alfabeto[i] == letra)
                    return i;
            }
            return -1;
        }
    }
}
