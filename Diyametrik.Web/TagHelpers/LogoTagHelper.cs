using Microsoft.AspNetCore.Razor.TagHelpers;

namespace Diyametrik.Web.TagHelpers
{
    /// <summary>
    /// The mark and the name of the site, colored by the theme.
    /// </summary>
    [HtmlTargetElement("app-logo", TagStructure = TagStructure.WithoutEndTag)]
    public sealed class LogoTagHelper : TagHelper
    {
        /// <inheritdoc />
        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            output.TagName = "span";
            output.TagMode = TagMode.StartTagAndEndTag;
            output.Attributes.SetAttribute("class", "logo");
            output.Attributes.SetAttribute("role", "img");
            output.Attributes.SetAttribute("aria-label", "Diyametrik");
            output.Content.SetHtmlContent("""<svg class="logo__mark"><use href="/img/logo.svg#mark"></use></svg><svg class="logo__word"><use href="/img/logo.svg#word"></use></svg>""");
        }
    }
}
