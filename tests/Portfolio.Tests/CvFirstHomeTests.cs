using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;
using Portfolio.Web.Content.Models;
using Portfolio.Web.Content.Repository;

namespace Portfolio.Tests;

/// <summary>The CV-first home (<c>home: cv</c>, <c>theme: light</c>) on a controlled content set, and the game home staying as it was.</summary>
public sealed class CvFirstHomeTests : IDisposable
{
    private readonly string _root = Path.Combine(Path.GetTempPath(), "portfolio-cvhome-" + Guid.NewGuid().ToString("N"));

    public CvFirstHomeTests()
    {
        Directory.CreateDirectory(Path.Combine(_root, "files"));
        File.WriteAllBytes(Path.Combine(_root, "files", "cv.pdf"), new byte[2048]);
        File.WriteAllText(Path.Combine(_root, "cv.yml"), """
            experience:
              - { title: RoleOne, organisation: OrgOne, place: P, start: June 2021, end: April 2022, points: [PointOne], tags: [TagOne] }
            education:
              - { title: DegreeOne, organisation: SchoolOne, place: P, start: 2018, end: 2023 }
            skills:
              - { group: GroupOne, items: [ItemA, ItemB] }
            languages:
              - { name: LangOne, level: LevelOne }
            """);
        WriteProject("inner", "tags: [StackOne]");
        WriteProject("outer", "url: https://example.com/game\ntags: [StackTwo]");
        WriteSite("theme: light\nhome: cv\neyebrow: Place\n");
    }

    public void Dispose() => Directory.Delete(_root, recursive: true);

    private void WriteSite(string extra) =>
        File.WriteAllText(Path.Combine(_root, "site.yml"), "name: Site Name\ntagline: Site Tagline\nintro: Site intro text.\nsocial:\n  - { label: GitHub, url: \"https://github.com/x\", kind: github }\n" + extra);

    private void WriteProject(string slug, string extra)
    {
        Directory.CreateDirectory(Path.Combine(_root, "projects", slug));
        File.WriteAllText(
            Path.Combine(_root, "projects", slug, "index.md"),
            $"---\ntitle: Title {slug}\nslug: {slug}\ntagline: Tagline {slug}\nroles: [dev]\nteam: solo\nengine: e\ncontext: c\ntype: solo\nsize: mini\n{extra}\n---\n");
    }

    private HttpClient Client() =>
        new WebApplicationFactory<Program>().WithWebHostBuilder(b => b.UseSetting("Content:Root", _root)).CreateClient();

    private static async Task<string> BodyAsync(HttpClient client, string path)
    {
        var response = await client.GetAsync(path);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return await response.Content.ReadAsStringAsync();
    }

    [Fact]
    public async Task Home_renders_the_cv_first_page_with_the_light_theme()
    {
        using var client = Client();

        var html = await BodyAsync(client, "/");

        Assert.Contains("<html lang=\"en\" data-theme=\"light\">", html);
        Assert.Contains("<title>Site Tagline - Site Name</title>", html);
        Assert.Contains("Site intro text.", html);
        Assert.Contains("RoleOne", html);
        Assert.Contains("DegreeOne", html);
        Assert.Contains("GroupOne", html);
        Assert.Contains("ItemA, ItemB", html);
        Assert.Contains("LangOne", html);
        Assert.Matches(@"ledger__date"">2021 (–|&#x2013;) 2022<", html);
    }

    [Fact]
    public async Task Home_renders_inline_markdown_in_the_intro()
    {
        File.WriteAllText(
            Path.Combine(_root, "site.yml"),
            "name: Site Name\ntagline: Site Tagline\nintro: I am **looking** for a *full-time* role.\ntheme: light\nhome: cv\n");
        using var client = Client();

        var html = await BodyAsync(client, "/");

        Assert.Contains("<p class=\"cv-intro__lead\" data-typing>I am <strong>looking</strong> for a <em>full-time</em> role.</p>", html);
        Assert.Contains("name=\"description\" content=\"I am looking for a full-time role.\"", html);
    }

    [Fact]
    public async Task Home_has_no_filter_bar_and_no_project_grid()
    {
        using var client = Client();

        var html = await BodyAsync(client, "/");

        Assert.DoesNotContain("filter-bar", html);
        Assert.DoesNotContain("project-grid", html);
        Assert.DoesNotContain("project-view", html);
    }

