using BirFikrimVar.Models;
using FluentValidation;

namespace BirFikrimVar.Validators
{
    public class CommentValidator : AbstractValidator<Comment>
    {
        public CommentValidator()
        {
            RuleFor(c => c.Content).NotEmpty().MaximumLength(500);
        }
    }
}
