using NUnit.Framework;
using inventory_stacks;
using System.Collections.Generic;
using System.Linq; 

namespace inventory_stacks.Tests
{
    [TestFixture]
    public class ItemStackTests
    {
        [Test]
        public void CreateStack_ValidData_SetsPropertiesCorrectly()
        {
            var stack = new Program.ItemStack("Камень", 10);
            Assert.That(stack.Item, Is.EqualTo("Камень"));
            Assert.That(stack.Count, Is.EqualTo(10));
        }

        [Test]
        public void CreateStack_NegativeCount_ThrowsException()
        {
            Assert.Throws<ArgumentException>(() => new Program.ItemStack("Камень", -5));
        }

        [Test]
        public void MergeStacks_SameItems_CombinesAndRemovesOld()
        {
            
            var stack1 = new Program.ItemStack("Дерево", 20);
            var stack2 = new Program.ItemStack("Дерево", 15);
            var inventory = new List<Program.ItemStack> { stack1, stack2 };

            
            Program.ItemStack.MergeStacks(inventory, stack1, stack2);

           
            Assert.That(inventory.Count, Is.EqualTo(1), "Должна остаться одна стопка");
            Assert.That(inventory[0].Count, Is.EqualTo(35), "Количество должно сложиться");
            Assert.That(inventory[0].Item, Is.EqualTo("Дерево"));
        }

        [Test]
        public void MergeStacks_DifferentItems_ThrowsException()
        {
            var stack1 = new Program.ItemStack("Дерево", 20);
            var stack2 = new Program.ItemStack("Камень", 15);
            var inventory = new List<Program.ItemStack> { stack1, stack2 };

            Assert.Throws<ArgumentException>(() => Program.ItemStack.MergeStacks(inventory, stack1, stack2));
        }

        [Test]
        public void SplitStack_WithoutRemainder_DividesEqually()
        {
            
            var stack = new Program.ItemStack("Железо", 10);
            var inventory = new List<Program.ItemStack> { stack };

            
            Program.ItemStack.SplitStack(inventory, stack, 2);

            
            Assert.That(inventory.Count, Is.EqualTo(2), "Должно стать 2 стопки");
            Assert.That(inventory[0].Count, Is.EqualTo(5));
            Assert.That(inventory[1].Count, Is.EqualTo(5));
        }

        [Test]
        public void SplitStack_WithRemainder_DistributesCorrectly()
        {
            
            var stack = new Program.ItemStack("Камень", 10);
            var inventory = new List<Program.ItemStack> { stack };

            
            Program.ItemStack.SplitStack(inventory, stack, 3);

           
            Assert.That(inventory.Count, Is.EqualTo(3), "Должно стать 3 стопки");
            
            
            var counts = inventory.Select(x => x.Count).OrderByDescending(x => x).ToList();
            
          
            Assert.That(counts[0], Is.EqualTo(4), "В первой (наибольшей) стопке должен быть остаток");
            Assert.That(counts[1], Is.EqualTo(3));
            Assert.That(counts[2], Is.EqualTo(3));
        }
    }
}
