using System;
using System.Collections.Generic;

namespace VacunacionCOVID
{
    class Program
    {
        static void Main(string[] args)
        {
            // Conjunto universal: 500 ciudadanos
            HashSet<string> ciudadanos = new HashSet<string>();
            for (int i = 1; i <= 500; i++)
            {
                ciudadanos.Add("Ciudadano " + i);
            }

            // Conjunto Pfizer (75 ciudadanos)
            HashSet<string> pfizer = new HashSet<string>();
            for (int i = 1; i <= 75; i++)
            {
                pfizer.Add("Ciudadano " + i);
            }

            // Conjunto AstraZeneca (75 ciudadanos)
            HashSet<string> astraZeneca = new HashSet<string>();
            for (int i = 50; i <= 124; i++)
            {
                astraZeneca.Add("Ciudadano " + i);
            }

            // Unión de vacunados
            HashSet<string> vacunados = new HashSet<string>(pfizer);
            vacunados.UnionWith(astraZeneca);

            // No vacunados
            HashSet<string> noVacunados = new HashSet<string>(ciudadanos);
            noVacunados.ExceptWith(vacunados);

            // Ambas dosis (intersección)
            HashSet<string> ambasDosis = new HashSet<string>(pfizer);
            ambasDosis.IntersectWith(astraZeneca);

            // Solo Pfizer
            HashSet<string> soloPfizer = new HashSet<string>(pfizer);
            soloPfizer.ExceptWith(astraZeneca);

            // Solo AstraZeneca
            HashSet<string> soloAstraZeneca = new HashSet<string>(astraZeneca);
            soloAstraZeneca.ExceptWith(pfizer);

            // Mostrar resultados
            Console.WriteLine("===== RESULTADOS =====");
            Console.WriteLine("Total ciudadanos: " + ciudadanos.Count);
            Console.WriteLine("Total vacunados: " + vacunados.Count);
            Console.WriteLine("No vacunados: " + noVacunados.Count);
            Console.WriteLine("Ambas dosis: " + ambasDosis.Count);
            Console.WriteLine("Solo Pfizer: " + soloPfizer.Count);
            Console.WriteLine("Solo AstraZeneca: " + soloAstraZeneca.Count);
        }
    }
}
