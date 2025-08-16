namespace StaffManagement.Domain.Models;

public interface ISXResultBaseModel<TDto> where TDto : class
{
    string Code { get; set; }
    string Message { get; set; }
    //bool IsSuccess { get; set; }
}

public class SXResultModel<TDto> : ISXResultBaseModel<TDto> where TDto : class
{
    public SXResultModel() { }

    public SXResultModel(TDto item)
    {
        Item = item;
    }
    public string Code { get; set; }
    public string Message { get; set; }
    public bool? IsSuccess { get; set; }
    public TDto Item { get; set; }
}

public class SXPageResultModel<TDto> : ISXResultBaseModel<TDto> where TDto : class
{
    public string Code { get; set; }
    public string Message { get; set; }
    public bool? IsSuccess { get; set; }
    public int PageIndex { get; set; }
    public int PageSize { get; set; }
    public int TotalItem { get; set; }
    public int TotalPage { get; set; }
    public bool HasPrevious => PageIndex > 1;
    public bool HasNext => PageIndex < TotalPage;
    public IEnumerable<TDto> Items { get; set; }
}