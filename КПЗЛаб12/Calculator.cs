using System;
using System.Data;

namespace КПЗЛаб12
{
    public class Calculator
    {
        public double Evaluate(string expression)
        {
            try
            {
                // дататейбл щоб не писати парсер вручну
                DataTable table = new DataTable();

                // метод Compute сам рахує вирази і дужки
                var result = table.Compute(expression, string.Empty);

                double doubleResult = Convert.ToDouble(result);

                // перевірка щоб не було безкінечності або Nan
                if (double.IsInfinity(doubleResult) || double.IsNaN(doubleResult))
                {
                    return -1;
                }

                return doubleResult;
            }
            catch (Exception)
            {
                // по завданню якщо якась помилка (букви/ділення на 0) треба вертати -1
                return -1;
            }
        }
    }
}
