using System;

namespace tumakov_11.Classes
{
    public class Complex
    {
        public double Real { get; private set; }
        public double Imaginary { get; private set; }

        public Complex(double real, double imaginary)
        {
            Real = real;
            Imaginary = imaginary;
        }

        /// <summary>
        /// Складывает два комплексных числа
        /// </summary>
        /// <param name="first">Первое комплексное число</param>
        /// <param name="second">Второе комплексное число</param>
        /// <returns>Новое комплексное число, которое является суммой двух переданных чисел</returns>
        public static Complex operator +(Complex first, Complex second)
            => new Complex(first.Real + second.Real, first.Imaginary + second.Imaginary);

        /// <summary>
        /// Вычитает второе комплексное число из первого
        /// </summary>
        /// <param name="first">Первое комплексное число</param>
        /// <param name="second">Второе комплексное число</param>
        /// <returns>Новое комплексное число, которое является разностью двух переданных чисел</returns>
        public static Complex operator -(Complex first, Complex second)
            => new Complex(first.Real - second.Real, first.Imaginary - second.Imaginary);

        /// <summary>
        /// Умножает два комплексных числа
        /// </summary>
        /// <param name="first">Первое комплексное число</param>
        /// <param name="second">Второе комплексное число</param>
        /// <returns>Новое комплексное число, которое является произведением двух переданных чисел</returns>
        public static Complex operator *(Complex first, Complex second)
        {
            var real = first.Real * second.Real - first.Imaginary * second.Imaginary;
            var imaginary = first.Real * second.Imaginary + first.Imaginary * second.Real;

            return new Complex(real, imaginary);
        }

        /// <summary>
        /// Определяет, равны ли два комплексных числа
        /// </summary>
        /// <param name="first">Первое комплексное число</param>
        /// <param name="second">Второе комплексное число</param>
        /// <returns>Возвращает true, если числа равны, иначе false</returns>
        public static bool operator ==(Complex first, Complex second)
        {
            if (first is null)
            {
                return second is null;
            }

            return first.Equals(second);
        }

        /// <summary>
        /// Определяет, не равны ли два комплексных числа
        /// </summary>
        /// <param name="first">Первое комплексное число</param>
        /// <param name="second">Второе комплексное число</param>
        /// <returns>Возвращает true, если числа не равны, иначе false</returns>
        public static bool operator !=(Complex first, Complex second)
            => !(first == second);

        /// <summary>
        /// Сравнивает текущее комплексное число с передаваемым объектом по действительной и мнимым частям
        /// </summary>
        /// <param name="obj">Объект для сравнения</param>
        /// <returns>Возвращает true, если объекты являются комплексными числами с одинаковыми частями, иначе false</returns>
        public override bool Equals(object obj)
        {
            if (obj is null || !(obj is Complex otherObj))
            {
                return false;
            }

            return Real == otherObj.Real && Imaginary == otherObj.Imaginary;
        }

        /// <summary>
        /// Вычисляет хеш код комплексного числа на основе его действительной и мнимой частей
        /// </summary>
        /// <returns>Возвращает числовой хеш код объекта</returns>
        public override int GetHashCode()
        {
            return (Real, Imaginary).GetHashCode();
        }

        /// <summary>
        /// Возвращает строковое представление инфморации о комплексном числе в виде (a + bi)
        /// </summary>
        /// <returns>Строка, представляющая комплексное число</returns>
        public override string ToString()
        {
            if (Imaginary == 0)
            {
                return Real.ToString();
            }
            if (Imaginary < 0)
            {
                return $"{Real} - {Math.Abs(Imaginary)}i";
            }

            return $"{Real} + {Imaginary}i";
        }
    }
}