using ERP.Application.DTOs;
using ERP.Domain.Enums;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Application.Validators
{
    public class EmployeeValidator : AbstractValidator<CreateEmployeeDto>
    {
        public EmployeeValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Name is required.")
                .MaximumLength(50).WithMessage("Name must not exceed 50 characters.");

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email is required.")
                .EmailAddress().WithMessage("Invalid email format.")
                .MaximumLength(100).WithMessage("Email must not exceed 100 characters.");

            RuleFor(x => x.DepartmentId)
                .GreaterThan(0).WithMessage("DepartmentId must be a valid positive number.");

            RuleFor(x => x.HireDate)
                .NotEmpty().WithMessage("Hire Date is required.")
                .LessThanOrEqualTo(DateTime.Today).WithMessage("Hire Date cannot be in the future.");

            RuleFor(x => x.Status)
                .NotEmpty().WithMessage("Status is required.")
                .Must(s => s == Status.Active.ToString() || s == Status.Suspended.ToString())
                .WithMessage("Status must be either 'Active' or 'Suspended'.");
        }
    }
}
