using System;
using System.Collections;
using System.Collections.Generic;

namespace LabAssignment1
{
    /// <summary>
    /// Generic class representing a singly linked list
    /// </summary>
    /// <typeparam name="T">The type of elements in the linked list</typeparam>
    public class SinglyLinkedList<T> : IEnumerable<T>
    {
        /// <summary>
        /// Nested class representing a node in the linked list
        /// </summary>
        public class Node
        {
            /// <summary>
            /// The data stored in this node
            /// </summary>
            public T Data { get; set; }

            /// <summary>
            /// Reference to the next node in the list
            /// </summary>
            public Node? Next { get; set; }

            /// <summary>
            /// Creates a new node with the specified data
            /// </summary>
            /// <param name="data">The data to store in the node</param>
            public Node(T data)
            {
                Data = data;
                Next = null;
            }
        }

        /// <summary>
        /// Reference to the head (first) node of the linked list
        /// </summary>
        private Node? head;

        /// <summary>
        /// The number of elements in the linked list
        /// </summary>
        public int Count { get; private set; }

        /// <summary>
        /// Gets the head node of the linked list
        /// </summary>
        public Node? Head => head;

        /// <summary>
        /// Creates a new empty singly linked list
        /// </summary>
        public SinglyLinkedList()
        {
            head = null;
            Count = 0;
        }

        /// <summary>
        /// Adds an element at the beginning (head) of the linked list
        /// </summary>
        /// <param name="data">The data to add</param>
        public void AddFirst(T data)
        {
            Node newNode = new Node(data);
            newNode.Next = head;
            head = newNode;
            Count++;
        }

        /// <summary>
        /// Adds an element at the end (tail) of the linked list
        /// </summary>
        /// <param name="data">The data to add</param>
        public void AddLast(T data)
        {
            Node newNode = new Node(data);

            if (head == null)
            {
                head = newNode;
            }
            else
            {
                Node current = head;
                while (current.Next != null)
                {
                    current = current.Next;
                }
                current.Next = newNode;
            }

            Count++;
        }

        /// <summary>
        /// Removes the first occurrence of the specified element
        /// </summary>
        /// <param name="data">The data to remove</param>
        /// <returns>True if the element was found and removed, false otherwise</returns>
        public bool Remove(T data)
        {
            if (head == null)
                return false;

            // Check if the head node needs to be removed
            if (head.Data != null && head.Data.Equals(data))
            {
                head = head.Next;
                Count--;
                return true;
            }

            // Search for the node to remove
            Node? current = head;
            while (current.Next != null)
            {
                if (current.Next.Data != null && current.Next.Data.Equals(data))
                {
                    current.Next = current.Next.Next;
                    Count--;
                    return true;
                }
                current = current.Next;
            }

            return false;
        }

        /// <summary>
        /// Checks if the linked list contains the specified element
        /// </summary>
        /// <param name="data">The data to search for</param>
        /// <returns>True if the element is found, false otherwise</returns>
        public bool Contains(T data)
        {
            Node? current = head;
            while (current != null)
            {
                if (current.Data != null && current.Data.Equals(data))
                    return true;
                current = current.Next;
            }
            return false;
        }

        /// <summary>
        /// Clears all elements from the linked list
        /// </summary>
        public void Clear()
        {
            head = null;
            Count = 0;
        }

        /// <summary>
        /// Returns an enumerator that iterates through the linked list
        /// </summary>
        /// <returns>An enumerator for the linked list</returns>
        public IEnumerator<T> GetEnumerator()
        {
            Node? current = head;
            while (current != null)
            {
                yield return current.Data;
                current = current.Next;
            }
        }

        /// <summary>
        /// Returns an enumerator that iterates through the linked list (non-generic)
        /// </summary>
        /// <returns>An enumerator for the linked list</returns>
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}

