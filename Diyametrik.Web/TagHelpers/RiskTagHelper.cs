using Diyametrik.Entity.Enums;
using Microsoft.AspNetCore.Razor.TagHelpers;

namespace Diyametrik.Web.TagHelpers
{
    /// <summary>
    /// A risk level with its shape and color.
    /// </summary>
    [HtmlTargetElement("app-risk", Attributes = "level", TagStructure = TagStructure.WithoutEndTag)]
    public sealed class RiskTagHelper : TagHelper
    {
        public RiskLevel Level { get; set; }


        /// <inheritdoc />
        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            var name = Level.ToString().ToLowerInvariant();

            output.TagName = "span";
            output.TagMode = TagMode.StartTagAndEndTag;
            output.Attributes.SetAttribute("class", $"risk risk--{name}");
            output.Content.AppendHtml(Markup.Icon($"risk-{name}"));
            output.Content.Append(Level switch
            {
                RiskLevel.Low => "Düşük",
                RiskLevel.Medium => "Orta",
                _ => "Yüksek"
            });
        }
    }
}
