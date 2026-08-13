namespace Teretane.Application.Common.Exceptions
{
    public class NotFoundException : Exception
    {
        public NotFoundException(string entityName, object key)
            : base($"'{entityName}' sa Id-jem '{key}' nije pronađen.")
        {
        }
    }
}
