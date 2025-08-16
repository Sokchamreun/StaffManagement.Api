using DevExpress.Xpo;
using DevExpress.Xpo.Metadata;
using StaffManagement.Domain.Constants;
using StaffManagement.Core.BusinessObjects;
using StaffManagement.Core.BusinessObjects.Generators;
using System.Reflection;
using StaffManagement.Core.BusinessObjects.DataManagements;

namespace StaffManagement.Core;

public class EntityContainer
{
    public static Type[] Get
        => typeof(EntityContainer).Assembly.GetTypes().Where(t =>
            (t.IsSubclassOf(typeof(CoreBase)) || t.IsSubclassOf(typeof(ComboCoreBase)) || t.IsSubclassOf(typeof(XPBaseObject))) && t.IsDefined(typeof(PersistentAttribute))).ToArray();

    public static (XPDictionary dic, IEnumerable<XPClassInfo> items) GetAsTypeInfo
        => TypeToClassInfo(Get);

    public static (XPDictionary dic, IEnumerable<XPClassInfo> items) TypeToClassInfo(Type[] entities)
    {
        XPDictionary dic = new ReflectionDictionary();
        var result = new List<XPClassInfo>();
        foreach (var entity in entities)
        {
            result.Add(dic.GetClassInfo(entity));
        }

        return (dic, result);
    }
}
