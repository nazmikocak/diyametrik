using Diyametrik.Entity.Enums;
using Microsoft.AspNetCore.Razor.TagHelpers;

namespace Diyametrik.Web.TagHelpers
{
    /// <summary>
    /// A risk level with its shape and color; with a score it shows the percent in place of the name.
    /// </summary>
    [HtmlTargetElement("app-risk", Attributes = "level", TagStructure = TagStructure.WithoutEndTag)]
    public sealed class RiskTagHelper : TagHelper
    {
        public RiskLevel Level { get; set; }
        public decimal? Score { get; set; }


        /// <inheritdoc />
        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            var name = Level.ToString().ToLowerInvariant();

            output.TagName = "span";
            output.TagMode = TagMode.StartTagAndEndTag;
            output.Attributes.SetAttribute("class", $"risk risk--{name}");
            output.Content.AppendHtml(Markup.Icon($"risk-{name}"));
            output.Content.Append(Score is not null ? $"%{Math.Round(Score.Value * 100, MidpointRounding.AwayFromZero):0}" : Level switch
            {
                RiskLevel.Low => "Düşük",
                RiskLevel.Medium => "Orta",
                _ => "Yüksek"
            });
        }
    }
}
