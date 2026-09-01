using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Poc.Shared.Grouping;

public class GroupingService
{
    private static readonly List<CatalogueTitle> TitlesResult =
    [
        new(1, "0", 0, new DateTime(2026,1,1)),
            new(1, "0", 0, new DateTime(2026,1,2)),

            new(0, "1", 0, new DateTime(2026,1,2)),
            new(0, "1", 0, new DateTime(2026,1,1)),

            new(0, "0", 1, new DateTime(2026,1,1)),
            new(0, "0", 1, new DateTime(2026,1,2)),

            new(1, "2", 3, new DateTime(2026,1,1)),

            new(4, "5", 6, new DateTime(2026,1,1)),
        ];

    public async Task<List<CatalogueTitle>> TestGroupedTitles()
    {
        var groupedTitles = TitlesResult
            .GroupBy(x => new { x.Isbn13, x.CurrencyId, x.LicenseModelId })
            .Select(g => g.OrderByDescending(y => y.DateModified).First())
            .ToList();

        return groupedTitles;
    }

    public async Task<List<CatalogueTitle>> TestUniqueTitles()
    {
        List<CatalogueTitle> uniqueTitles = [];

        var groupedTitles = TitlesResult
            .GroupBy(x => new { x.Isbn13, x.CurrencyId, x.LicenseModelId })
            .ToList();

        foreach (var titles in groupedTitles)
        {
            var orderedTitles = titles.OrderByDescending(y => y.DateModified).ToList();
            if (orderedTitles.Count < 1)
            {
                continue;
            }

            uniqueTitles.Add(titles.First());
            if (orderedTitles.Count < 2)
            {
                continue;
            }

            for (var i = 1; i < orderedTitles.Count; i++)
            {
                //_console.WriteLine($"Warning: {orderedTitles[i]}");
            }
        }

        return uniqueTitles;
    }
}