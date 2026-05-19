using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EjerciciosRazorP.Pages
{
    public class IMCModel : PageModel
    {
        [BindProperty]
        public double Peso { get; set; }

        [BindProperty]
        public double Altura { get; set; }

        public double? IMC { get; set; }
        public string Clasificacion { get; set; } = "";
        public string MensajeRecomendacion { get; set; } = "";
        public bool Calculado { get; set; } = false;

        public void OnGet()
        {
        }

        public void OnPost()
        {
            if (Altura <= 0 || Peso <= 0)
            {
                ModelState.AddModelError("", "El peso y la altura deben ser mayores a cero.");
                return;
            }

            double alturaMetros = Altura / 100;
            IMC = Peso / (alturaMetros * alturaMetros);
            Calculado = true;

            if (IMC < 18)
            {
                Clasificacion = "Peso Bajo";
                MensajeRecomendacion = "Tu peso esta por debajo del rango saludable. Se recomienda aumentar la ingesta calorica con alimentos nutritivos, consultar a un nutriologo y realizar ejercicio de fuerza moderado.";
            }
            else if (IMC >= 18 && IMC < 25)
            {
                Clasificacion = "Peso Normal";
                MensajeRecomendacion = "Tu peso se encuentra en el rango saludable. Mantén una dieta balanceada, realiza al menos 30 minutos de actividad fisica al dia y acude a revisiones medicas periodicas.";
            }
            else if (IMC >= 25 && IMC < 27)
            {
                Clasificacion = "Sobrepeso";
                MensajeRecomendacion = "Tu peso esta ligeramente por encima del rango saludable. Se recomienda reducir el consumo de azucares y grasas, incrementar la actividad fisica y consultar a un medico.";
            }
            else if (IMC >= 27 && IMC < 30)
            {
                Clasificacion = "Obesidad Grado I";
                MensajeRecomendacion = "Presentas obesidad de grado I. Es importante consultar a un medico o nutriologo para un plan alimenticio personalizado y comenzar con actividad fisica supervisada.";
            }
            else if (IMC >= 30 && IMC < 40)
            {
                Clasificacion = "Obesidad Grado II";
                MensajeRecomendacion = "Presentas obesidad de grado II. Se recomienda atencion medica especializada, cambios significativos en la dieta y rutina de ejercicio bajo supervision profesional.";
            }
            else
            {
                Clasificacion = "Obesidad Grado III";
                MensajeRecomendacion = "Presentas obesidad de grado III (morbida). Es indispensable consultar a un medico de inmediato para recibir tratamiento especializado y evaluar opciones terapeuticas.";
            }
        }
    }
}
