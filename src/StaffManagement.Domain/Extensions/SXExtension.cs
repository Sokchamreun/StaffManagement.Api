namespace StaffManagement.Domain.Extensions;

public static class SXExtension
{
    public static bool IsNullOrDefault<T>(this T arg)
    {
        // deal with normal scenarios
        if (arg == null)
        {
            return true;
        }

        if (Equals(arg, default(T)))
        {
            return true;
        }

        // deal with non-null nullables
        Type methodType = typeof(T);

        if (methodType == typeof(string))
        {
            return string.IsNullOrEmpty(arg.ToString());
        }
        else if (Nullable.GetUnderlyingType(methodType) != null)
        {
            return false;
        }

        // deal with boxed value types
        Type argumentType = arg.GetType();
        if (argumentType.IsValueType && argumentType != methodType)
        {
            object obj = Activator.CreateInstance(arg.GetType());
            return obj.Equals(arg);
        }

        return false;
    }

    public static IEnumerable<object> RemoveNullOrDefault(params object[] args)
    {
        return args.Where(x => x.IsNullOrDefault() == false);
    }

    public static IEnumerable<T> RemoveNullOrDefault<T>(params T[] args)
    {
        return args.Where(x => x.IsNullOrDefault() == false);
    }

    public static IEnumerable<T> RemoveNullOrDefault<T>(IEnumerable<T> args)
    {
        return args.Where(x => x.IsNullOrDefault() == false);
    }
}
