using CommunityToolkit.Mvvm.ComponentModel;
using FluentValidation;
using FluentValidation.Results;

namespace Task_Manager.ViewModel;

public abstract partial class BaseViewModel<TViewModel> : ObservableObject
    where TViewModel : class
{
    private readonly IValidator<TViewModel> _validator;
    [ObservableProperty]
    private bool _isBusy;
    private ValidationResult? _validationResult;

    protected BaseViewModel(IValidator<TViewModel> validator)
    {
        _validator = validator;
    }

    public ValidationResult? ValidationResult
    {
        get => _validationResult;
        set => SetProperty(ref _validationResult, value);
    }

    private TViewModel CurrentViewModel => (TViewModel)(object)this;

    // Walidacja pojedynczego pola
    public async Task ValidateFieldAsync(string propertyName)
    {
        var result = await _validator.ValidateAsync(
            CurrentViewModel,
            options => options.IncludeProperties(propertyName));

        var errors = ValidationResult?.Errors
            .Where(e => e.PropertyName != propertyName)
            .ToList() ?? new List<ValidationFailure>();

        errors.AddRange(result.Errors);

        ValidationResult = new ValidationResult(errors);
    }

    // Walidacja całego formularza
    public async Task<bool> ValidateAsync()
    {
        ValidationResult = await _validator.ValidateAsync(CurrentViewModel);

        return ValidationResult.IsValid;
    }

    public bool IsValid()
    {
        return _validator.Validate(CurrentViewModel).IsValid;
    }
}