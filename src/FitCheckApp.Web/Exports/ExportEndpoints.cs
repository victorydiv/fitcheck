using FitCheckApp.Core;
using FitCheckApp.Data;

namespace FitCheckApp.Web.Exports;

/// <summary>File downloads: a comparison as an Excel workbook, and its heat map as an SVG.</summary>
public static class ExportEndpoints
{
    public static void MapExportEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/export/capabilities/{category}.xlsx", async (string category, FitCheckService svc, bool? retired, int? profile, string? apps) =>
            Enum.TryParse<AppCategory>(category, true, out var c) && Enum.IsDefined(c)
                ? Results.File(CapabilityExport.ToXlsx(await svc.GetCapabilityMatrixAsync(c, retired == true, profile, only: CapabilityMatrix.ParseIds(apps))),
                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"{c}-features-{svc.Today:yyyy-MM-dd}.xlsx")
                : Results.NotFound());

        app.MapGet("/export/capabilities/{category}/heatmap.svg", async (string category, FitCheckService svc, bool? transpose, bool? retired, bool? download, string? apps) =>
        {
            if (!Enum.TryParse<AppCategory>(category, true, out var c) || !Enum.IsDefined(c)) return Results.NotFound();
            var svg = CapabilityHeatmapSvg.Render(await svc.GetCapabilityMatrixAsync(c, retired == true, only: CapabilityMatrix.ParseIds(apps)),
                $"{AppText.Label(c)}: feature heat map", transpose == true);
            var bytes = System.Text.Encoding.UTF8.GetBytes(svg);
            return download == true ? Results.File(bytes, "image/svg+xml", $"{c}-heatmap.svg") : Results.Bytes(bytes, "image/svg+xml");
        });
    }
}
