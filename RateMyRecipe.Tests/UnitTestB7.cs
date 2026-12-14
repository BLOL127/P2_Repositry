
using Xunit;

namespace RateMyRecipe.Tests
{
    public class UnitTestB7
    {
        [Fact]
        public void Push_AddsItemToStack()
        {
            UndoStack<int> stack = new UndoStack<int>();

            stack.Push(10);

            bool result = stack.TryPop(out int item);

            Assert.True(result);
            Assert.Equal(10, item);
        }

        [Fact]
        public void TryPop_EmptyStack_ReturnsFalse()
        {
            UndoStack<int> stack = new UndoStack<int>();

            bool result = stack.TryPop(out int item);

            Assert.False(result);
        }

        [Fact]
        public void Push_MultipleItems_ReturnsLastItemFirst()
        {
            UndoStack<int> stack = new UndoStack<int>();

            stack.Push(1);
            stack.Push(2);
            stack.Push(3);

            stack.TryPop(out int first);
            stack.TryPop(out int second);
            stack.TryPop(out int third);

            Assert.Equal(3, first);
            Assert.Equal(2, second);
            Assert.Equal(1, third);
        }
    }
}
