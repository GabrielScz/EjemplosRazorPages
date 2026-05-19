using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EjerciciosRazorP.Pages
{
    public class TerminoExpansion
    {
        public int K { get; set; }
        public long Combinatorio { get; set; }
        public double Coeficiente { get; set; }
        public double ValorTermino { get; set; }
        public string ExpresionTermino { get; set; } = "";
    }

    public class IgualdadModel : PageModel
    {
        [BindProperty]
        public double A { get; set; }

        [BindProperty]
        public double B { get; set; }

        [BindProperty]
        public double X { get; set; }

        [BindProperty]
        public double Y { get; set; }

        [BindProperty]
        public int N { get; set; }

        public double ResultadoFinal { get; set; }
        public List<TerminoExpansion> Terminos { get; set; } = new List<TerminoExpansion>();
        public bool Calculado { get; set; } = false;

        public void OnGet()
        {
        }

        public void OnPost()
        {
            if (N < 0)
            {
                ModelState.AddModelError("", "El exponente N debe ser mayor o igual a cero.");
                return;
            }

            ResultadoFinal = 0;
            Terminos.Clear();

            for (int k = 0; k <= N; k++)
            {
                long comb = Combinatorio(N, k);
                double ax = Math.Pow(A * X, N - k);
                double by = Math.Pow(B * Y, k);
                double valorTermino = comb * ax * by;

                ResultadoFinal += valorTermino;

                string expresion = FormarExpresion(comb, A, X, N - k, B, Y, k);

                Terminos.Add(new TerminoExpansion
                {
                    K = k,
                    Combinatorio = comb,
                    Coeficiente = comb,
                    ValorTermino = valorTermino,
                    ExpresionTermino = expresion
                });
            }

            Calculado = true;
        }

        private long Combinatorio(int n, int k)
        {
            if (k == 0 || k == n)
                return 1;

            long resultado = 1;
            for (int i = 0; i < k; i++)
            {
                resultado = resultado * (n - i) / (i + 1);
            }
            return resultado;
        }

        private string FormarExpresion(long comb, double a, double x, int expAX, double b, double y, int expBY)
        {
            string parte1 = expAX == 0 ? "" : expAX == 1 ? $"({a}x)" : $"({a}x)^{expAX}";
            string parte2 = expBY == 0 ? "" : expBY == 1 ? $"({b}y)" : $"({b}y)^{expBY}";

            if (parte1 == "" && parte2 == "")
                return comb.ToString();
            if (parte1 == "")
                return $"{comb} * {parte2}";
            if (parte2 == "")
                return $"{comb} * {parte1}";

            return $"{comb} * {parte1} * {parte2}";
        }
    }
}