namespace ClinicSystem.Exceptions
{
    public class NotFoundException : AppException
    {
        public NotFoundException(string message):base( message ,statusCode:StatusCodes.Status404NotFound)
        {

        }
    }
}
