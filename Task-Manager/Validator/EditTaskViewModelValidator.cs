using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;
using Task_Manager.ViewModel;

namespace Task_Manager.Validator
{
    public class EditTaskViewModelValidator : AbstractValidator<EditTaskViewModel>
    {
        public static string Title => nameof(EditTaskViewModel.Title);
        public static string Description => nameof(EditTaskViewModel.Description);
        public EditTaskViewModelValidator()
        {
            RuleFor(t => t.Title)
                .NotNull()
                .WithMessage("Title can't be blank")
                .MinimumLength(3)
                .WithMessage("Title must be atleast 3 characters long")
                .MaximumLength(200)
                .WithMessage("Title can't exceed 200 characters");
            RuleFor(t => t.Description)
                .MaximumLength(2000)
                .WithMessage("Description can't exceed 2000 characters");
        }
    }
}
