using Microsoft.AspNetCore.Razor.TagHelpers;

namespace Diyametrik.Web.TagHelpers
{
    /// <summary>
    /// The moving sparks that stand for the agent. JavaScript copies the one in the chat window; <c>agent--thinking</c>
    /// makes them faster.
    /// </summary>
    [HtmlTargetElement("app-agent")]
    public sealed class AgentTagHelper : TagHelper
    {
        private const string Sparks =
            """
            <svg viewBox="0 0 48 48" fill="currentColor"><path d="M20 9c1.5 9 4.5 12 14 14-9.500 2-12.500 5-14 14-1.500-9-4.500-12-14-14 9.500-2 12.500-5 14-14z"/><path d="M37 5c.7 4 2 5.300 6 6-4 .7-5.300 2-6 6-.7-4-2-5.300-6-6 4-.7 5.300-2 6-6z"/><path d="M37 31c.7 4 2 5.300 6 6-4 .7-5.300 2-6 6-.7-4-2-5.300-6-6 4-.7 5.300-2 6-6z"/></svg>
            """;


        /// <inheritdoc />
        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            output.TagName = "span";
            output.TagMode = TagMode.StartTagAndEndTag;
            output.Attributes.SetAttribute("class", "agent");
            output.Attributes.SetAttribute("aria-hidden", "true");
            output.Content.SetHtmlContent(Sparks);
        }
    }
}
