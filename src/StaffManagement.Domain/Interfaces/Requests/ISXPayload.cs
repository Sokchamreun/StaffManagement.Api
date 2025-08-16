namespace StaffManagement.Domain.Interfaces.Requests;

public interface ISXPayload
{
}
public interface ISXGetPayload : ISXPayload
{
    int PageIndex { get; set; }
    int PageSize { get; set; }
}
