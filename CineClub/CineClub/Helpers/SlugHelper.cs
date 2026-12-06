using System.Globalization;
using System.Text;

namespace CineClub.Helpers;

// Turns a title into a URL-friendly "slug": "The Matrix (1999)" -> "the-matrix-1999"
public static class SlugHelper
{
    public static string ToSlug(string text)
    {
        // split letters from their accents (é -> e + ´) so we can drop the accents
        var normalized = text.ToLowerInvariant().Normalize(NormalizationForm.FormD);

        var sb = new StringBuilder();
        foreach (var c in normalized)
        {
            if (char.IsAsciiLetterOrDigit(c))
                sb.Append(c);
            else if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                sb.Append('-');                       // spaces and punctuation become dashes
        }

        // collapse "--" into "-" and remove dashes at the ends
        var slug = string.Join('-', sb.ToString().Split('-', StringSplitOptions.RemoveEmptyEntries));
        return slug == "" ? "movie" : slug;
    }
}
