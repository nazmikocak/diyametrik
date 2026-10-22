using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Mvc.TagHelpers;
using Microsoft.AspNetCore.Razor.TagHelpers;

namespace Diyametrik.Web.TagHelpers
{
    /// <summary>
    /// The card of every chart: title, menu and the drawing area that <c>chart.js</c> fills. Its own content, such as
    /// the sliders of the simulator, stands beside the drawing.
    /// </summary>
    [HtmlTargetElement("app-chart", Attributes = "name,title,columns")]
    public sealed class ChartTagHelper : TagHelper
    {
        public string Name { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public int Columns { get; set; }
        public bool Tall { get; set; }


        /// <inheritdoc />
        public override async Task ProcessAsync(TagHelperContext context, TagHelperOutput output)
        {
            var content = await output.GetChildContentAsync();

            output.TagName = "section";
            output.TagMode = TagMode.StartTagAndEndTag;
            output.AddClass("card", HtmlEncoder.Default);
            output.AddClass("chart-card", HtmlEncoder.Default);
            output.AddClass($"grid__{Columns}", HtmlEncoder.Default);
            output.Attributes.SetAttribute("data-chart", Name);

            var menu = Markup.IconButton("more", $"{Title} Menüsü");
            menu.Attributes["data-chart-menu"] = string.Empty;
            menu.Attributes["aria-haspopup"] = "menu";
            menu.Attributes["aria-expanded"] = "false";

            var header = Markup.Element("div", "card__header");
            header.InnerHtml.AppendHtml(Markup.Element("h2", text: Title));
            header.InnerHtml.AppendHtml(menu);

            var area = Markup.Element("div", Tall ? "chart chart--tall" : "chart");
            area.Attributes["role"] = "img";
            area.Attributes["aria-label"] = Title;

            output.Content.AppendHtml(header);
            output.Content.AppendHtml(area);
            if (!content.IsEmptyOrWhiteSpace)
            {
                output.AddClass("chart-card--split", HtmlEncoder.Default);
                var side = Markup.Element("div", "chart-card__side");
                side.InnerHtml.AppendHtml(content);
                output.Content.AppendHtml(side);
            }
        }
    }
}
