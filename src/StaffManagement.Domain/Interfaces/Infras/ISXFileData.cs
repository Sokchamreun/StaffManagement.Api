using StaffManagement.Domain;
using StaffManagement.Domain.Interfaces.Records;

namespace StaffManagement.Domain.Interfaces.Infras;

public interface ISXFileData : ISXRecordKey
{
    string Name { get; set; }
    string FileName { get; set; }
    string Path { get; set; }
    string ContentType { get; set; }
    double Size { get; set; }
    Privacy Privacy { get; set; }
}
