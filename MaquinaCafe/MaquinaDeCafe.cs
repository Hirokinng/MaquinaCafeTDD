using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaquinaCafe
{
    public class MaquinaDeCafe
    {
        public Cafetera Cafetera { get; set; } = null!;
        public Vaso VasosPequeno { get; set; } = null!;
        public Vaso VasosMediano { get; set; } = null!;
        public Vaso VasosGrande { get; set; } = null!;
        public Azucarero Azucarero { get; set; } = null!;

        public MaquinaDeCafe()
        {
        }

        public Vaso? GetTipoDeVaso(string tipoDeVaso)
        {
            if (string.IsNullOrWhiteSpace(tipoDeVaso))
            {
                return null;
            }

            switch (tipoDeVaso.Trim().ToLower())
            {
                case "pequeno":
                case "pequeño":
                    return VasosPequeno;

                case "mediano":
                    return VasosMediano;

                case "grande":
                    return VasosGrande;

                default:
                    return null;
            }
        }

        public string GetVasoDeCafe(Vaso? vaso, int cantidadDeVasos, int cantidadDeAzucar)
        {
            if (cantidadDeVasos <= 0 || cantidadDeAzucar < 0)
            {
                return "Cantidad invalida";
            }

            if (vaso == null || !vaso.HasVasos(cantidadDeVasos))
            {
                return "No hay Vasos";
            }

            int cantidadCafeNecesaria = vaso.Contenido * cantidadDeVasos;

            if (!Cafetera.HasCafe(cantidadCafeNecesaria))
            {
                return "No hay Cafe";
            }

            if (!Azucarero.HasAzucar(cantidadDeAzucar))
            {
                return "No hay Azucar";
            }

            vaso.GiveVasos(cantidadDeVasos);
            Cafetera.GiveCafe(cantidadCafeNecesaria);
            Azucarero.GiveAzucar(cantidadDeAzucar);

            return "Felicitaciones";
        }
    }
}