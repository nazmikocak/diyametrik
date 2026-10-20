using Microsoft.AspNetCore.Razor.TagHelpers;

namespace Diyametrik.Web.TagHelpers
{
    /// <summary>
    /// The title of an application page; the theme and sound buttons and the page's own buttons stand at the right.
    /// </summary>
    [HtmlTargetElement("app-page-header", Attributes = "title")]
    public sealed class PageHeaderTagHelper : TagHelper
    {
        public string Title { get; set; } = string.Empty;


        /// <inheritdoc />
        public override async Task ProcessAsync(TagHelperContext context, TagHelperOutput output)
        {
            var actions = await output.GetChildContentAsync();

            var theme = Markup.IconButton("moon", "Koyu Tema", "button button--secondary button--icon");
            theme.Attributes["data-theme-toggle"] = string.Empty;
            var sound = Markup.IconButton("sound", "Sesi Kapat", "button button--secondary button--icon");
            sound.Attributes["data-sound-toggle"] = string.Empty;

            output.TagName = "header";
            output.TagMode = TagMode.StartTagAndEndTag;
            output.Attributes.SetAttribute("class", "page-header");
            output.Content.AppendHtml(Markup.Element("h1", text: Title));
            output.Content.AppendHtml(theme);
            output.Content.AppendHtml(sound);
            output.Content.AppendHtml(actions);
        }
    }
}
