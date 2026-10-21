using Microsoft.AspNetCore.Razor.TagHelpers;

namespace Diyametrik.Web.TagHelpers
{
    /// <summary>
    /// One number with its name; several stand together inside <c>&lt;div class="grid"&gt;</c>.
    /// </summary>
    [HtmlTargetElement("app-stat", Attributes = "label", TagStructure = TagStructure.WithoutEndTag)]
    public sealed class StatTagHelper : TagHelper
    {
        public string Label { get; set; } = string.Empty;
        public string? Name { get; set; }
        public string Value { get; set; } = string.Empty;
        public string? Unit { get; set; }
        public string? Note { get; set; }

        /// <summary>
        /// Draws an arrow beside the note: up for <c>true</c>, down for <c>false</c>, none without a value.
        /// </summary>
        public bool? IsHigher { get; set; }


        /// <inheritdoc />
        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            output.TagName = "div";
            output.TagMode = TagMode.StartTagAndEndTag;
            output.Attributes.SetAttribute("class", "card stat grid__3");

            if (Name is not null)
            {
                output.Attributes.SetAttribute("data-stat", Name);
            }

            var value = Markup.Element("strong", "stat__value", Value);
            if (Unit is not null)
            {
                value.InnerHtml.AppendHtml(Markup.Element("small", text: Unit));
            }

            var note = Markup.Element("span", IsHigher switch
            {
                true => "stat__note stat__note--higher",
                false => "stat__note stat__note--lower",
                null => "stat__note"
            });
            if (IsHigher is not null)
            {
                note.InnerHtml.AppendHtml(Markup.Icon(IsHigher.Value ? "trend-up" : "trend-down"));
            }

            note.InnerHtml.Append(Note ?? string.Empty);

            output.Content.AppendHtml(Markup.Element("span", "stat__label", Label));
            output.Content.AppendHtml(value);
            output.Content.AppendHtml(note);
        }
    }
}
