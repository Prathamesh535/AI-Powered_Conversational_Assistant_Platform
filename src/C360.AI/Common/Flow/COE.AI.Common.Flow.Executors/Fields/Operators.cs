using System;
using System.Collections.Generic;
using System.Text;

namespace COE.AI.Flow.Core.Fields
{
    public class Operators
    {
        public static bool GreaterThan<T>(T source, T target) where T : IComparable<T>
        {
            return source.CompareTo(target) > 0;
        }

        public static bool LessThan<T>(T source, T target) where T : IComparable<T>
        {
            return source.CompareTo(target) < 0;
        }

        public static bool GreaterThanOrEqual<T>(T source, T target) where T : IComparable<T>
        {
            return source.CompareTo(target) >= 0;
        }

        public static bool LessThanOrEqual<T>(T source, T target) where T : IComparable<T>
        {
            return source.CompareTo(target) <= 0;
        }

        public static bool EqualTo<T>(T source, T target) where T : IComparable<T>
        {
            return source.CompareTo(target) == 0;
        }

        public static bool NotEqualTo<T>(T source, T target) where T : IComparable<T>
        {
            return source.CompareTo(target) != 0;
        }
    }
}
