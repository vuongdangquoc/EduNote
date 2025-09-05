using System.ComponentModel.DataAnnotations;

namespace PRN231.Helpers
{
    public static class ValidationHelper
    {
        public static void ValidateModel(object model)
        {
            var context = new ValidationContext(model);
            var results = new List<ValidationResult>();

            bool isValid = Validator.TryValidateObject(model, context, results, true);

            if (!isValid)
            {
                var message = string.Join("; ", results.Select(r => r.ErrorMessage));
                throw new ValidationException(message);
            }
        }
    }
}
