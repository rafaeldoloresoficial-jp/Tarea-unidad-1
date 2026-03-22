using System.Collections.Generic;

namespace CalculadoraGenerica
{
    public class ListaNumeros<T>
    {
        private List<T> numeros = new List<T>();

        public void AgregarNumero(T numero)
        {
            numeros.Add(numero);
        }

        public List<T> ObtenerNumeros()
        {
            return numeros;
        }
    }
}