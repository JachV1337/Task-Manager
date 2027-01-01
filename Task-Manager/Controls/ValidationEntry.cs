using Microsoft.Maui.Controls;

namespace Task_Manager.Controls;

public class ValidationEntry : Entry
{
    public static readonly BindableProperty ErrorProperty =
        BindableProperty.Create(
            nameof(Error),
            typeof(string),
            typeof(ValidationEntry),
            default(string));

    public string? Error
    {
        get => (string?)GetValue(ErrorProperty);
        set => SetValue(ErrorProperty, value);
    }

    public static readonly BindableProperty IsRequiredProperty =
        BindableProperty.Create(
            nameof(IsRequired),
            typeof(bool),
            typeof(ValidationEntry),
            false);

    public bool IsRequired
    {
        get => (bool)GetValue(IsRequiredProperty);
        set => SetValue(IsRequiredProperty, value);
    }
}