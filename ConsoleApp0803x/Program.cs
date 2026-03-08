using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp0803x
{
    class Program
    {
        static void Main()
        {
            Console.WriteLine("=== СИСТЕМА УМНЫЙ ДОМ ===");
            var remote = new RemoteControl();
            var light = new Light();
            var thermostat = new Thermostat();

            remote.ExecuteCommand(new LightCommand(light));
            remote.ExecuteCommand(new TemperatureCommand(thermostat, 25));
            remote.UndoLastCommand(); 
            remote.UndoLastCommand(); 
            remote.UndoLastCommand(); 

            Beverage coffee = new Coffee();
            coffee.PrepareRecipe();

            var chat = new ChatRoom();
            var user1 = new User("Carte Noir", chat);
            var user2 = new User("Jacobs", chat);

            chat.AddUser(user1);
            chat.AddUser(user2);

            user1.Send("Да здравствует кофе с круассаном!");
            user2.SendPrivate("Не глупите, Carte Noir! В сочетании с кофе лучше всего подойдет яблочный штрудель!", "Carte Noir");
        }
    }
}
