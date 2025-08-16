using StaffManagement.Domain;

namespace StaffManagement.Domain.Interfaces.Records;

public interface ISXRecordBase
{
    DateTime CreatedAt { get; set; }
    Guid? CreatedById { get; set; }
    string CreateBy { get; set; }
    DateTime? UpdatedAt { get; set; }
    Guid? UpdatedById { get; set; }
    string UpdatedBy { get; set; }
    DateTime? DeletedAt { get; set; }
    Guid? DeletedById { get; set; }
    string DeletedBy { get; set; }
    RecordStatus RecordStatus { get; set; }
}