    [Fact]
    public async Task Project_cards_show_stack_tags_and_only_a_project_with_a_url_links_out()
    {
        using var client = Client();

        var html = await BodyAsync(client, "/");

        Assert.Contains("StackOne", html);
        Assert.Contains("StackTwo", html);
        var anchors = TestSite.Anchor().Matches(html).Select(m => m.Groups[1].Value + "|" + m.Groups[2].Value).ToList();
        var inner = Assert.Single(anchors, a => a.Contains("Title inner", StringComparison.Ordinal));
        Assert.Contains("href=\"/projects/inner\"", inner);
        Assert.DoesNotContain("target=", inner);
        Assert.DoesNotContain("opens in a new tab", inner);
        var outer = Assert.Single(anchors, a => a.Contains("Title outer", StringComparison.Ordinal));
        Assert.Contains("href=\"https://example.com/game\"", outer);
        Assert.Contains("target=\"_blank\"", outer);
        Assert.Contains("rel=\"noopener noreferrer\"", outer);
        Assert.Contains("ext-link__icon--external", outer);
        Assert.Contains("(opens in a new tab)", outer);
    }

    [Fact]
    public async Task Cv_page_and_project_pages_still_render_on_the_light_site()
    {
        using var client = Client();

        var cv = await BodyAsync(client, "/cv");
        var detail = await BodyAsync(client, "/projects/inner");

        Assert.Contains("data-theme=\"light\"", cv);
        Assert.Contains("CV of Site Name, site Tagline:", cv);
        Assert.Contains("data-theme=\"light\"", detail);
    }

    [Fact]
    public async Task Layout_uses_the_site_name_and_navigation_from_site_yml()
    {
        WriteSite("theme: light\nhome: cv\nnav:\n  - { label: Elsewhere, path: /#projects }\n");
        using var client = Client();

        var html = await BodyAsync(client, "/");

        Assert.Contains("<a class=\"site-brand__name\" href=\"/\">Site Name</a>", html);
        Assert.Contains("href=\"/#projects\"", html);
        Assert.Contains(">Elsewhere<", html);
    }

    [Fact]
    public async Task Home_without_the_pdf_has_no_download_button()
    {
        File.Delete(Path.Combine(_root, "files", "cv.pdf"));
        using var client = Client();

        var html = await BodyAsync(client, "/");

        Assert.DoesNotContain("Download CV", html);
    }

    [Fact]
    public async Task Default_site_has_no_theme_attribute_and_keeps_the_filter_bar()
    {
        WriteSite(string.Empty);
        using var client = Client();

        var html = await BodyAsync(client, "/");

        Assert.Contains("<html lang=\"en\">", html);
        Assert.DoesNotContain("data-theme", html);
        Assert.Contains("id=\"project-view\"", html);
        Assert.DoesNotContain("cv-intro", html);
    }

    [Fact]
    public void Host_refuses_an_invalid_theme_naming_file_and_field()
    {
        WriteSite("theme: sepia\n");
        using var factory = new WebApplicationFactory<Program>().WithWebHostBuilder(b => b.UseSetting("Content:Root", _root));

        var ex = Assert.ThrowsAny<Exception>(() => factory.CreateClient());

        var inner = Flatten(ex).OfType<ContentValidationException>().Single();
        Assert.Contains("site.yml: field 'theme'", inner.Message);
    }

    [Fact]
    public void Host_refuses_a_non_https_project_url_naming_file_and_field()
    {
        WriteProject("bad", "url: http://example.com");
        using var factory = new WebApplicationFactory<Program>().WithWebHostBuilder(b => b.UseSetting("Content:Root", _root));

        var ex = Assert.ThrowsAny<Exception>(() => factory.CreateClient());

        var inner = Flatten(ex).OfType<ContentValidationException>().Single();
        Assert.Contains("index.md: field 'url'", inner.Message);
    }

    private static IEnumerable<Exception> Flatten(Exception ex)
    {
        for (var e = ex; e is not null; e = e.InnerException)
        {
            yield return e;
        }
    }
}

public class CvDatesRangeTests
{
    [Theory]
    [InlineData("June 2021", "April 2022", "2021 – 2022")]
    [InlineData("2024", "2024", "2024")]
    [InlineData("March 2024", "Present", "2024 – Present")]
    public void Range_joins_the_years_and_collapses_a_single_year(string start, string end, string expected) =>
        Assert.Equal(expected, CvDates.Range(start, end));
}
