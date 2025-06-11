namespace Aims.Application.Repositories;

public class DataTableRequest
{
    public DataTableRequest(int draw, int start, int pagesize, string? sortcolumn, string? sortcolumndirection, string? searchvalue)
    {
        this.Draw = draw;
        this.Start = start;
        this.PageSize = pagesize;
        this.SortColumn = sortcolumn;
        this.SortColumnDirection = sortcolumndirection;
        this.SearchValue = searchvalue;
    }

    public int Draw { get; set; }
    public int Start { get; set; }

    public int PageSize { get; set; }
    public string? SortColumn { get; set; }
    public string? SortColumnDirection { get; set; }
    public string? SearchValue { get; set; }

}