using Aims.Application.Repositories;
using AutoMapper;
using HCML.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace HCML.Web.Controllers;

public class SearchController : BaseController
{
    public SearchController(IUnitOfWork unitOf, IMapper mapper) : base(unitOf, mapper)
    {
    }
    //public SearchResultCollection   Results { get; set; }

    public IActionResult Index(ModelSearchResult model)
    {
        var res = new ModelSearchResult();
        if (string.IsNullOrEmpty(model.Q))
        {
            //Results = new SearchResultCollection();
        }

        //Log.Information("Searching for :"+model.Q);
        //Results = _searchManager.Search(model.Q,0,100, Searchable.AnalyzedFields.Values.ToArray());
        //foreach (var result in Results.Data)
        //{
        //    result.Parse(x =>
        //        {
        //            result.ComponentType = x.Get(Searchable.FieldStrings[Searchable.Field.ComponentType]);
        //            result.DescriptionPath = x.Get(Searchable.FieldStrings[Searchable.Field.DescriptionPath]);
        //            result.LinkText = x.Get(Searchable.FieldStrings[Searchable.Field.Title]);
        //            result.LinkHref = x.Get(Searchable.FieldStrings[Searchable.Field.Href]);
        //        });
        //}
        //res.ResultCollection = Results;
        res.Q = model.Q;
        return View(res);
    }
    // [HttpPost]
    // public IActionResult Index(string q)
    // {
    //     Results = _searchManager.Search(q,0,100, Searchable.AnalyzedFields.Values.ToArray());
    //     foreach (var result in Results.Data)
    //     {
    //         result.Parse(x =>
    //             {
    //                 result.DescriptionPath = x.Get(Searchable.FieldStrings[Searchable.Field.DescriptionPath]);
    //                 result.LinkText = x.Get(Searchable.FieldStrings[Searchable.Field.Title]);
    //                 result.LinkHref = x.Get(Searchable.FieldStrings[Searchable.Field.Href]);
    //             });
    //     }
    //     return View(Results);
    //     //return RedirectToAction("Result", new{@q=q});
    // }


    // public IActionResult Result([FromQuery]string q)
    // {
    //     
    //     Results = _searchManager.Search(q,0,100, Searchable.AnalyzedFields.Values.ToArray());
    //     return View(Results);
    // }
}