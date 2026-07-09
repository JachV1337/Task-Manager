using System.ComponentModel.DataAnnotations;

namespace Task_Manager.Core.Common
{
    public static class Validator
    {
        public static Result Validate(object model)
        {
            var context = new ValidationContext(model);

            var errors = new List<ValidationResult>();

            bool valid = System.ComponentModel.DataAnnotations.Validator.TryValidateObject(
                model,
                context,
                errors,
                true);


            if (valid)
                return Result.Ok();


            return Result.Fail(errors[0].ErrorMessage);
        }
    }
}