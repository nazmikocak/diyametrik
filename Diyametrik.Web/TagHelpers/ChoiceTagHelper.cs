using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.TagHelpers;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Razor.TagHelpers;

namespace Diyametrik.Web.TagHelpers
{
    /// <summary>
    /// Check box and switch. The label is the content, so it may hold a link.
    /// </summary>
    [HtmlTargetElement("app-checkbox")]
    [HtmlTargetElement("app-switch")]
    public sealed class ChoiceTagHelper : FieldTagHelper
    {
        public ChoiceTagHelper(IHtmlGenerator generator) : base(generator)
        {
        }


        public object? Value { get; set; }
        public bool Checked { get; set; }


        /// <inheritdoc />
        public override async Task ProcessAsync(TagHelperContext context, TagHelperOutput output)
        {
            var content = await output.GetChildContentAsync();
            var isSwitch = context.TagName.Equals("app-switch", StringComparison.OrdinalIgnoreCase);

            var attributes = TakeAttributes(output);
            attributes["class"] = isSwitch ? "choice__control choice__control--switch" : "choice__control";
            if (isSwitch)
            {
                attributes["role"] = "switch";
            }

            var control = CreateControl(attributes);
            var text = Markup.Element("span", "choice__label");
            if (content.IsEmptyOrWhiteSpace)
            {
                text.InnerHtml.Append(LabelText ?? string.Empty);
            }
            else
            {
                text.InnerHtml.AppendHtml(content);
            }

            var label = Markup.Element("label", "choice");
            label.InnerHtml.AppendHtml(control);
            label.InnerHtml.AppendHtml(text);

            output.TagName = "div";
            output.TagMode = TagMode.StartTagAndEndTag;
            output.AddClass("field", HtmlEncoder.Default);
            output.Attributes.SetAttribute("data-field", string.Empty);
            output.Content.AppendHtml(label);
            AppendMessage(output, control);

            if (For is not null)
            {
                // An unchecked box sends nothing; the hidden field sends false.
                output.PostElement.AppendHtml(Generator.GenerateHiddenForCheckbox(ViewContext, For.ModelExplorer, For.Name));
            }
        }


        private TagBuilder CreateControl(Dictionary<string, object?> attributes)
        {
            if (For is not null)
            {
                var checkBox = Generator.GenerateCheckBox(ViewContext, For.ModelExplorer, For.Name, isChecked: null, attributes);
                // Every bool counts as required, although "unchecked" is a valid answer.
                checkBox.Attributes.Remove("data-val-required");
                return checkBox;
            }

            var control = new TagBuilder("input") { TagRenderMode = TagRenderMode.SelfClosing };
            control.MergeAttributes(attributes);
            control.MergeAttribute("type", "checkbox");
            control.MergeAttribute("name", FieldName);
            control.MergeAttribute("id", FieldId);
            control.MergeAttribute("value", Value?.ToString() ?? "true");
            if (Checked)
            {
                control.MergeAttribute("checked", "checked");
            }

            return control;
        }
    }
}
