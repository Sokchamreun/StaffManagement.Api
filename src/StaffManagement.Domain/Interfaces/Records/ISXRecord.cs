namespace StaffManagement.Domain.Interfaces.Records;

public interface ISXRecord : ISXRecordKey, ISXRecordBase
{
    string TableName { get; }
    bool IsNewObject { get; }
    int Version { get; set; }
}
