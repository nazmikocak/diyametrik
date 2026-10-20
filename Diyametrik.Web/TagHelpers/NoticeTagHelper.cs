using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Mvc.TagHelpers;
using Microsoft.AspNetCore.Razor.TagHelpers;

namespace Diyametrik.Web.TagHelpers
{
    /// <summary>
    /// A box for a lasting state, such as no questions left for today.
    /// </summary>
    [HtmlTargetElement("app-notice")]
    public sealed class NoticeTagHelper : TagHelper
    {
        public Tone Tone { get; set; } = Tone.Primary;


        /// <inheritdoc />
        public override async Task ProcessAsync(TagHelperContext context, TagHelperOutput output)
        {
            var content = await output.GetChildContentAsync();
            var text = Markup.Element("div");
            text.InnerHtml.AppendHtml(content);

            output.TagName = "div";
            output.AddClass("notice", HtmlEncoder.Default);
            output.AddClass(Markup.ToneClass(Tone), HtmlEncoder.Default);
            output.Content.AppendHtml(Markup.Icon(Tone switch
            {
                Tone.Danger => "warning",
                _ => "info"
            }));
            output.Content.AppendHtml(text);
        }
    }
}
