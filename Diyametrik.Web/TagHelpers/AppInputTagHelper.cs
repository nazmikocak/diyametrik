using System.ComponentModel.DataAnnotations;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.TagHelpers;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Razor.TagHelpers;

namespace Diyametrik.Web.TagHelpers
{
    /// <summary>
    /// A labelled text field; with <c>rows</c> it becomes a text area.
    /// </summary>
    [HtmlTargetElement("app-input", TagStructure = TagStructure.WithoutEndTag)]
    public sealed class AppInputTagHelper : FieldTagHelper
    {
        public AppInputTagHelper(IHtmlGenerator generator) : base(generator)
        {
        }


        public string? Type { get; set; }
        public string? Value { get; set; }
        public int Rows { get; set; }
        public bool PasswordRules { get; set; }


        /// <inheritdoc />
        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            var attributes = TakeAttributes(output);
            attributes["class"] = "field__control";

            var control = CreateControl(attributes);
            var label = Markup.Element("label", "field__label", LabelText);
            label.Attributes["for"] = control.Attributes["id"];

            output.TagName = "div";
            output.TagMode = TagMode.StartTagAndEndTag;
            output.AddClass("field", HtmlEncoder.Default);
            output.Attributes.SetAttribute("data-field", string.Empty);
            output.Content.AppendHtml(label);

            control.Attributes.TryGetValue("type", out var type);
            if (string.Equals(type, "password", StringComparison.Ordinal))
            {
                var show = Markup.IconButton("eye", "Şifreyi Göster");
                show.Attributes["data-password-toggle"] = string.Empty;
                var box = Markup.Element("div", "field__password");
                box.InnerHtml.AppendHtml(control);
                box.InnerHtml.AppendHtml(show);
                output.Content.AppendHtml(box);
            }
            else
            {
                output.Content.AppendHtml(control);
            }

            if (string.Equals(type, "date", StringComparison.Ordinal))
            {
                // The calendar of the browser cannot be styled; date.js opens the one of the site.
                control.Attributes["class"] = "visually-hidden";
                control.Attributes["tabindex"] = "-1";
                control.Attributes["aria-hidden"] = "true";
                label.Attributes["id"] = $"{control.Attributes["id"]}-label";

                var button = Markup.ListButton("field__control field__control--date", "Seçin");
                button.Attributes["id"] = $"{control.Attributes["id"]}-button";
                button.Attributes["aria-haspopup"] = "dialog";
                button.Attributes["aria-labelledby"] = $"{control.Attributes["id"]}-label {control.Attributes["id"]}-button";
                button.InnerHtml.AppendHtml(Markup.Icon("calendar"));
                label.Attributes["for"] = button.Attributes["id"];
                output.Attributes.SetAttribute("data-date", string.Empty);
                output.Content.AppendHtml(button);
            }

            AppendMessage(output, control);

            if (PasswordRules)
            {
                var list = Markup.Element("ul", "password-rules");
                list.Attributes["data-password-rules"] = string.Empty;
                foreach (var (rule, text) in new[] { ("length", "En az 8 karakter"), ("upper", "Büyük harf"), ("lower", "Küçük harf"), ("digit", "Rakam") })
                {
                    var item = Markup.Element("li", text: text);
                    item.Attributes["data-rule"] = rule;
                    list.InnerHtml.AppendHtml(item);
                }

                output.Content.AppendHtml(list);
            }
        }


        private TagBuilder CreateControl(Dictionary<string, object?> attributes)
        {
            if (For is null)
            {
                var element = new TagBuilder(Rows > 0 ? "textarea" : "input");
                element.MergeAttributes(attributes);
                element.MergeAttribute("name", FieldName);
                element.MergeAttribute("id", FieldId);
                if (Rows > 0)
                {
                    element.MergeAttribute("rows", Rows.ToString());
                    element.InnerHtml.Append(Value ?? string.Empty);
                    return element;
                }

                element.TagRenderMode = TagRenderMode.SelfClosing;
                element.MergeAttribute("type", Type ?? "text");
                element.MergeAttribute("value", Value);
                return element;
            }

            if (Rows > 0)
            {
                return Generator.GenerateTextArea(ViewContext, For.ModelExplorer, For.Name, Rows, 0, attributes);
            }

            var type = Type ?? FindType(For);
            if (type.Equals("password"))
            {
                // The old password is never written back to the page.
                return Generator.GeneratePassword(ViewContext, For.ModelExplorer, For.Name, value: null, attributes);
            }

            attributes["type"] = type;
            var format = type switch
            {
                "date" => "{0:yyyy-MM-dd}",
                "time" => "{0:HH\\:mm}",
                _ => null
            };
            return Generator.GenerateTextBox(ViewContext, For.ModelExplorer, For.Name, Value ?? For.Model, format, attributes);
        }


        private static string FindType(ModelExpression expression)
        {
            return expression.Metadata.DataTypeName switch
            {
                nameof(DataType.Password) => "password",
                nameof(DataType.EmailAddress) => "email",
                nameof(DataType.PhoneNumber) => "tel",
                nameof(DataType.Date) => "date",
                nameof(DataType.Time) => "time",
                _ => System.Type.GetTypeCode(expression.Metadata.UnderlyingOrModelType) switch
                {
                    TypeCode.Int32 or TypeCode.Int64 or TypeCode.Decimal => "number",
                    TypeCode.DateTime => "date",
                    _ => "text"
                }
            };
        }
    }
}
