using System.Collections;

namespace TextManager.Test
{
    public class TextManagerClassData : IEnumerable<object[]>
    {
        public IEnumerator<object[]> GetEnumerator()
        {
            yield return new object[] { "Hola mundo", 2 };
            yield return new object[] { "Hola mundo desde ", 3 };
            yield return new object[] { "Este es un texto de prueba", 6 };
            yield return new object[] { "Xunit es un framework de pruebas", 6 };
        }

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }
}