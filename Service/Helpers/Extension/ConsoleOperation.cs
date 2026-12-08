namespace Service.Helpers.Extension
{
    public class ConsoleOperation
    {
        protected void ExecuteWithErrorHandling(Action operation)
        {
            try
            {
                operation();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}
