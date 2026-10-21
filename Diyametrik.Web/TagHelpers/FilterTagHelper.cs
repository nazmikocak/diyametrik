using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Razor.TagHelpers;

namespace Diyametrik.Web.TagHelpers
{
    /// <summary>
    /// The filter bar of a page; the button at the right end clears every <c>app-filter</c> inside it.
    /// </summary>
    /// <remarks><c>filter.js</c> keeps the choices in the address, so the same address opens the same view.</remarks>
    [HtmlTargetElement("app-filters")]
    public sealed class FiltersTagHelper : TagHelper
    {
        /// <summary>
        /// Written before each name in the address, so one page can hold two bars.
        /// </summary>
        public string? Prefix { get; set; }
        public string? Swatch { get; set; }


        /// <inheritdoc />
        public override async Task ProcessAsync(TagHelperContext context, TagHelperOutput output)
        {
            var content = await output.GetChildContentAsync();

            output.TagName = "div";
            output.Attributes.SetAttribute("class", string.IsNullOrEmpty(Swatch) ? "filters" : "filters filters--boxed");
            output.Attributes.SetAttribute("role", "group");
            output.Attributes.SetAttribute("aria-label", "Filtreler");
            output.Attributes.SetAttribute("data-filters", Prefix ?? string.Empty);

            var clear = Markup.IconButton("clear", "Filtreleri Temizle", "filters__item filters__clear");
            clear.Attributes["disabled"] = "disabled";
            clear.Attributes["data-sound"] = "clear";
            clear.InnerHtml.AppendHtml(Markup.Element("span", text: "Filtreleri Temizle"));

            if (string.IsNullOrEmpty(Swatch))
            {
                output.Content.AppendHtml(content);
                output.Content.AppendHtml(clear);
                return;
            }

            // filter.js writes the chosen options into the title.
            var header = Markup.Element("div", "filters__header");
            header.InnerHtml.AppendHtml(Markup.Element("i", Swatch));
            header.InnerHtml.AppendHtml(Markup.Element("h2", text: "Bütün Hastalar"));
            header.InnerHtml.AppendHtml(Markup.Element("span", $"badge {Markup.ToneClass(Tone.Neutral)}"));
            header.InnerHtml.AppendHtml(clear);
            output.Content.AppendHtml(header);
            output.Content.AppendHtml(content);
        }
    }


    /// <summary>
    /// One filter of the bar; more than one option can be chosen.
    /// </summary>
    [HtmlTargetElement("app-filter", ParentTag = "app-filters", Attributes = "name,label,items", TagStructure = TagStructure.WithoutEndTag)]
    public sealed class FilterTagHelper : TagHelper
    {
        public string Name { get; set; } = string.Empty;
        public string Label { get; set; } = string.Empty;
        public IEnumerable<SelectListItem> Items { get; set; } = [];


        /// <inheritdoc />
        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            var button = Markup.ListButton("filters__item", Label);
            button.Attributes["data-filter"] = Name;
            button.Attributes["data-label"] = Label;

            var count = Markup.Element("em", "filters__count");
            count.Attributes["hidden"] = "hidden";
            button.InnerHtml.AppendHtml(count);

            var options = Markup.Element("template");
            foreach (var item in Items)
            {
                var option = Markup.Element("option", text: item.Text);
                option.Attributes["value"] = item.Value ?? item.Text;
                options.InnerHtml.AppendHtml(option);
            }

            button.InnerHtml.AppendHtml(options);
            output.TagName = null;
            output.Content.SetHtmlContent(button);
        }
    }
}
