namespace StaffManagement.Domain.Localizes;

public interface ISXLocalize
{
    /// <summary>
    /// Gets the localized message for the specified code.
    /// </summary>
    /// <param name="code">The message code.</param>
    /// <param name="args">Optional arguments for formatting the message.</param>
    /// <returns>The localized message.</returns>
    string this[string code, params object[] args] { get; }
}

public interface ISXEnLocalization : ISXLocalize
{
}

public interface ISXMessageCodeLocalization : ISXLocalize
{
}

public interface ISXLocalization : ISXLocalize
{
}

