using System;

namespace CodingQuiz.DP.Cascade.CascadeAdvance
{
    internal class FluentSQLConnection : 
        IServerSelectionStage,
        IDatabaseSelectionStage,
        IUserSelectionStage,
        IPasswordSelectionStage,
        IConnectionInitializerStage
    {
        private string _server;
        private string _database;
        private string _user;
        private string _password;

        //Private Constructor
        private FluentSQLConnection() { }

        public static IServerSelectionStage CreateConnection(Action<ConnectionConfiguration> config)
        { 
            var configuration = new ConnectionConfiguration();
            config?.Invoke(configuration);
            return new FluentSQLConnection();
        }

        public IDatabaseSelectionStage ForServer(string server)
        {
            _server = server;
            return this;
        }

        public IUserSelectionStage AndDatabase(string database)
        {
            _database = database;
            return this;
        }

        public IPasswordSelectionStage AsUser(string user)
        {
            _user= user;
            return this;
        }

        public IConnectionInitializerStage WithPassword(string password)
        {
            _password = password;
            return this;
        }

        public void Connect()
        {
            Console.WriteLine($"Server: {_server}");
            Console.WriteLine($"Database: {_database}");
            Console.WriteLine($"User: {_user}");
            Console.WriteLine($"Password: {_password}");
        }
    }

    public interface IServerSelectionStage
    {
        public IDatabaseSelectionStage ForServer(string server);
    }

    public interface IDatabaseSelectionStage
    {
        public IUserSelectionStage AndDatabase(string database);
    }

    public interface IUserSelectionStage
    {
        public IPasswordSelectionStage AsUser(string user);
    }

    public interface IPasswordSelectionStage
    {
        public IConnectionInitializerStage WithPassword(string password);
    }

    public interface IConnectionInitializerStage
    {
        public void Connect();
    }

    public class ConnectionConfiguration
    {
        public string ConnectionName { get; set; }
    }
}
