using DevExpress.Xpo;
using StaffManagement.Domain.Constants;
using StaffManagement.Domain.Interfaces.Records;

namespace StaffManagement.Core.BusinessObjects;

[NonPersistent]
public class ComboCoreBase : CoreBase, ISXRecordCombo
{
    public ComboCoreBase(Session session) : base(session)
    {
    }

    [Persistent(PropertyNameConstant.SORT_INDEX)]
    public int SortIndex
    {
        get => GetPropertyValue<int>(nameof(SortIndex));
        set => SetPropertyValue(nameof(SortIndex), value);
    }

    [Persistent(PropertyNameConstant.IS_DEFAULT)]
    public bool IsDefault
    {
        get => GetPropertyValue<bool>(nameof(IsDefault));
        set => SetPropertyValue(nameof(IsDefault), value);
    }
}
