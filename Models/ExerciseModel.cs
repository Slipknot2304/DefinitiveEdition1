namespace DefinitiveEdition1.Models
{
    public class ExerciseModel
    {

        public string ResultObtenido { get; set; }

        // Exercise 1
        public static List<int> ObtenerMultiplos()
        {
            var multiplosDe7 = Enumerable.Range(0, 458).Select(x => x * 7).ToList();
            for (int i = 0; i <= 2002; i++)
            {
                multiplosDe7.Remove(i);
            }
            return multiplosDe7;
        }

        // Exercise 2
         public static int CalcularFactorial(int numero)
        {
            if (numero == 0)
                return 1;
            return numero * CalcularFactorial(numero - 1);
        }

        // Exercise 3
         public static List<String> ObtenerIntegral(int cantidad)
        {
            var cadenas = new List<String>();
            string cadena= "";
            int result;
            for (int i = 1; i <= cantidad; i++)
            {
                result = i * i;
                cadena =$"{i}:{result}";
                cadenas.Add(cadena);
            }
            return cadenas;
        }
    }
}
