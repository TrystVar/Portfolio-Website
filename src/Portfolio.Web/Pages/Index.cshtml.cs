using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Portfolio.Web.Content.Media;
using Portfolio.Web.Content.Models;
using Portfolio.Web.Content.Rendering;
using Portfolio.Web.Content.Repository;
using Portfolio.Web.Filtering;

namespace Portfolio.Web.Pages;

public class IndexModel(IContentStore content, ContentRootPath contentRoot) : PageModel
{
    /// <summary>True when site.yml says <c>home: cv</c>: the CV-first home, with no filter bar and no project grid.</summary>
    public bool IsCvHome { get; } = content.Site.Home == HomeLayout.Cv;

    /// <summary>The CV-first home headline: the site tagline.</summary>
    public string Headline { get; } = content.Site.Tagline;

    public string? Eyebrow { get; } = content.Site.Eyebrow;

    public IReadOnlyList<ProjectLink> Social { get; } = content.Site.Social;

    public CvProfile Cv { get; } = content.Cv;

    /// <summary>Every visible project, in the loader's order. Used by the CV-first home only.</summary>
    public IReadOnlyList<Project> Projects { get; } = content.Projects;

    /// <summary>The CV PDF, or null when it is not uploaded (the download button is then not shown).</summary>
    public CvPdf? Pdf { get; private set; }

    /// <summary>All visible full projects (the card grid), in the loader's order (featured, then order, then title). Non-matching ones are rendered <c>hidden</c> so filter.js can reveal them.</summary>
    public IReadOnlyList<Project> FullProjects { get; private set; } = [];

    /// <summary>All visible mini projects (capsules below the grid), in the loader's order. Non-matching ones are rendered <c>hidden</c>.</summary>
    public IReadOnlyList<Project> MiniProjects { get; private set; } = [];

    /// <summary>Slugs of the projects that match the current filter.</summary>
    public IReadOnlySet<string> MatchingSlugs { get; private set; } = new HashSet<string>();

    /// <summary>The valid role groups in the query (space-separated), kept by filter.js even when no chip exists for them.</summary>
    public string ActiveRoles { get; private set; } = "";

    /// <summary>The valid types in the query (space-separated).</summary>
    public string ActiveTypes { get; private set; } = "";

    public IReadOnlyList<FilterChip> RoleChips { get; private set; } = [];

    public IReadOnlyList<FilterChip> TypeChips { get; private set; } = [];

    /// <summary>True when at least one valid role or type filter is applied.</summary>
    public bool IsFiltered { get; private set; }

    /// <summary>The approved intro: the banner's lead line, with inline Markdown rendered and raw HTML escaped.</summary>
    public HtmlString Intro { get; } = new(MarkdownRenderer.RenderInline(content.Site.Intro));

    public void OnGet(string[]? role, string[]? type)
    {
        if (IsCvHome)
        {
            Pdf = CvPdf.Find(contentRoot.Value);
            return;
        }

        var query = FilterQuery.Parse(role, type);
        var result = ProjectFilter.Apply(content.Projects, query);
        FullProjects = content.Projects.Where(p => p.Size == ProjectSize.Full).ToList();
        MiniProjects = content.Projects.Where(p => p.Size == ProjectSize.Mini).ToList();
        MatchingSlugs = result.Projects.Select(p => p.Slug).ToHashSet();
        ActiveRoles = string.Join(' ', query.Roles.Select(RoleGroups.QueryValue));
        ActiveTypes = string.Join(' ', query.Types.Select(FilterQuery.TypeQueryValue));
        RoleChips = result.RoleChips;
        TypeChips = result.TypeChips;
        IsFiltered = query.IsActive;
    }
}
