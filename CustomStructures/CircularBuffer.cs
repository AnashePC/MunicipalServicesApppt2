using System;
using System.Collections.Generic;

namespace MunicipalServicesApp.CustomStructures
{
    /// <summary>
    /// Custom Circular Buffer for recent items with fixed size
    /// </summary>
    public class CircularBuffer<T>
    {
        private T[] _buffer;
        private int _head;
        private int _tail;
        private int _count;
        private readonly int _capacity;

        public CircularBuffer(int capacity)
        {
            _capacity = capacity;
            _buffer = new T[capacity];
            _head = 0;
            _tail = 0;
            _count = 0;
        }

        public void Enqueue(T item)
        {
            _buffer[_head] = item;
            _head = (_head + 1) % _capacity;

            if (_count == _capacity)
                _tail = (_tail + 1) % _capacity;
            else
                _count++;
        }

        public T Dequeue()
        {
            if (_count == 0)
                throw new InvalidOperationException("Buffer is empty");

            T item = _buffer[_tail];
            _tail = (_tail + 1) % _capacity;
            _count--;
            return item;
        }

        public T Peek()
        {
            if (_count == 0)
                throw new InvalidOperationException("Buffer is empty");

            return _buffer[_tail];
        }

        public IEnumerable<T> GetBufferContents()
        {
            for (int i = 0; i < _count; i++)
            {
                yield return _buffer[(_tail + i) % _capacity];
            }
        }

        public int Count => _count;
        public int Capacity => _capacity;
        public bool IsEmpty => _count == 0;
        public bool IsFull => _count == _capacity;
    }
}