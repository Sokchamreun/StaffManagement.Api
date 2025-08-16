namespace StaffManagement.Domain.Extensions
{
    public static class ReflectionExtensions
    {
        public static T FindAttribute<T>(this Type type) where T : Attribute
        {
            return type.GetCustomAttributes(typeof(T), inherit: true).FirstOrDefault() as T;
        }

        public static IEnumerable<T> GetAttributes<T>(this Type type) where T : Attribute
        {
            return type.GetCustomAttributes(typeof(T), inherit: true) as IEnumerable<T>;
        }
    }
}
