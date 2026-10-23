using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Diyametrik.Web.TagHelpers
{
    /// <summary>
    /// Small HTML parts that more than one component draws.
    /// </summary>
    public static class Markup
    {
        public static string ToneClass(Tone tone)
        {
            return $"tone-{tone.ToString().ToLowerInvariant()}";
        }


        /// <summary>
        /// Creates an element with an optional encoded text.
        /// </summary>
        public static TagBuilder Element(string name, string? cssClass = null, string? text = null)
        {
            var element = new TagBuilder(name);
            if (cssClass is not null)
            {
                element.Attributes["class"] = cssClass;
            }

            if (text is not null)
            {
                element.InnerHtml.Append(text);
            }

            return element;
        }


        /// <summary>
        /// Draws one symbol of <c>wwwroot/img/icons.svg</c>. It is hidden from screen readers; the text beside it speaks.
        /// </summary>
        public static IHtmlContent Icon(string name)
        {
            var svg = Element("svg", "icon");
            svg.Attributes["aria-hidden"] = "true";

            var use = new TagBuilder("use");
            use.Attributes["href"] = $"/img/icons.svg#{name}";
            svg.InnerHtml.AppendHtml(use);

            return svg;
        }


        /// <summary>
        /// Draws an icon on a colored square.
        /// </summary>
        public static IHtmlContent IconTile(string name, Tone tone, bool large = false)
        {
            var tile = Element("span", $"icon-tile {(large ? "icon-tile--large " : string.Empty)}{ToneClass(tone)}");
            tile.InnerHtml.AppendHtml(Icon(name));
            return tile;
        }


        /// <summary>
        /// Creates a square button that shows only an icon.
        /// </summary>
        public static TagBuilder IconButton(string icon, string label, string cssClass = "button button--quiet button--icon")
        {
            var button = Element("button", cssClass);
            button.Attributes["type"] = "button";
            button.Attributes["aria-label"] = label;
            button.Attributes["data-tip"] = label;
            button.InnerHtml.AppendHtml(Icon(icon));
            return button;
        }


        /// <summary>
        /// Creates a button that opens a list; <c>popup.js</c> draws the list itself.
        /// </summary>
        public static TagBuilder ListButton(string cssClass, string text)
        {
            var button = Element("button", cssClass);
            button.Attributes["type"] = "button";
            button.Attributes["aria-haspopup"] = "listbox";
            button.Attributes["aria-expanded"] = "false";
            button.InnerHtml.AppendHtml(Element("span", text: text));
            return button;
        }
    }
}
