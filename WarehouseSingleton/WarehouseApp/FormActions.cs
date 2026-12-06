using WarehouseLibrary;

namespace WarehouseApp;

internal static class FormActions
{
    internal static void Run(Form form, Logger logger, string description, Action? action)
    {
        try
        {
            logger.Write(description);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            MessageBox.Show(form, exception.Message, "Помилка журналу", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        try
        {
            action?.Invoke();
        }
        catch (Exception exception)
        {
            string message = exception.Message;
            try
            {
                logger.Write($"{description}. Помилка: {message}");
            }
            catch (Exception logException) when (logException is IOException or UnauthorizedAccessException)
            {
                message += Environment.NewLine + "Не вдалося записати помилку в журнал.";
            }

            MessageBox.Show(form, message, "Склад підприємства", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
