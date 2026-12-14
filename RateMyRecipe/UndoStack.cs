
using System.Collections.Generic;

namespace RateMyRecipe
{
    internal class UndoStack<T>
    {
        private Stack<T> _stack;

        public UndoStack()
        {
            _stack = new Stack<T>();
        }

        public void Push(T item)
        {
            _stack.Push(item);
        }

        public bool TryPop(out T item)
        {
            if (_stack.Count > 0)
            {
                item = _stack.Pop();
                return true;
            }

            item = default!;
            return false;
        }
    }
}
