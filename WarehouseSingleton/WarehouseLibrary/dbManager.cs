using MySql.Data.MySqlClient;

namespace WarehouseLibrary;

public sealed class dbManager
{
    public static dbManager Instance { get; } = new dbManager();

    private readonly Logger _logger;
    private volatile string? _connectionString;

    public bool IsConfigured => _connectionString != null;

    private dbManager()
    {
        _logger = Logger.Instance;
    }

    public void Connect(string server, uint port, string user, string password)
    {
        if (string.IsNullOrWhiteSpace(server) || string.IsNullOrWhiteSpace(user))
        {
            throw new ArgumentException("Вкажіть сервер і користувача MySQL.");
        }

        var settings = new MySqlConnectionStringBuilder
        {
            Server = server,
            Port = port,
            UserID = user,
            Password = password,
            Database = "warehouse",
            ConnectionTimeout = 5
        };

        try
        {
            using var connection = new MySqlConnection(settings.ConnectionString);
            connection.Open();
            using var command = new MySqlCommand("SELECT id, name, quantity FROM products LIMIT 0", connection);
            using var reader = command.ExecuteReader();
        }
        catch (MySqlException exception) when (exception.Number is 1049 or 1146)
        {
            _logger.Write("БД: не знайдено схему warehouse або таблицю products.");
            throw new InvalidOperationException("Виконайте скрипт database/warehouse.sql у MySQL Workbench.", exception);
        }
        catch (MySqlException exception)
        {
            _logger.Write($"БД: помилка підключення до MySQL (код {exception.Number}).");
            throw;
        }

        _logger.Write("БД: підключено до MySQL, схема warehouse.");
        _connectionString = settings.ConnectionString;
    }

    public Product[] GetProducts()
    {
        var products = new List<Product>();
        WithConnection("БД: перегляд залишків", connection =>
        {
            using var command = new MySqlCommand("SELECT id, name, quantity FROM products ORDER BY id", connection);
            using MySqlDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                products.Add(new Product(reader.GetInt32(0), reader.GetString(1), reader.GetInt32(2)));
            }
        });
        return products.ToArray();
    }

    public void ReceiveStock(int productId, int quantity)
    {
        ChangeStock(productId, quantity, true);
    }

    public void IssueStock(int productId, int quantity)
    {
        ChangeStock(productId, quantity, false);
    }

    private void ChangeStock(int productId, int quantity, bool isReceipt)
    {
        string action = isReceipt ? "надходження" : "видача";
        WithConnection($"БД: {action}, товар №{productId}, кількість {quantity}", connection =>
        {
            if (quantity <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(quantity), "Кількість має бути більшою за нуль.");
            }

            string sql = isReceipt
                ? "UPDATE products SET quantity = quantity + @amount WHERE id = @id AND quantity <= @maximum"
                : "UPDATE products SET quantity = quantity - @amount WHERE id = @id AND quantity >= @amount";

            using var command = new MySqlCommand(sql, connection);
            command.Parameters.Add("@id", MySqlDbType.Int32).Value = productId;
            command.Parameters.Add("@amount", MySqlDbType.Int32).Value = quantity;
            if (isReceipt)
            {
                command.Parameters.Add("@maximum", MySqlDbType.Int32).Value = int.MaxValue - quantity;
            }

            if (command.ExecuteNonQuery() == 0)
            {
                throw new InvalidOperationException(isReceipt
                    ? "Товар не знайдено або перевищено допустимий залишок."
                    : "Товар не знайдено або на складі недостатньо одиниць.");
            }
        });
    }

    private void WithConnection(string action, Action<MySqlConnection> operation)
    {
        string connectionString = _connectionString
            ?? throw new InvalidOperationException("Спочатку підключіться до MySQL.");

        try
        {
            using var connection = new MySqlConnection(connectionString);
            connection.Open();
            operation(connection);
        }
        catch (Exception exception)
        {
            _logger.Write($"{action}. Помилка: {exception.Message}");
            throw;
        }

        try
        {
            _logger.Write($"{action}. Виконано.");
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            throw new InvalidOperationException(
                "Операцію в БД виконано, але записати її в журнал не вдалося.", exception);
        }
    }
}
