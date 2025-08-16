using DevExpress.Xpo;

namespace StaffManagement.Core.Generators;

public class SequenceGenerator
{
    static readonly string defaultFormat = "00000";
    public static string Generate<T>(XPBaseObject obj, string sequenceFormat, string prefix, string suffix, bool force)
    {
        if (obj.Session is NestedUnitOfWork || obj.Session.DataLayer == null || !(obj.Session.IsNewObject(obj) || force)
            || obj.Session.ObjectLayer is not SimpleObjectLayer)
        {
            return default;
        }

        int num = DistributedIdGenerator.Generate(obj.Session, typeof(T).FullName, prefix);

        return (string)Convert.ChangeType(string.Format("{0}{1}{2}", prefix, num.ToString(sequenceFormat), suffix), typeof(string)); ;
    }

    public static string Generate<T>(XPBaseObject obj, string sequenceFormat, string prefix, string suffix)
    {
        return Generate<T>(obj, sequenceFormat, prefix, suffix, false);
    }
    public static string Generate<T>(XPBaseObject obj, string prefix, string suffix)
    {
        return Generate<T>(obj, defaultFormat, prefix, suffix);
    }
    public static string Generate<T>(XPBaseObject obj, string prefix)
    {
        return Generate<T>(obj, prefix, string.Empty);
    }
    public static string Generate<T>(XPBaseObject obj)
    {
        return Generate<T>(obj, string.Empty);
    }
}
