using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Spaghett.Core
{
    public class ActionList
    {
        public class Action : IAction
        {
            public int Index { get; private set; }
            public ActionList List { get; private set; }
            public Node OwnerNode => List.Owner;

            public Action(int index, ActionList list)
            {
                this.Index = index;
                this.List = list;
            }
        }

        public Node Owner { get; private set; }
        public int Index { get; private set; }

        public int Count => _actions.Count;

        List<Action> _actions = new List<Action>();

        public IAction AddAction()
        {
            var action = new Action(Count, this);
            _actions.Add(action);
            return action;
        }

        public void RemoveAction() => _actions.RemoveAt(_actions.Count - 1);

        public IAction GetAction(int index) => _actions[index];

        public void Clear() => _actions.Clear();

        public ActionList(Node owner, int index)
        {
            this.Owner = owner;
            this.Index = index;
        }
    }
}
