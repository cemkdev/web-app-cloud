using FluentValidation;
using WebAppAPI.Application.Features.Products.Commands.UploadProductImage.Policies;
using WebAppAPI.Application.Validation;

namespace WebAppAPI.Application.Features.Products.Commands.UploadProductImage
{
    public sealed class UploadProductImageCommandValidator : AbstractValidator<UploadProductImageCommandRequest>
    {
        public UploadProductImageCommandValidator()
        {
            RuleFor(request => request.Id).DomainId();
            RuleFor(request => request.Files).NotEmpty();
            RuleForEach(request => request.Files).NotNull().ChildRules(file =>
            {
                file.RuleFor(item => item.FileName)
                    .Cascade(CascadeMode.Stop)
                    .NotEmpty()
                    .Must(name => Path.GetExtension(name) is string extension &&
                        ProductImageUploadPolicy.AllowedExtensions.Contains(extension))
                    .WithMessage("File extension must be .png, .jpg or .jpeg.");
                file.RuleFor(item => item.ContentType)
                    .Must(ProductImageUploadPolicy.AllowedContentTypes.Contains)
                    .WithMessage("Content type must be image/png or image/jpeg.");
                file.RuleFor(item => item.Length)
                    .InclusiveBetween(1, ProductImageUploadPolicy.MaxFileSizeBytes);
                file.RuleFor(item => item.Content).NotNull();
            });
        }
    }
}
