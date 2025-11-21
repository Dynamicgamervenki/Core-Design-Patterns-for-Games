using System.Collections.Generic;
using UnityEngine;

public class LightApp 
{
    Stack<ICommand> commandsList;

    public LightApp()
    {
        commandsList = new Stack<ICommand>();
    }

    public void AddCommand(ICommand command)
    {
        command.Execute();
        commandsList.Push(command);
    }

    public void UndoCommand()
    {
        if(commandsList.Count != 0)
        {
            ICommand lastestComand = commandsList.Pop();
            lastestComand.Undo();

        }
    }

}
