
using System;
using System.Collections.Generic;

namespace Lab3mcd.Command
{
    // Класс "Лифт"
    public class Lift
    {
        public int Floor { get; private set; } = 1;
        public bool DoorOpen { get; private set; } = false;

        public bool MoveUp()
        {
            if (DoorOpen || Floor >= 5)
                return false;

            Floor++;
            Console.WriteLine("Лифт поднялся на этаж " + Floor);
            return true;
        }

        public bool MoveDown()
        {
            if (DoorOpen || Floor <= 1)
                return false;

            Floor--;
            Console.WriteLine("Лифт спустился на этаж " + Floor);
            return true;
        }

        public bool OpenDoor()
        {
            if (DoorOpen)
                return false;

            DoorOpen = true;
            Console.WriteLine("Двери открыты");
            return true;
        }

        public bool CloseDoor()
        {
            if (!DoorOpen)
                return false;

            DoorOpen = false;
            Console.WriteLine("Двери закрыты");
            return true;
        }
    }

    // Абстрактная команда
    public abstract class Command
    {
        public abstract bool Execute();
        public abstract void Undo();
    }

    // Команда подъёма
    public class MoveUpCommand : Command
    {
        private Lift lift;

        public MoveUpCommand(Lift lift)
        {
            this.lift = lift;
        }

        public override bool Execute() => lift.MoveUp();

        public override void Undo()
        {
            lift.MoveDown();
        }
    }

    // Команда спуска
    public class MoveDownCommand : Command
    {
        private Lift lift;

        public MoveDownCommand(Lift lift)
        {
            this.lift = lift;
        }

        public override bool Execute() => lift.MoveDown();

        public override void Undo()
        {
            lift.MoveUp();
        }
    }

    // Команда открытия дверей
    public class OpenDoorCommand : Command
    {
        private Lift lift;

        public OpenDoorCommand(Lift lift)
        {
            this.lift = lift;
        }

        public override bool Execute() => lift.OpenDoor();

        public override void Undo()
        {
            lift.CloseDoor();
        }
    }

    // Команда закрытия дверей
    public class CloseDoorCommand : Command
    {
        private Lift lift;

        public CloseDoorCommand(Lift lift)
        {
            this.lift = lift;
        }

        public override bool Execute() => lift.CloseDoor();

        public override void Undo()
        {
            lift.OpenDoor();
        }
    }

    // История команд
    public class CommandHistory
    {
        private List<Command> history
            = new List<Command>();

        public void SaveCommand(Command command)
        {
            history.Add(command);
        }

        public Command GetCommand(int index)
        {
            return history[index];
        }

        public void ClearHistory()
        {
            history.Clear();
        }

        public int Count => history.Count;

        public void UndoLast()
        {
            if (history.Count == 0)
            {
                Console.WriteLine("История команд пуста");
                return;
            }

            int index = history.Count - 1;

            Command command = history[index];

            command.Undo();

            history.RemoveAt(index);
        }
    }

    // Контроллер лифта
    public class LiftControl
    {
        public CommandHistory History { get; }
            = new CommandHistory();

        public void ExecuteCommand(Command command)
        {
            if (command.Execute())
            {
                History.SaveCommand(command);
            }
            else
            {
                Console.WriteLine("Команда недоступна");
            }
        }

        public void Undo()
        {
            Console.WriteLine("Отмена последней команды:");
            History.UndoLast();
        }
    }
}
