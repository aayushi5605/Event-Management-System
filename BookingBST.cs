// ============================================================
// BOOKING BINARY SEARCH TREE (BST)
// ============================================================

using System;
using System.Collections.Generic;
using EventMS.Models;

namespace EventMS.DataStructures
{
    public class BSTNode
    {
        public BookingModel Booking { get; set; }
        public BSTNode Left { get; set; }
        public BSTNode Right { get; set; }

        public BSTNode(BookingModel booking)
        {
            Booking = booking;
            Left = null;
            Right = null;
        }
    }

    public class BookingBST
    {
        private BSTNode _root;
        public int Count { get; private set; }

        public BookingBST()
        {
            _root = null;
            Count = 0;
        }

        // Public insert
        public void Insert(BookingModel booking)
        {
            if (booking == null) throw new ArgumentNullException("booking");
            _root = InsertRecursive(_root, booking);
            Count++;
        }

        // Private recursive insert
        private BSTNode InsertRecursive(BSTNode current, BookingModel booking)
        {
            if (current == null)
                return new BSTNode(booking);

            if (booking.BookingId < current.Booking.BookingId)
                current.Left = InsertRecursive(current.Left, booking);
            else if (booking.BookingId > current.Booking.BookingId)
                current.Right = InsertRecursive(current.Right, booking);
            else
            {
                // Duplicate ID — update the booking
                current.Booking = booking;
                Count--;   // offset the increment in public Insert
            }

            return current;
        }

        // Public search by BookingId
        public BookingModel Search(int bookingId)
        {
            BSTNode result = SearchRecursive(_root, bookingId);
            return result?.Booking;
        }

        private BSTNode SearchRecursive(BSTNode current, int bookingId)
        {
            if (current == null) return null;
            if (bookingId == current.Booking.BookingId) return current;
            if (bookingId < current.Booking.BookingId)
                return SearchRecursive(current.Left, bookingId);
            else
                return SearchRecursive(current.Right, bookingId);
        }

        // Search all bookings for a specific user (returns sorted list)
        public List<BookingModel> SearchByUserId(int userId)
        {
            List<BookingModel> userBookings = new List<BookingModel>();
            InOrderCollectByUser(_root, userId, userBookings);
            return userBookings;
        }

        private void InOrderCollectByUser(BSTNode current, int userId, List<BookingModel> results)
        {
            if (current == null) return;
            InOrderCollectByUser(current.Left, userId, results);
            if (current.Booking.UserId == userId)
                results.Add(current.Booking);
            InOrderCollectByUser(current.Right, userId, results);
        }

        // In-order traversal → sorted booking list
        public List<BookingModel> GetAllBookingsSorted()
        {
            List<BookingModel> sorted = new List<BookingModel>();
            InOrderTraversal(_root, sorted);
            return sorted;
        }

        private void InOrderTraversal(BSTNode current, List<BookingModel> list)
        {
            if (current == null) return;
            InOrderTraversal(current.Left, list);
            list.Add(current.Booking);
            InOrderTraversal(current.Right, list);
        }

        // Delete a booking by BookingId
        public bool Delete(int bookingId)
        {
            int countBefore = Count;
            _root = DeleteRecursive(_root, bookingId);
            return Count < countBefore;
        }

        private BSTNode DeleteRecursive(BSTNode current, int bookingId)
        {
            if (current == null) return null;

            if (bookingId < current.Booking.BookingId)
                current.Left = DeleteRecursive(current.Left, bookingId);
            else if (bookingId > current.Booking.BookingId)
                current.Right = DeleteRecursive(current.Right, bookingId);
            else
            {
                // Found the node to delete
                Count--;

                // Case 1: No children
                if (current.Left == null && current.Right == null)
                    return null;

                // Case 2: One child
                if (current.Left == null) return current.Right;
                if (current.Right == null) return current.Left;

                // Case 3: Two children — replace with in-order successor
                BSTNode successor = FindMinNode(current.Right);
                current.Booking = successor.Booking;
                current.Right = DeleteRecursive(current.Right, successor.Booking.BookingId);
                Count++;   // offset the decrement above (successor moved, not deleted extra)
            }

            return current;
        }

        // Helper: find leftmost (smallest) node in subtree
        private BSTNode FindMinNode(BSTNode node)
        {
            while (node.Left != null)
                node = node.Left;
            return node;
        }

        // Get height of tree (for complexity demonstration)
        public int GetHeight()
        {
            return CalculateHeight(_root);
        }

        private int CalculateHeight(BSTNode node)
        {
            if (node == null) return 0;
            int leftH = CalculateHeight(node.Left);
            int rightH = CalculateHeight(node.Right);
            return 1 + Math.Max(leftH, rightH);
        }
    }
}
