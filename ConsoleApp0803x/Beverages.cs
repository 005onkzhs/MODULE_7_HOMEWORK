using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp0803x
{
    public abstract class Beverage
    {
        public void PrepareRecipe()
        {
            BoilWater();
            Brew();
            PourInCup();
            if (CustomerWantsCondiments())
            {
                AddCondiments();
            }
        }

        protected void BoilWater() => Console.WriteLine("КИПЯЧЕНАЯ ВОДААА....АААААА");
        protected void PourInCup() => Console.WriteLine("Налейте мне в чашку кипятка, да побольше.");

        protected abstract void Brew();
        protected abstract void AddCondiments();
        protected virtual bool CustomerWantsCondiments()
        {
            while (true)
            {
                Console.Write("Вам нужна добавка? (y/n): ");
                string input = Console.ReadLine()?.ToLower();
                if (input == "y") return true;
                if (input == "n") return false;
                Console.WriteLine("Ошибка: введите 'y' или 'n'.");
            }
        }
    }

    public class Coffee : Beverage
    {
        protected override void Brew() => Console.WriteLine("Пропускание воды через молотый кофе...");
        protected override void AddCondiments() => Console.WriteLine("Те самые добавки)");
    }

    public class Tea : Beverage
    {
        protected override void Brew() => Console.WriteLine("Варка сушеных листьев в кипятке");
        protected override void AddCondiments() => Console.WriteLine("Добавки))");
    }

    public class HotChocolate : Beverage
    {
        protected override void Brew() => Console.WriteLine("Растворение шоколадного порошка в воде...");
        protected override void AddCondiments() => Console.WriteLine("Добавки(но не шоколад...)");
    }
}
