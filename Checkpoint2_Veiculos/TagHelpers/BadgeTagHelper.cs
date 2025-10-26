using Microsoft.AspNetCore.Razor.TagHelpers;

namespace Checkpoint2.Veiculos.TagHelpers
{
    // Usage: <badge type="success">Texto</badge>
    [HtmlTargetElement("badge")]
    public class BadgeTagHelper : TagHelper
    {
        public string Type { get; set; } = "secondary";
        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            output.TagName = "span";
            output.Attributes.SetAttribute("class", $"badge bg-{Type}");
            output.TagMode = TagMode.StartTagAndEndTag;
        }
    }
}
