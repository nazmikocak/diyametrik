using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.TagHelpers;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Razor.TagHelpers;

namespace Diyametrik.Web.TagHelpers
{
    /// <summary>
    /// A labelled drop-down list. The hidden <c>select</c> holds the value and the rules; <c>select.js</c> shows the list.
    /// </summary>
    [HtmlTargetElement("app-select", TagStructure = TagStructure.WithoutEndTag)]
    public sealed class AppSelectTagHelper : FieldTagHelper
    {
        public AppSelectTagHelper(IHtmlGenerator generator) : base(generator)
        {
        }


        public IEnumerable<SelectListItem>? Items { get; set; }
        public string Placeholder { get; set; } = "Seçin";


        /// <inheritdoc />
        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            var attributes = TakeAttributes(output);
            attributes["class"] = "visually-hidden";
            attributes["tabindex"] = "-1";
            attributes["aria-hidden"] = "true";

            var control = For is null
                ? CreateSelect(attributes)
                : Generator.GenerateSelect(ViewContext, For.ModelExplorer, Placeholder, For.Name, Items ?? [], allowMultiple: false, attributes);

            var id = control.Attributes["id"];
            var label = Markup.Element("span", "field__label", LabelText);
            label.Attributes["id"] = $"{id}-label";

            var button = Markup.ListButton("field__control field__control--list", Placeholder);
            button.Attributes["id"] = $"{id}-button";
            button.Attributes["aria-labelledby"] = $"{id}-label {id}-button";

            output.TagName = "div";
            output.TagMode = TagMode.StartTagAndEndTag;
            output.AddClass("field", HtmlEncoder.Default);
            output.Attributes.SetAttribute("data-field", string.Empty);
            output.Attributes.SetAttribute("data-select", string.Empty);
            output.Content.AppendHtml(label);
            output.Content.AppendHtml(control);
            output.Content.AppendHtml(button);
            AppendMessage(output, control);
        }


        private TagBuilder CreateSelect(Dictionary<string, object?> attributes)
        {
            var select = new TagBuilder("select");
            select.MergeAttributes(attributes);
            select.MergeAttribute("name", FieldName);
            select.MergeAttribute("id", FieldId);

            var empty = Markup.Element("option", text: Placeholder);
            empty.Attributes["value"] = string.Empty;
            select.InnerHtml.AppendHtml(empty);

            foreach (var item in Items ?? [])
            {
                var option = Markup.Element("option", text: item.Text);
                option.Attributes["value"] = item.Value ?? item.Text;
                if (item.Selected)
                {
                    option.Attributes["selected"] = "selected";
                }

                select.InnerHtml.AppendHtml(option);
            }

            return select;
        }
    }
}
