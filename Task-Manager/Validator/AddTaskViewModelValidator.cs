using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;
using Task_Manager.ViewModel;

namespace Task_Manager.Validator
{
    public class AddTaskViewModelValidator : AbstractValidator<AddTaskViewModel>
    {
        public static string TaskTitle => nameof(AddTaskViewModel.TaskTitle);
        public static string TaskDescription => nameof(AddTaskViewModel.TaskDescription);
        public AddTaskViewModelValidator()
        {
            RuleFor(t => t.TaskTitle)
                .NotNull()
                .WithMessage("Title can't be blank")
                .MinimumLength(3)
                .WithMessage("Title must be atleast 3 characters long")
                .MaximumLength(200)
                .WithMessage("Title can't exceed 200 characters");
            RuleFor(t => t.TaskDescription)
                .MaximumLength(2000)
                .WithMessage("Description can't exceed 2000 characters");
        }
    }
}
