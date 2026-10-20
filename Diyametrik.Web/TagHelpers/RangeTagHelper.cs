using System.Globalization;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Razor.TagHelpers;

namespace Diyametrik.Web.TagHelpers
{
    /// <summary>
    /// A slider with its name and its current value above it.
    /// </summary>
    [HtmlTargetElement("app-range", Attributes = "name,label,min,max", TagStructure = TagStructure.WithoutEndTag)]
    public sealed class RangeTagHelper : TagHelper
    {
        public string Name { get; set; } = string.Empty;
        public string Label { get; set; } = string.Empty;
        public decimal Min { get; set; }
        public decimal Max { get; set; }
        public decimal Step { get; set; } = 1;
        public decimal Value { get; set; }
        public string? Unit { get; set; }


        /// <inheritdoc />
        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            var id = $"range-{Name}";
            var input = new TagBuilder("input") { TagRenderMode = TagRenderMode.SelfClosing };
            input.Attributes["type"] = "range";
            input.Attributes["class"] = "range__control";
            input.Attributes["id"] = id;
            input.Attributes["name"] = Name;
            foreach (var (name, value) in new[] { ("min", Min), ("max", Max), ("step", Step), ("value", Value) })
            {
                input.Attributes[name] = value.ToString(CultureInfo.InvariantCulture);
            }

            var label = Markup.Element("label", text: Label);
            label.Attributes["for"] = id;

            output.TagName = "div";
            output.TagMode = TagMode.StartTagAndEndTag;
            output.Attributes.SetAttribute("class", "range");
            output.Content.AppendHtml(label);
            output.Content.AppendHtml(Markup.Element("output", text: Value.ToString("0.##", CultureInfo.GetCultureInfo("tr-TR"))));
            if (Unit is not null)
            {
                output.Content.AppendHtml(Markup.Element("small", text: Unit));
            }

            output.Content.AppendHtml(input);
        }
    }
}
