namespace Aims.Application.Repositories;

public class DataTableResponse<TDataModel> where TDataModel : class
{
    public DataTableResponse()
    {
    }

    public DataTableResponse(IEnumerable<TDataModel> data)
    {
        this.Data = data;
    }

    public int Draw { get; set; }
    public int RecordsTotal { get; set; }
    public int RecordsFiltered { get; set; }

    public IEnumerable<TDataModel> Data { get; set; } = new List<TDataModel>();
}