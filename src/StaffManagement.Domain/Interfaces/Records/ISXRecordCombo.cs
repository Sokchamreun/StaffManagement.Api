using StaffManagement.Domain.Interfaces.Infras;

namespace StaffManagement.Domain.Interfaces.Records;

public interface ISXRecordCombo : ISXSortIndex
{
    bool IsDefault { get; set; }
}
