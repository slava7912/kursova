using System;

namespace BLL.Exceptions
{
    // Спеціальне виключення для помилок перевірки даних (наприклад, порожнє ім'я аудиторії)
    public class ValidationException : Exception
    {
        public ValidationException(string message) : base(message)
        {
        }
    }
}