using BirFikrimVar.Models;
using FluentValidation;

namespace BirFikrimVar.Validators
{
    public class PostValidator : AbstractValidator<Post>
    {
        public PostValidator()
        {
            RuleFor(p => p.Title).NotEmpty().MaximumLength(200);
            RuleFor(p => p.Content).NotEmpty();
        }
    }
}
