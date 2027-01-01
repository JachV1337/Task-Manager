using FluentValidation.Results;
using System.Globalization;

namespace Task_Manager.Validator;
public class ShowErrorConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType,
                           object? parameter, CultureInfo culture)
    {
        if (value is not ValidationResult validationResult ||
                                          validationResult.Errors.Count == 0)
        {
            return null;
        }

        if (parameter == null)
        {
            return null;
        }

        var property = parameter as string;
        return validationResult.Errors
          .FirstOrDefault(x =>
              string.Equals(
                  x.PropertyName.Split('.').LastOrDefault(),
                  property,
                  StringComparison.Ordinal))?
          .ErrorMessage;
    }

    public object? ConvertBack(object? value, Type targetType,
                               object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException(
          "ConvertBack not implemented for the converter.");
    }
}