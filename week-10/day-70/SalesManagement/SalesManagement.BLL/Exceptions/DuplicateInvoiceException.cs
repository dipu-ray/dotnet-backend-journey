
namespace SalesManagement.BLL.Exceptions
{
    public class DuplicateInvoiceException : InvalidOperationException
    {
        public DuplicateInvoiceException(string invoiceNumber)
            : base($"Invoice number '{invoiceNumber}' already exists.")
        {
        }
    }
}
