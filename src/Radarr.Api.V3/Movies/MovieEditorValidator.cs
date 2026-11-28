using FluentValidation;
using NzbDrone.Common.Extensions;
using NzbDrone.Core.Movies;
using NzbDrone.Core.Tags;
using NzbDrone.Core.Validation;
using NzbDrone.Core.Validation.Paths;

namespace Radarr.Api.V3.Movies
{
    public class MovieEditorValidator : AbstractValidator<Movie>
    {
        public MovieEditorValidator(RootFolderExistsValidator rootFolderExistsValidator, QualityProfileExistsValidator qualityProfileExistsValidator, TagRootFolderValidator tagRootFolderValidator)
        {
            RuleFor(s => s.RootFolderPath).Cascade(CascadeMode.Stop)
                .IsValidPath()
                .SetValidator(rootFolderExistsValidator)
                .When(s => s.RootFolderPath.IsNotNullOrWhiteSpace());

            RuleFor(s => s).Custom((movie, context) =>
            {
                var hasNewRoot = movie.RootFolderPath.IsNotNullOrWhiteSpace();
                var failure = tagRootFolderValidator.FindFailure(movie.Tags, hasNewRoot ? movie.RootFolderPath : movie.Path, hasNewRoot);
                if (failure != null)
                {
                    context.AddFailure(failure);
                }
            });

            RuleFor(c => c.QualityProfileId).Cascade(CascadeMode.Stop)
                .ValidId()
                .SetValidator(qualityProfileExistsValidator);
        }
    }
}
