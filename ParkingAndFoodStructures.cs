// ============================================================
// MIN-HEAP PRIORITY QUEUE FOR PARKING SLOTS
// ============================================================

using System;
using System.Collections.Generic;
using EventMS.Models;

namespace EventMS.DataStructures
{
    // Priority queue implemented as a min-heap
    // Smaller priority numbers come out first
    public class ParkingPriorityQueue
    {
        // We use a List as the underlying storage for the heap
        // Lists support dynamic resizing which we need as slots are added
        private List<ParkingSlot> _heap;
        public int Count => _heap.Count;

        public ParkingPriorityQueue()
        {
            _heap = new List<ParkingSlot>();
        }

        // Inserts a parking slot into the heap
        // Time complexity: O(log n) where n = number of slots
        public void Insert(ParkingSlot slot)
        {
            if (slot == null) throw new ArgumentNullException("slot");

            // Add to end of array
            _heap.Add(slot);

            // Bubble it up to correct position
            BubbleUp(_heap.Count - 1);
        }

        // Views the highest-priority slot without removing it
        // Time complexity: O(1)
        public ParkingSlot Peek()
        {
            if (_heap.Count == 0)
                throw new InvalidOperationException("Priority queue is empty.");
            return _heap[0];  // Root is always the minimum
        }

        // Removes and returns the highest-priority (lowest priority number) slot
        // Time complexity: O(log n)
        public ParkingSlot ExtractMin()
        {
            if (_heap.Count == 0)
                throw new InvalidOperationException("Priority queue is empty.");

            // Save the root (minimum value)
            ParkingSlot topSlot = _heap[0];

            // Move last element to root
            int lastIndex = _heap.Count - 1;
            _heap[0] = _heap[lastIndex];
            _heap.RemoveAt(lastIndex);

            // Bubble down to restore heap property
            if (_heap.Count > 0)
                BubbleDown(0);

            return topSlot;
        }

        // Moves an element up the heap until it's in the correct position
        // This maintains the "parent < children" property
        // Time complexity: O(log n) - height of tree
        private void BubbleUp(int index)
        {
            // Keep moving up until we're at the root or parent is smaller
            while (index > 0)
            {
                // Parent is always at (index-1)/2 in array representation
                int parentIndex = (index - 1) / 2;

                // If current slot has higher priority (lower number) than parent, swap them
                if (_heap[index].Priority < _heap[parentIndex].Priority)
                {
                    Swap(index, parentIndex);
                    index = parentIndex;  // Continue from parent position
                }
                else
                {
                    break;  // Heap property satisfied, we're done
                }
            }
        }

        // Moves an element down the heap until it's in the correct position
        // Used after removing the root - we put last element at root and bubble down
        // Time complexity: O(log n)
        private void BubbleDown(int index)
        {
            int size = _heap.Count;

            while (true)
            {
                // Calculate positions of children in array
                int leftChild = 2 * index + 1;
                int rightChild = 2 * index + 2;
                int smallest = index;

                // Check if left child exists and is smaller than current
                if (leftChild < size && _heap[leftChild].Priority < _heap[smallest].Priority)
                    smallest = leftChild;

                // Check if right child exists and is smaller than current smallest
                if (rightChild < size && _heap[rightChild].Priority < _heap[smallest].Priority)
                    smallest = rightChild;

                // If one of the children is smaller, swap and continue
                if (smallest != index)
                {
                    Swap(index, smallest);
                    index = smallest;  // Continue from child position
                }
                else
                {
                    break;  // Heap property satisfied, we're done
                }
            }
        }

        // Swaps two elements in the heap array
        private void Swap(int i, int j)
        {
            ParkingSlot temp = _heap[i];
            _heap[i] = _heap[j];
            _heap[j] = temp;
        }

        public bool IsEmpty() => _heap.Count == 0;

