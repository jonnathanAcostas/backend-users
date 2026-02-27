namespace backend_user.Application.Exceptions;

public class NotFoundException : Exception
{
    public string Resource { get; }
    public object Key { get; }

    public NotFoundException(string resource, object key)
        : base($"{resource} with id '{key}' was not found.")
    {
        Resource = resource;
        Key = key;
    }
}
