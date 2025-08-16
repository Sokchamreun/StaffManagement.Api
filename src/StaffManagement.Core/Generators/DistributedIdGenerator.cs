using DevExpress.Data.Filtering;
using DevExpress.Xpo.DB.Exceptions;
using DevExpress.Xpo;
using StaffManagement.Core.BusinessObjects.Generators;

namespace StaffManagement.Core.Generators;

public class DistributedIdGenerator
{
    public const int MaxIdGenerationAttemptsCounter = 7;

    public static int Generate(Session session, string seqType, string serverPrefix)
    {
        int num = 1;
        while (true)
        {
            try
            {
                CriteriaOperator criteriaOperator = serverPrefix != null ?
                    new BinaryOperator(nameof(OidGenerator.Prefix), serverPrefix) : new NullOperator(nameof(OidGenerator.Prefix));
                OidGenerator oidGenerator = session.FindObject<OidGenerator>(new GroupOperator(
                [
                        new BinaryOperator(nameof(OidGenerator.Type), seqType), criteriaOperator
                ]));
                oidGenerator ??= new OidGenerator(session)
                {
                    Type = seqType,
                    Prefix = serverPrefix ?? string.Empty
                };
                ++oidGenerator.Oid;
                oidGenerator.Save();
                return oidGenerator.Oid;
            }
            catch (LockingException)
            {
                if (num >= 7)
                {
                    throw;
                }
            }

            ++num;
        }
    }

    public static int Generate(Session session, string seqType)
        => Generate(session, seqType, string.Empty);
}
