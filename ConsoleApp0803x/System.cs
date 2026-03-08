using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp0803x
{
    public interface IMediator
    {
        void SendMessage(string message, User sender);
        void SendPrivateMessage(string message, User sender, string receiverName);
        void AddUser(User user);
    }

    public class ChatRoom : IMediator
    {
        private List<User> _users = new List<User>();

        public void AddUser(User user)
        {
            _users.Add(user);
            NotifyAll($"Пользователь {user.Name} вошел в чат.");
        }

        public void SendMessage(string message, User sender)
        {
            if (!_users.Contains(sender))
            {
                Console.WriteLine($"Ошибка: {sender.Name} не состоит в чате.");
                return;
            }

            foreach (var u in _users)
            {
                if (u != sender) u.Receive(message, sender.Name);
            }
        }

        public void SendPrivateMessage(string message, User sender, string receiverName)
        {
            var receiver = _users.Find(u => u.Name == receiverName);
            if (receiver != null)
            {
                receiver.Receive($"(Лично) {message}", sender.Name);
            }
        }

        private void NotifyAll(string msg) => _users.ForEach(u => u.Receive(msg, "СИСТЕМА"));
    }

    public class User
    {
        public string Name { get; }
        private IMediator _mediator;

        public User(string name, IMediator mediator)
        {
            Name = name;
            _mediator = mediator;
        }

        public void Send(string msg) => _mediator.SendMessage(msg, this);
        public void SendPrivate(string msg, string to) => _mediator.SendPrivateMessage(msg, this, to);

        public void Receive(string msg, string from) =>
            Console.WriteLine($"[{Name} получил от {from}]: {msg}");
    }
}