        // Returns all slots currently in queue (for debugging/display)
        public List<ParkingSlot> GetAllSlots()
        {
            return new List<ParkingSlot>(_heap);
        }
    }
}


// ============================================================
// SINGLY LINKED LIST FOR FOOD ORDERS
// ============================================================
namespace EventMS.DataStructures
{
    // Linked list specifically for food orders
    // Uses FoodOrder model which has a built-in Next pointer
    public class FoodOrderLinkedList
    {
        private FoodOrder _head;  // Points to first food order in the list
        public int Count { get; private set; }  // Track how many items

        public FoodOrderLinkedList()
        {
            _head = null;  // Empty list
            Count = 0;
        }

        // Adds a food order at the END of the list (tail)
        // This preserves the order items were selected
        // Time complexity: O(n) because we must traverse to find the end
        public void Append(FoodOrder item)
        {
            if (item == null) throw new ArgumentNullException("item");

            if (_head == null)
            {
                // List is empty - new item becomes head
                _head = item;
            }
            else
            {
                // Traverse to the end of the list
                FoodOrder current = _head;
                while (current.Next != null)
                    current = current.Next;

                // Link new item at the end
                current.Next = item;
            }
            Count++;
        }

        // Adds a food order at the FRONT of the list (head)
        // Much faster than Append - just update head pointer
        // Time complexity: O(1)
        public void Prepend(FoodOrder item)
        {
            if (item == null) throw new ArgumentNullException("item");

            // New item points to current head
            item.Next = _head;

            // New item becomes new head
            _head = item;

            Count++;
        }

        // Searches for a food order by item name
        // Returns the FoodOrder if found, null otherwise
        // Time complexity: O(n) - might need to check every node
        public FoodOrder Search(string itemName)
        {
            // Walk through the list looking for a match
            FoodOrder current = _head;
            while (current != null)
            {
                // Case-insensitive comparison
                if (current.ItemName.Equals(itemName, StringComparison.OrdinalIgnoreCase))
                    return current;
                current = current.Next;  // Move to next node
            }
            return null;  // Not found
        }

        // Removes a food order by item name
        // Time complexity: O(n) - must find the item first
        public bool Remove(string itemName)
        {
            if (_head == null) return false;  // Empty list

            // Special case: removing the head
            if (_head.ItemName.Equals(itemName, StringComparison.OrdinalIgnoreCase))
            {
                _head = _head.Next;  // Head now points to second item
                Count--;
                return true;
            }

            // Search for the item, keeping track of the previous node
            // We need previous to "unlink" the node we want to remove
            FoodOrder current = _head;
            while (current.Next != null)
            {
                if (current.Next.ItemName.Equals(itemName, StringComparison.OrdinalIgnoreCase))
                {
                    // Skip over the node we want to remove
                    // Before: current → nodeToRemove → nodeAfter
                    // After:  current → nodeAfter
                    current.Next = current.Next.Next;
                    Count--;
                    return true;
                }
                current = current.Next;
            }

            return false;  // Not found
        }

        // Calculates the total cost of all food orders
        // Walks through entire list summing up prices
        // Time complexity: O(n) where n = number of food items
        public decimal CalculateTotal()
        {
            decimal total = 0;
            FoodOrder current = _head;

            // Traverse the entire list
            while (current != null)
            {
                total += current.TotalPrice;  // TotalPrice = Quantity × UnitPrice
                current = current.Next;
            }
            return total;
        }

        // Converts the linked list to a regular List<FoodOrder>
        // Useful for data binding to UI controls or database operations
        // Time complexity: O(n)
        public List<FoodOrder> ToList()
        {
            List<FoodOrder> result = new List<FoodOrder>();
            FoodOrder current = _head;

            while (current != null)
            {
                result.Add(current);
                current = current.Next;
            }
            return result;
        }

        public bool IsEmpty() => _head == null;

        // Clears all food orders from the list
        public void Clear()
        {
            _head = null;
            Count = 0;
        }
    }
}
