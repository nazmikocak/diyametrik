using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Mvc.TagHelpers;
using Microsoft.AspNetCore.Razor.TagHelpers;

namespace Diyametrik.Web.TagHelpers
{
    /// <summary>
    /// The card of every chart: title, menu and the drawing area that <c>chart.js</c> fills.
    /// </summary>
    [HtmlTargetElement("app-chart", Attributes = "name,title,columns", TagStructure = TagStructure.WithoutEndTag)]
    public sealed class ChartTagHelper : TagHelper
    {
        public string Name { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public int Columns { get; set; }
        public bool Tall { get; set; }


        /// <inheritdoc />
        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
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
        }
    }
}
