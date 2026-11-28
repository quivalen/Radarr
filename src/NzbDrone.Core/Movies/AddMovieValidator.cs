using FluentValidation;
using FluentValidation.Results;
using NzbDrone.Common.Extensions;
using NzbDrone.Core.Tags;
using NzbDrone.Core.Validation.Paths;

namespace NzbDrone.Core.Movies
{
    public interface IAddMovieValidator
    {
        ValidationResult Validate(Movie instance);
    }

    public class AddMovieValidator : AbstractValidator<Movie>, IAddMovieValidator
    {
        public AddMovieValidator(RootFolderValidator rootFolderValidator,
                                 RecycleBinValidator recycleBinValidator,
                                 MoviePathValidator moviePathValidator,
                                 MovieAncestorValidator movieAncestorValidator,
                                 TagRootFolderValidator tagRootFolderValidator)
        {
            RuleFor(c => c.Path).Cascade(CascadeMode.Stop)
                                .IsValidPath()
                                .SetValidator(rootFolderValidator)
                                .SetValidator(recycleBinValidator)
                                .SetValidator(moviePathValidator)
                                .SetValidator(movieAncestorValidator);

            RuleFor(c => c).Custom((movie, context) =>
            {
                var failure = movie.RootFolderPath.IsNotNullOrWhiteSpace()
                    ? tagRootFolderValidator.FindFailure(movie.Tags, movie.RootFolderPath, true)
                    : null;
                failure ??= tagRootFolderValidator.FindFailure(movie.Tags, movie.Path);
                if (failure != null)
                {
                    context.AddFailure(failure);
                }
            });
        }
    }
}
