using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Razor.TagHelpers;

namespace Diyametrik.Web.TagHelpers
{
    /// <summary>
    /// A link of the side menu; marks itself when its page is open.
    /// </summary>
    [HtmlTargetElement("app-side-link", Attributes = "href,icon")]
    public sealed class NavLinkTagHelper : TagHelper
    {
        public string Href { get; set; } = string.Empty;
        public string Icon { get; set; } = string.Empty;

        [ViewContext]
        [HtmlAttributeNotBound]
        public ViewContext ViewContext { get; set; } = null!;


        /// <inheritdoc />
        public override async Task ProcessAsync(TagHelperContext context, TagHelperOutput output)
        {
            var content = await output.GetChildContentAsync();

            output.TagName = "a";
            output.Attributes.SetAttribute("class", "side-menu__link");
            output.Attributes.SetAttribute("href", Href);
            output.Attributes.SetAttribute("data-navigate", string.Empty);

            // The pages under an address keep its link marked; every address is under "/".
            var path = ViewContext.HttpContext.Request.Path;
            if (string.Equals(path, Href, StringComparison.OrdinalIgnoreCase)
                || (Href.StartsWith('/') && Href.Length > 1 && path.StartsWithSegments(Href, StringComparison.OrdinalIgnoreCase)))
            {
                output.Attributes.SetAttribute("aria-current", "page");
            }

            output.Content.AppendHtml(Markup.Icon(Icon));
            var label = Markup.Element("span", "side-menu__label");
            label.InnerHtml.AppendHtml(content);
            output.Content.AppendHtml(label);
        }
    }
}
