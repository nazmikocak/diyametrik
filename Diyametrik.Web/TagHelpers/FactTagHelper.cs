using Microsoft.AspNetCore.Razor.TagHelpers;

namespace Diyametrik.Web.TagHelpers
{
    /// <summary>
    /// A row of named values; each one is an <c>app-fact</c>.
    /// </summary>
    [HtmlTargetElement("app-facts")]
    public sealed class FactsTagHelper : TagHelper
    {
        /// <inheritdoc />
        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            output.TagName = "dl";
            output.Attributes.SetAttribute("class", "facts");
        }
    }


    /// <summary>
    /// One value with its name; without a value it says that nothing was measured.
    /// </summary>
    [HtmlTargetElement("app-fact", ParentTag = "app-facts", Attributes = "label", TagStructure = TagStructure.WithoutEndTag)]
    public sealed class FactTagHelper : TagHelper
    {
        public string Label { get; set; } = string.Empty;
        public string? Value { get; set; }
        public string? Unit { get; set; }


        /// <inheritdoc />
        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            var isMissing = string.IsNullOrEmpty(Value);
            var value = Markup.Element("dd", text: isMissing ? "Yok" : Value);
            if (!isMissing && Unit is not null)
            {
                value.InnerHtml.AppendHtml(Markup.Element("small", text: Unit));
            }

            output.TagName = "div";
            output.TagMode = TagMode.StartTagAndEndTag;
            output.Content.AppendHtml(Markup.Element("dt", text: Label));
            output.Content.AppendHtml(value);
        }
    }
}
