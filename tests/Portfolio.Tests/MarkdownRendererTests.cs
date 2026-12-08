using Portfolio.Web.Content.Rendering;

namespace Portfolio.Tests;

public class MarkdownRendererTests
{
    [Theory]
    [InlineData("<script>alert(1)</script>", "<script")]
    [InlineData("<img src=x onerror=alert(1)>", "<img")]
    [InlineData("hello <b>bold</b>", "<b>")]
    [InlineData("<div onclick=\"x()\">hi</div>", "<div")]
    public void Raw_html_is_not_live(string markdown, string forbidden)
    {
        var html = MarkdownRenderer.Render(markdown);

        Assert.DoesNotContain(forbidden, html, StringComparison.OrdinalIgnoreCase);
    }

    [Theory]
    [InlineData("[x](javascript:alert(1))")]
    [InlineData("[x](JavaScript:alert(1))")]
    [InlineData("[x](vbscript:msgbox(1))")]
    [InlineData("[x](data:text/html;base64,PHNjcmlwdD4=)")]
    [InlineData("![x](javascript:alert(1))")]
    public void Dangerous_link_schemes_are_not_live(string markdown)
    {
        var html = MarkdownRenderer.Render(markdown);

        Assert.DoesNotContain("javascript:", html, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("vbscript:", html, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("data:text", html, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Unsafe_image_becomes_its_alt_text_not_an_img()
    {
        var html = MarkdownRenderer.Render("![a *cool* shot](javascript:alert(1))");

        Assert.DoesNotContain("<img", html, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("src=\"#\"", html, StringComparison.Ordinal);
        Assert.Contains("a cool shot", html, StringComparison.Ordinal);
    }

    [Fact]
    public void Safe_links_are_kept()
    {
        var html = MarkdownRenderer.Render("[a](https://example.com/x) [b](/rel) [c](mailto:a@b.c)");

        Assert.Contains("href=\"https://example.com/x\"", html);
        Assert.Contains("href=\"/rel\"", html);
        Assert.Contains("href=\"mailto:a@b.c\"", html);
    }

    [Fact]
    public void Headings_and_paragraphs_render()
    {
        var html = MarkdownRenderer.Render("## Title\n\nSome *text*.");

        Assert.Contains("<h2", html);
        Assert.Contains("Title</h2>", html);
        Assert.Contains("<p>Some <em>text</em>.</p>", html);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("\n\t \r\n")]
    public void Empty_or_whitespace_returns_empty(string markdown)
    {
        Assert.Equal(string.Empty, MarkdownRenderer.Render(markdown));
    }

    [Fact]
    public void Body_without_headings_is_plain_paragraphs()
    {
        var html = MarkdownRenderer.Render("Just words.");

        Assert.Equal("<p>Just words.</p>", html.Trim());
    }
}

public class MarkdownRendererInlineTests
{
    [Fact]
    public void Emphasis_renders_without_a_paragraph_wrapper()
    {
        var html = MarkdownRenderer.RenderInline("I am **looking** for a *full-time* role.");

        Assert.Equal("I am <strong>looking</strong> for a <em>full-time</em> role.", html);
    }

    [Theory]
    [InlineData("<script>alert(1)</script>", "<script")]
    [InlineData("hello <b>bold</b>", "<b>")]
    public void Raw_html_is_not_live(string markdown, string forbidden)
    {
        var html = MarkdownRenderer.RenderInline(markdown);

        Assert.DoesNotContain(forbidden, html, StringComparison.OrdinalIgnoreCase);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Empty_or_whitespace_returns_empty(string markdown)
    {
        Assert.Equal(string.Empty, MarkdownRenderer.RenderInline(markdown));
    }

    [Theory]
    [InlineData("## Heading")]
    [InlineData("- one\n- two")]
    [InlineData("first\n\nsecond")]
    public void Content_that_is_not_a_single_paragraph_returns_escaped_text(string markdown)
    {
        Assert.Equal(System.Net.WebUtility.HtmlEncode(markdown), MarkdownRenderer.RenderInline(markdown));
    }

    [Fact]
    public void Plain_text_drops_emphasis_and_link_targets_for_a_meta_description()
    {
        var text = MarkdownRenderer.ToPlainText("I am **looking** for a [full-time](https://example.com) role.");

        Assert.Equal("I am looking for a full-time role.", text);
    }
}

public class MarkdownRendererExternalLinkTests
{
    [Theory]
    [InlineData("[x](https://example.com/a)")]
    [InlineData("[x](http://example.com/a)")]
    public void Absolute_links_open_in_a_new_tab_safely_with_hidden_text(string markdown)
    {
        var html = MarkdownRenderer.Render(markdown);

        Assert.Contains("target=\"_blank\"", html);
        Assert.Contains("rel=\"noopener noreferrer\"", html);
        Assert.Contains("<span class=\"visually-hidden\"> (opens in a new tab)</span>", html);
    }

    [Theory]
    [InlineData("[x](/projects/a)")]
    [InlineData("[x](#top)")]
    [InlineData("[x](javascript:alert(1))")]
    [InlineData("[x](mailto:a@b.co)")]
    public void Relative_mail_and_neutralised_links_stay_in_the_same_tab(string markdown)
    {
        var html = MarkdownRenderer.Render(markdown);

        Assert.DoesNotContain("_blank", html);
        Assert.DoesNotContain("opens in a new tab", html);
    }
}
