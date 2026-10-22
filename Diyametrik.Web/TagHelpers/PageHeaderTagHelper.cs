using Microsoft.AspNetCore.Razor.TagHelpers;

namespace Diyametrik.Web.TagHelpers
{
    /// <summary>
    /// The title of an application page; the theme and sound buttons and the page's own buttons stand at the right.
    /// <c>app-page-tools</c> inside it goes to the left of these buttons.
    /// </summary>
    [HtmlTargetElement("app-page-header", Attributes = "title")]
    public sealed class PageHeaderTagHelper : TagHelper
    {
        public string Title { get; set; } = string.Empty;
        public string? Badge { get; set; }
        public string? BackHref { get; set; }
        public string? BackLabel { get; set; }

        /// <summary>
        /// Leaves the sound button out; <c>sound.js</c> plays nothing on a page without it.
        /// </summary>
        public bool Silent { get; set; }


        /// <inheritdoc />
        public override async Task ProcessAsync(TagHelperContext context, TagHelperOutput output)
        {
            var tools = new SlotContent();
            context.Items[typeof(SlotContent)] = tools;
            var actions = await output.GetChildContentAsync();

            var theme = Markup.IconButton("moon", "Koyu Tema", "button button--secondary button--icon");
            theme.Attributes["data-theme-toggle"] = string.Empty;
            var sound = Markup.IconButton("sound", "Sesi Kapat", "button button--secondary button--icon");
            sound.Attributes["data-sound-toggle"] = string.Empty;

            output.TagName = "header";
            output.TagMode = TagMode.StartTagAndEndTag;
            output.Attributes.SetAttribute("class", "page-header");
            if (BackHref is not null)
            {
                var back = Markup.Element("a", "button button--secondary button--icon");
                back.Attributes["href"] = BackHref;
                back.Attributes["aria-label"] = BackLabel;
                back.Attributes["data-tip"] = BackLabel;
                back.Attributes["data-navigate"] = string.Empty;
                back.Attributes["data-sound"] = "back";
                back.Attributes["data-back"] = string.Empty;
                back.InnerHtml.AppendHtml(Markup.Icon("chevron-left"));
                output.Content.AppendHtml(back);
            }

            var title = Markup.Element("div", "page-header__title");
            title.InnerHtml.AppendHtml(Markup.Element("h1", text: Title));
            if (Badge is not null)
            {
                title.InnerHtml.AppendHtml(Markup.Element("span", $"badge {Markup.ToneClass(Tone.Neutral)}", Badge));
            }

            output.Content.AppendHtml(title);
            if (tools.Html is not null)
            {
                output.Content.AppendHtml(tools.Html);
            }

            output.Content.AppendHtml(theme);
            if (!Silent)
            {
                output.Content.AppendHtml(sound);
            }

            output.Content.AppendHtml(actions);
        }
    }
}
